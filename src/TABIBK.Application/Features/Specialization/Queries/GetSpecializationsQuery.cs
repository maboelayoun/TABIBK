using MediatR;
using System.Collections.Generic;
using TABIBK.Domain.Entities;

public record GetSpecializationsQuery()
    : IRequest<List<Specialization>>;