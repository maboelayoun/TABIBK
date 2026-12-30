using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Domain.Entities;

public interface IClinicWorkingPeriodRepository
{
    //Task<bool> HasOverlapAsync(
    //    int clinicId,
    //    DayOfWeek dayOfWeek,
    //    TimeOnly startTime,
    //    TimeOnly endTime,
    //    CancellationToken cancellationToken = default);

    Task<int> AddAsync(
        ClinicWorkingPeriod period,
        CancellationToken cancellationToken = default);

    Task<List<ClinicWorkingPeriod>> GetByClinicIdAsync(
    int clinicId,
    CancellationToken cancellationToken = default);
    Task<ClinicWorkingPeriod?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<bool> HasOverlapAsync(
        int clinicId,
        DayOfWeek dayOfWeek,
        TimeOnly startTime,
        TimeOnly endTime,
        int? excludePeriodId = null,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        ClinicWorkingPeriod period,
        CancellationToken cancellationToken = default);
}