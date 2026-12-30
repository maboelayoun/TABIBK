using MediatR;

namespace TABIBK.Application.Features.Notifications.Commands.MarkNotificationAsRead;

public record MarkNotificationAsReadCommand(
    int NotificationId,
    int UserId
) : IRequest<bool>;