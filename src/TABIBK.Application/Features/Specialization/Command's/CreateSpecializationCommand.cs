using MediatR;

public record CreateSpecializationCommand(
    string NameAr,
    string NameEn
  
  
) : IRequest<int>;