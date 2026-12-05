using MediatR;
using System;

namespace TABIBK.Application.Features.Specializations.UpdateSpecialization;

public record UpdateSpecializationCommand(
    int Id,
    string NameAr,
    string NameEn,
    DateTime UpdatedDate,
    bool IsActive,
    string? IconUrl
) : IRequest<bool>;