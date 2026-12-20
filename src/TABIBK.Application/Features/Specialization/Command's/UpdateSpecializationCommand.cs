using MediatR;
using Microsoft.AspNetCore.Http;
using System;

namespace TABIBK.Application.Features.Specializations.UpdateSpecialization;

public record UpdateSpecializationCommand(
    int Id,
    string NameAr,
    string NameEn,
    DateTime UpdatedDate,
    bool IsActive,
    IFormFile? IconUrl
) : IRequest<bool>;