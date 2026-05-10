using Clinic.Core.Services.Contract;
using Clinic.Hubb;
using Microsoft.AspNetCore.SignalR;

namespace Clinic.Helper
{
    public class SignalRNotifier: IRealTimeNotifier
    {
        private readonly IHubContext<NotificationHub> _hubContext;

        public SignalRNotifier(
        IHubContext<NotificationHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task SendToDoctor(string doctorId, string title, string message)
        {
            await _hubContext.Clients.Group($"doctor-{doctorId}").SendAsync("ReceiveNotification", new { title, message });
        }
    }
}
