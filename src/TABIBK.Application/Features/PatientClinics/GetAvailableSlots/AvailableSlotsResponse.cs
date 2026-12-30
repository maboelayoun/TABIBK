using System;
using System.Collections.Generic;

namespace TABIBK.Application.Features.PatientClinics.GetAvailableSlots;

public class AvailableSlotsResponse
{
    public DateOnly Date { get; set; }

    public List<AvailableSlotDto> Slots { get; set; } = new();
}