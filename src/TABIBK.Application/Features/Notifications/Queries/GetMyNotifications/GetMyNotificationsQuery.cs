using MediatR;
using System.Collections.Generic;
using TABIBK.Application.Features.Notifications.DTOs;

namespace TABIBK.Application.Features.Notifications.Queries.GetMyNotifications;

public record GetMyNotificationsQuery(int UserId)
    : IRequest<List<NotificationDto>>;