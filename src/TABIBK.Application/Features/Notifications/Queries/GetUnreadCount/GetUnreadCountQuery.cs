using MediatR;

namespace TABIBK.Application.Features.Notifications.Queries.GetUnreadCount;

public record GetUnreadCountQuery(int UserId)
    : IRequest<int>;