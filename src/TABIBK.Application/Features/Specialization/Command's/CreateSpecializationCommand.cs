using MediatR;
using Microsoft.AspNetCore.Http;


public record CreateSpecializationCommand(
    string NameAr,
    string NameEn,
    IFormFile IconUrl


) : IRequest<int>;