using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Domain.Entities;

namespace TABIBK.Application.Interfaces;

public interface INotificationRepository
{
    Task AddRangeAsync(
        IEnumerable<Notification> notifications,
        CancellationToken cancellationToken = default);

    Task<List<Notification>> GetByUserIdAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<int> GetUnreadCountAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<bool> MarkAsReadAsync(
        int notificationId,
        int userId,
        CancellationToken cancellationToken = default);
}