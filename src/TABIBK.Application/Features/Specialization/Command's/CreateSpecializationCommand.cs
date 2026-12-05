using MediatR;

public record CreateSpecializationCommand(
    string NameAr,
    string NameEn,
     string? IconUrl


) : IRequest<int>;