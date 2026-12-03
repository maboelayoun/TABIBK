using System.Threading;
using System.Threading.Tasks;

namespace TABIBK.Application.Interfaces;

public interface IEmailService
{
    Task SendAsync(string to, string subject, string body, CancellationToken cancellationToken = default);
}
