using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Features.Bookings.ConfirmBooking;
using TABIBK.Application.Features.Bookings.Queries.GetBookingReceipt;
using TABIBK.Application.Features.Bookings.Queries.GetBookings;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Entities;
using TABIBK.Domain.Enums;
using TABIBK.Models.Common;
using TABIBK.Persistence.Context;

namespace TABIBK.Persistence.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly ApplicationDbContext _context;

    public AppointmentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Appointment?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Appointments
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Include(a => a.Clinic)
            .Include(a => a.TimeSlot)
            .FirstOrDefaultAsync(
                a => a.Id == id,
                cancellationToken);
    }

    public async Task<List<Appointment>> GetByPatientIdAsync(
        int patientId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Appointments
            .AsNoTracking()
            .Include(a => a.Clinic)
            .Include(a => a.TimeSlot)
            .Where(a => a.PatientId == patientId)
            .OrderByDescending(a => a.TimeSlot.SlotDate)
            .ThenByDescending(a => a.TimeSlot.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        Appointment appointment,
        CancellationToken cancellationToken = default)
    {
        await _context.Appointments.AddAsync(
            appointment,
            cancellationToken);
    }
    public async Task<ConfirmBookingResultDto> ConfirmBookingAsync(
    ConfirmBookingCommand command,
    CancellationToken cancellationToken = default)
    {
        if (command.UserId <= 0 ||
            command.DoctorId <= 0 ||
            command.ClinicId <= 0 ||
            command.Date == default ||
            command.StartTime >= command.EndTime ||
            command.EndTime.ToTimeSpan() -
                command.StartTime.ToTimeSpan() != TimeSpan.FromHours(1))
        {
            throw new InvalidOperationException(
                "Invalid booking information.");
        }

        // SQL Server transaction
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        // Lock this clinic/date/hour during booking.
        // Requires SQL Server.
        var lockResource =
            $"TABIBK:Booking:{command.ClinicId}:{command.Date:yyyyMMdd}:{command.StartTime:HHmm}";

        await using (var dbCommand =
            _context.Database.GetDbConnection().CreateCommand())
        {
            dbCommand.Transaction =
                transaction.GetDbTransaction();

            dbCommand.CommandText = """
            DECLARE @result int;

            EXEC @result = sp_getapplock
                @Resource = @resource,
                @LockMode = 'Exclusive',
                @LockOwner = 'Transaction',
                @LockTimeout = 10000;

            SELECT @result;
            """;

            var parameter = dbCommand.CreateParameter();
            parameter.ParameterName = "@resource";
            parameter.Value = lockResource;
            dbCommand.Parameters.Add(parameter);

            var lockResult = Convert.ToInt32(
                await dbCommand.ExecuteScalarAsync(cancellationToken));

            if (lockResult < 0)
                throw new InvalidOperationException(
                    "Could not lock the selected booking period.");
        }

        // 1. Validate clinic and doctor
        var clinic = await _context.Clinics
            .Include(c => c.Doctor)
            .ThenInclude(d => d.User)
            .FirstOrDefaultAsync(
                c => c.Id == command.ClinicId &&
                     c.DoctorId == command.DoctorId &&
                     c.IsActive &&
                     c.Doctor.User.IsActive &&
                     c.Doctor.User.IsVerified,
                cancellationToken);

        if (clinic is null)
            throw new InvalidOperationException(
                "Clinic or doctor is not available.");

        if (clinic.PatientsPerHour <= 0)
            throw new InvalidOperationException(
                "Clinic booking capacity is not configured.");

        // 2. Validate future date/time
        var slotStartDateTime =
            command.Date.ToDateTime(command.StartTime);

        if (slotStartDateTime <= DateTime.Now)
            throw new InvalidOperationException(
                "Cannot book a past appointment.");

        // 3. Validate working period
        var hasWorkingPeriod =
            await _context.ClinicWorkingPeriods
                .AnyAsync(p =>
                    p.ClinicId == command.ClinicId &&
                    p.IsActive &&
                    p.DayOfWeek == command.Date.DayOfWeek &&
                    p.StartTime <= command.StartTime &&
                    p.EndTime >= command.EndTime,
                    cancellationToken);

        if (!hasWorkingPeriod)
            throw new InvalidOperationException(
                "Selected period is outside clinic working hours.");

        // 4. Resolve patient
        Patient patient;

        if (command.BookForSelf)
        {
            patient = await _context.Patients
                .FirstOrDefaultAsync(
                    p => p.UserId == command.UserId &&
                         p.IsAccountOwner,
                    cancellationToken);

            if (patient is null)
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(
                        u => u.Id == command.UserId,
                        cancellationToken);

                if (user is null)
                    throw new InvalidOperationException(
                        "User not found.");

                patient = new Patient
                {
                    UserId = command.UserId,
                    FullName = user.FullName,
                    MobileNumber = user.PhoneNumber,
                    IsAccountOwner = true
                };

                _context.Patients.Add(patient);

                await _context.SaveChangesAsync(
                    cancellationToken);
            }
        }
        else
        {
            if (!command.PatientId.HasValue)
                throw new InvalidOperationException(
                    "Patient must be selected.");

            patient = await _context.Patients
                .FirstOrDefaultAsync(
                    p => p.Id == command.PatientId.Value &&
                         p.UserId == command.UserId,
                    cancellationToken)
                ?? throw new InvalidOperationException(
                    "Patient does not belong to current user.");
        }

        // 5. Find or create hourly TimeSlot
        var timeSlot = await _context.TimeSlots
            .FirstOrDefaultAsync(
                s => s.ClinicId == command.ClinicId &&
                     s.DoctorId == command.DoctorId &&
                     s.SlotDate == command.Date &&
                     s.StartTime == command.StartTime &&
                     s.EndTime == command.EndTime,
                cancellationToken);

        if (timeSlot is null)
        {
            timeSlot = new TimeSlot
            {
                ClinicId = command.ClinicId,
                DoctorId = command.DoctorId,
                SlotDate = command.Date,
                StartTime = command.StartTime,
                EndTime = command.EndTime,
                Status = TimeSlotStatus.Available
            };

            _context.TimeSlots.Add(timeSlot);

            await _context.SaveChangesAsync(
                cancellationToken);
        }

        if (timeSlot.Status == TimeSlotStatus.Blocked)
            throw new InvalidOperationException(
                "Selected period is blocked.");

        // 6. Get active bookings for this hour
        var activeAppointments = await _context.Appointments
            .Where(a =>
                a.TimeSlotId == timeSlot.Id &&
                a.Status != AppointmentStatus.Cancelled)
            .Select(a => new
            {
                a.PatientId,
                a.QueueNumber
            })
            .ToListAsync(cancellationToken);

        if (activeAppointments.Count >= clinic.PatientsPerHour)
            throw new InvalidOperationException(
                "Selected period is fully booked.");

        // Prevent duplicate booking for same patient and hour
        if (activeAppointments.Any(a =>
            a.PatientId == patient.Id))
        {
            throw new InvalidOperationException(
                "Patient already has a booking in this period.");
        }

        // 7. Assign first available queue number
        var usedNumbers = activeAppointments
            .Select(a => a.QueueNumber)
            .ToHashSet();

        var queueNumber = Enumerable
            .Range(1, clinic.PatientsPerHour)
            .First(n => !usedNumbers.Contains(n));

        // 8. Create appointment
        var appointment = new Appointment
        {
            PatientId = patient.Id,
            DoctorId = command.DoctorId,
            ClinicId = command.ClinicId,
            TimeSlotId = timeSlot.Id,
            QueueNumber = queueNumber,
            BookingSource = BookingSource.Online,
            Status = AppointmentStatus.Confirmed,
            BookedAt = DateTime.UtcNow
        };

        _context.Appointments.Add(appointment);

        await _context.SaveChangesAsync(cancellationToken);
        // Get doctor user ID
        var doctorUserId = await _context.Doctors
            .Where(d => d.Id == command.DoctorId)
            .Select(d => d.UserId)
            .FirstAsync(cancellationToken);

        // Get admin user IDs
        var adminUserIds = await _context.Users
            .Where(u => u.Role == UserRole.Admin)
            .Select(u => u.Id)
            .ToListAsync(cancellationToken);

        // Create notifications
        var notifications = new List<Notification>();

        notifications.Add(new Notification
        {
            UserId = doctorUserId,
            ActorUserId = command.UserId,
            AppointmentId = appointment.Id,
            Type = NotificationType.AppointmentBooked,
            Title = "حجز جديد",
            Message =
                $"تم تسجيل حجز جديد في العيادة بتاريخ " +
                $"{command.Date:yyyy-MM-dd} " +
                $"من {command.StartTime:HH\\:mm} " +
                $"إلى {command.EndTime:HH\\:mm}. " +
                $"رقم الدور: {queueNumber}."
        });

        foreach (var adminUserId in adminUserIds)
        {
            notifications.Add(new Notification
            {
                UserId = adminUserId,
                ActorUserId = command.UserId,
                AppointmentId = appointment.Id,
                Type = NotificationType.AppointmentBooked,
                Title = "حجز جديد",
                Message =
                    $"تم تسجيل حجز جديد للدكتور " +
                    $"{clinic.Doctor.User.FullName} " +
                    $"بتاريخ {command.Date:yyyy-MM-dd}. " +
                    $"رقم الحجز: {appointment.Id}."
            });
        }

        await _context.Notifications.AddRangeAsync(
            notifications,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        // 9. Calculate estimated entry time
        var minutesPerPatient =
            60.0 / clinic.PatientsPerHour;

        var expectedStartMinutes =
            (int)Math.Round(
                (queueNumber - 1) * minutesPerPatient);

        var expectedEndMinutes =
            (int)Math.Round(
                queueNumber * minutesPerPatient);

        var expectedStart =
            command.StartTime.AddMinutes(expectedStartMinutes);

        var expectedEnd =
            command.StartTime.AddMinutes(expectedEndMinutes);

        await transaction.CommitAsync(cancellationToken);

        return new ConfirmBookingResultDto
        {
            AppointmentId = appointment.Id,
            PatientId = patient.Id,
            ClinicId = clinic.Id,
            Date = command.Date,
            StartTime = command.StartTime,
            EndTime = command.EndTime,
            QueueNumber = queueNumber,
            ExpectedStartTime = expectedStart,
            ExpectedEndTime = expectedEnd
        };
    }
    public async Task<PagedResult<BookingListItemDto>> GetBookingsAsync(
      int userId,
      UserRole role,
      int page,
      int pageSize,
      CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = pageSize is 10 or 20 or 50 ? pageSize : 10;

        IQueryable<Appointment> query =
            _context.Appointments.AsNoTracking();

        switch (role)
        {
            case UserRole.Patient:
                query = query.Where(a => a.Patient.UserId == userId);
                break;

            case UserRole.Doctor:
                query = query.Where(a => a.Doctor.UserId == userId);
                break;

            case UserRole.Admin:
                break;

            default:
                throw new UnauthorizedAccessException(
                    "ليس لديك صلاحية لعرض الحجوزات.");
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(a => a.TimeSlot.SlotDate)
            .ThenByDescending(a => a.TimeSlot.StartTime)
            .ThenByDescending(a => a.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new BookingListItemDto
            {
                AppointmentId = a.Id,
                PatientId = a.PatientId,
                PatientName = a.Patient.FullName,
                DoctorId = a.DoctorId,
                DoctorName = a.Doctor.User.FullName,
                ClinicId = a.ClinicId,
                ClinicName = a.Clinic.Name,
                Date = a.TimeSlot.SlotDate,
                StartTime = a.TimeSlot.StartTime,
                EndTime = a.TimeSlot.EndTime,
                QueueNumber = a.QueueNumber,
                Status = a.Status
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<BookingListItemDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };


    }
    public async Task<BookingReceiptDto?> GetBookingReceiptAsync(
    int appointmentId,
    int userId,
    UserRole role,
    CancellationToken cancellationToken = default)
    {
        if (appointmentId <= 0 || userId <= 0)
            return null;

        IQueryable<Appointment> query = _context.Appointments
            .AsNoTracking()
            .Where(a => a.Id == appointmentId);

        switch (role)
        {
            case UserRole.Patient:
                query = query.Where(a =>
                    a.Patient.UserId == userId);
                break;

            case UserRole.Doctor:
                query = query.Where(a =>
                    a.Doctor.UserId == userId);
                break;

            case UserRole.Admin:
                break;

            default:
                return null;
        }

        return await query
      .Select(a => new BookingReceiptDto
      {
          AppointmentId = a.Id,

          PatientId = a.PatientId,
          PatientName = a.Patient.FullName,

          DoctorId = a.DoctorId,
          DoctorName = a.Doctor.User.FullName,
          DoctorImageUrl = a.Doctor.ProfileImage,
          SpecializationName = a.Doctor.Specialization.NameAr,

          ClinicId = a.ClinicId,
          ClinicName = a.Clinic.Name,
          ClinicAddress = a.Clinic.Address,

          GovernorateName = a.Clinic.Governorate.NameAr,

          DistrictName = a.Clinic.District != null
              ? a.Clinic.District.NameAr
              : null,

          VillageName = a.Clinic.Village != null
              ? a.Clinic.Village.NameAr
              : null,

          ConsultationFee = a.Clinic.ConsultationFee,

          Latitude = a.Clinic.Latitude,
          Longitude = a.Clinic.Longitude,

          PatientsPerHour = a.Clinic.PatientsPerHour,

          Date = a.TimeSlot.SlotDate,
          StartTime = a.TimeSlot.StartTime,
          EndTime = a.TimeSlot.EndTime,

          QueueNumber = a.QueueNumber,
          Status = a.Status
      })
      .FirstOrDefaultAsync(cancellationToken);
    }
    public async Task<bool> CancelBookingAsync(
    int appointmentId,
    int userId,
    UserRole role,
    CancellationToken cancellationToken = default)
    {
        if (appointmentId <= 0 || userId <= 0)
            return false;

        // Get appointment details to determine the lock resource.
        var bookingInfo = await _context.Appointments
            .AsNoTracking()
            .Where(a => a.Id == appointmentId)
            .Select(a => new
            {
                a.ClinicId,
                a.TimeSlot.SlotDate,
                a.TimeSlot.StartTime
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (bookingInfo is null)
            return false;

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        var lockResource =
            $"TABIBK:Booking:{bookingInfo.ClinicId}:" +
            $"{bookingInfo.SlotDate:yyyyMMdd}:" +
            $"{bookingInfo.StartTime:HHmm}";

        // Acquire the same application lock used during confirmation.
        await using (var dbCommand =
            _context.Database.GetDbConnection().CreateCommand())
        {
            dbCommand.Transaction = transaction.GetDbTransaction();

            dbCommand.CommandText = """
            DECLARE @result int;

            EXEC @result = sp_getapplock
                @Resource = @resource,
                @LockMode = 'Exclusive',
                @LockOwner = 'Transaction',
                @LockTimeout = 10000;

            SELECT @result;
            """;

            var parameter = dbCommand.CreateParameter();
            parameter.ParameterName = "@resource";
            parameter.Value = lockResource;
            dbCommand.Parameters.Add(parameter);

            var lockResult = Convert.ToInt32(
                await dbCommand.ExecuteScalarAsync(cancellationToken));

            if (lockResult < 0)
                throw new InvalidOperationException(
                    "تعذر تأمين فترة الحجز. حاول مرة أخرى.");
        }

        // Load the appointment after acquiring the lock.
        var appointment = await _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
                .ThenInclude(d => d.User)
            .Include(a => a.TimeSlot)
            .FirstOrDefaultAsync(
                a => a.Id == appointmentId,
                cancellationToken);

        if (appointment is null)
            return false;

        // Check permissions.
        var hasPermission = role switch
        {
            UserRole.Patient =>
                appointment.Patient.UserId == userId,

            UserRole.Doctor =>
                appointment.Doctor.UserId == userId,

            UserRole.Admin => true,

            _ => false
        };

        if (!hasPermission)
            throw new UnauthorizedAccessException(
                "ليس لديك صلاحية لإلغاء هذا الحجز.");

        // Only Pending or Confirmed appointments can be cancelled.
        if (appointment.Status != AppointmentStatus.Pending &&
            appointment.Status != AppointmentStatus.Confirmed)
        {
            throw new InvalidOperationException(
                "لا يمكن إلغاء هذا الحجز في حالته الحالية.");
        }

        // Cancel the appointment.
        appointment.Status = AppointmentStatus.Cancelled;

        // Determine notification recipients.
        var recipientIds = new HashSet<int>();

        var patientUserId = appointment.Patient.UserId;
        var doctorUserId = appointment.Doctor.UserId;

        switch (role)
        {
            case UserRole.Patient:
                recipientIds.Add(doctorUserId);
                break;

            case UserRole.Doctor:
                recipientIds.Add(patientUserId);
                break;

            case UserRole.Admin:
                recipientIds.Add(patientUserId);
                recipientIds.Add(doctorUserId);
                break;
        }

        // Notify all admins.
        var adminUserIds = await _context.Users
            .Where(u => u.Role == UserRole.Admin)
            .Select(u => u.Id)
            .ToListAsync(cancellationToken);

        foreach (var adminId in adminUserIds)
            recipientIds.Add(adminId);

        // Don't notify the user who performed the cancellation.
        recipientIds.Remove(userId);

        var notificationType = role switch
        {
            UserRole.Patient =>
                NotificationType.AppointmentCancelledByPatient,

            UserRole.Doctor =>
                NotificationType.AppointmentCancelledByDoctor,

            UserRole.Admin =>
                NotificationType.AppointmentCancelledByAdmin,

            _ => throw new UnauthorizedAccessException()
        };

        var notifications = recipientIds.Select(recipientId =>
            new Notification
            {
                UserId = recipientId,
                ActorUserId = userId,
                AppointmentId = appointment.Id,
                Type = notificationType,
                Title = "إلغاء حجز",
                Message =
                    $"تم إلغاء الحجز رقم {appointment.Id} " +
                    $"للمريض {appointment.Patient.FullName} " +
                    $"بتاريخ {appointment.TimeSlot.SlotDate:yyyy-MM-dd}."
            }).ToList();

        await _context.Notifications.AddRangeAsync(
            notifications,
            cancellationToken);

        // Save cancellation and notifications together.
        await _context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return true;
    }

    public async Task<bool> RescheduleBookingAsync(
    int appointmentId,
    int userId,
    UserRole role,
    DateOnly newDate,
    TimeOnly newStartTime,
    TimeOnly newEndTime,
    CancellationToken cancellationToken = default)
    {
        if (appointmentId <= 0 || userId <= 0 ||
            newDate == default ||
            newStartTime >= newEndTime ||
            newEndTime.ToTimeSpan() - newStartTime.ToTimeSpan()
                != TimeSpan.FromHours(1))
        {
            throw new InvalidOperationException(
                "بيانات الموعد الجديد غير صحيحة.");
        }

        var newStartDateTime = newDate.ToDateTime(newStartTime);

        if (newStartDateTime <= DateTime.Now)
            throw new InvalidOperationException(
                "لا يمكن اختيار موعد في الماضي.");

        // Get current booking information
        var bookingInfo = await _context.Appointments
            .AsNoTracking()
            .Where(a => a.Id == appointmentId)
            .Select(a => new
            {
                a.ClinicId,
                a.DoctorId,
                OldDate = a.TimeSlot.SlotDate,
                OldStartTime = a.TimeSlot.StartTime
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (bookingInfo is null)
            return false;

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        // Lock old and new booking periods in a fixed order.
        var lockResources = new[]
        {
        $"TABIBK:Booking:{bookingInfo.ClinicId}:{bookingInfo.OldDate:yyyyMMdd}:{bookingInfo.OldStartTime:HHmm}",
        $"TABIBK:Booking:{bookingInfo.ClinicId}:{newDate:yyyyMMdd}:{newStartTime:HHmm}"
    }
        .Distinct()
        .OrderBy(x => x, StringComparer.Ordinal)
        .ToList();

        foreach (var lockResource in lockResources)
        {
            await using var dbCommand =
                _context.Database.GetDbConnection().CreateCommand();

            dbCommand.Transaction = transaction.GetDbTransaction();

            dbCommand.CommandText = """
            DECLARE @result int;

            EXEC @result = sp_getapplock
                @Resource = @resource,
                @LockMode = 'Exclusive',
                @LockOwner = 'Transaction',
                @LockTimeout = 10000;

            SELECT @result;
            """;

            var parameter = dbCommand.CreateParameter();
            parameter.ParameterName = "@resource";
            parameter.Value = lockResource;
            dbCommand.Parameters.Add(parameter);

            var lockResult = Convert.ToInt32(
                await dbCommand.ExecuteScalarAsync(cancellationToken));

            if (lockResult < 0)
                throw new InvalidOperationException(
                    "تعذر تأمين فترة الحجز، حاول مرة أخرى.");
        }

        // Reload appointment after locking
        var appointment = await _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
                .ThenInclude(d => d.User)
            .Include(a => a.TimeSlot)
            .FirstOrDefaultAsync(
                a => a.Id == appointmentId,
                cancellationToken);

        if (appointment is null)
            return false;

        var hasPermission = role switch
        {
            UserRole.Patient =>
                appointment.Patient.UserId == userId,

            UserRole.Doctor =>
                appointment.Doctor.UserId == userId,

            UserRole.Admin => true,

            _ => false
        };

        if (!hasPermission)
            throw new UnauthorizedAccessException(
                "ليس لديك صلاحية لتعديل هذا الحجز.");

        if (appointment.Status != AppointmentStatus.Pending &&
            appointment.Status != AppointmentStatus.Confirmed)
        {
            throw new InvalidOperationException(
                "لا يمكن تعديل هذا الحجز في حالته الحالية.");
        }

        // Same period: nothing to change
        if (appointment.TimeSlot.SlotDate == newDate &&
            appointment.TimeSlot.StartTime == newStartTime &&
            appointment.TimeSlot.EndTime == newEndTime)
        {
            return true;
        }

        var clinic = await _context.Clinics
            .Include(c => c.Doctor)
                .ThenInclude(d => d.User)
            .FirstOrDefaultAsync(
                c => c.Id == appointment.ClinicId &&
                     c.DoctorId == appointment.DoctorId &&
                     c.IsActive &&
                     c.Doctor.User.IsActive &&
                     c.Doctor.User.IsVerified,
                cancellationToken);

        if (clinic is null)
            throw new InvalidOperationException(
                "العيادة أو الطبيب غير متاح حاليًا.");

        if (clinic.PatientsPerHour <= 0)
            throw new InvalidOperationException(
                "سعة الحجز غير محددة لهذه العيادة.");

        // Validate clinic working hours
        var isWorkingPeriod = await _context.ClinicWorkingPeriods
            .AnyAsync(p =>
                p.ClinicId == appointment.ClinicId &&
                p.IsActive &&
                p.DayOfWeek == newDate.DayOfWeek &&
                p.StartTime <= newStartTime &&
                p.EndTime >= newEndTime,
                cancellationToken);

        if (!isWorkingPeriod)
            throw new InvalidOperationException(
                "الموعد المختار خارج مواعيد عمل العيادة.");

        // Find or create new TimeSlot
        var newSlot = await _context.TimeSlots
            .FirstOrDefaultAsync(
                s => s.ClinicId == appointment.ClinicId &&
                     s.DoctorId == appointment.DoctorId &&
                     s.SlotDate == newDate &&
                     s.StartTime == newStartTime,
                cancellationToken);

        if (newSlot is null)
        {
            newSlot = new TimeSlot
            {
                ClinicId = appointment.ClinicId,
                DoctorId = appointment.DoctorId,
                SlotDate = newDate,
                StartTime = newStartTime,
                EndTime = newEndTime,
                Status = TimeSlotStatus.Available
            };

            _context.TimeSlots.Add(newSlot);
            await _context.SaveChangesAsync(cancellationToken);
        }

        if (newSlot.EndTime != newEndTime ||
            newSlot.Status == TimeSlotStatus.Blocked)
        {
            throw new InvalidOperationException(
                "الفترة المختارة غير متاحة للحجز.");
        }

        // Check new period capacity
        var activeBookings = await _context.Appointments
            .Where(a =>
                a.TimeSlotId == newSlot.Id &&
                a.Id != appointment.Id &&
                a.Status != AppointmentStatus.Cancelled)
            .Select(a => new
            {
                a.PatientId,
                a.QueueNumber
            })
            .ToListAsync(cancellationToken);

        if (activeBookings.Count >= clinic.PatientsPerHour)
            throw new InvalidOperationException(
                "الفترة المختارة مكتملة، برجاء اختيار موعد آخر.");

        if (activeBookings.Any(a =>
            a.PatientId == appointment.PatientId))
        {
            throw new InvalidOperationException(
                "يوجد حجز آخر لنفس المريض في الفترة المختارة.");
        }

        // Assign first available queue number
        var usedNumbers = activeBookings
            .Select(a => a.QueueNumber)
            .ToHashSet();

        var newQueueNumber = Enumerable
            .Range(1, clinic.PatientsPerHour)
            .First(n => !usedNumbers.Contains(n));

        // Update appointment
        // Update appointment
        appointment.TimeSlot = newSlot;
        appointment.TimeSlotId = newSlot.Id;
        appointment.QueueNumber = newQueueNumber;

        // Create notifications
        var recipientIds = new HashSet<int>
    {
        appointment.Patient.UserId,
        appointment.Doctor.UserId
    };

        var adminUserIds = await _context.Users
            .Where(u => u.Role == UserRole.Admin)
            .Select(u => u.Id)
            .ToListAsync(cancellationToken);

        foreach (var adminId in adminUserIds)
            recipientIds.Add(adminId);

        recipientIds.Remove(userId);

        var notifications = recipientIds.Select(recipientId =>
            new Notification
            {
                UserId = recipientId,
                ActorUserId = userId,
                AppointmentId = appointment.Id,
                Type = NotificationType.AppointmentRescheduled,
                Title = "تعديل موعد حجز",
                Message =
                    $"تم تعديل موعد الحجز رقم {appointment.Id} " +
                    $"للمريض {appointment.Patient.FullName} " +
                    $"إلى يوم {newDate:yyyy-MM-dd} " +
                    $"من {newStartTime:HH\\:mm} " +
                    $"إلى {newEndTime:HH\\:mm}."
            }).ToList();

        await _context.Notifications.AddRangeAsync(
            notifications,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return true;
    }
    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}