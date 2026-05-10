using Microsoft.AspNetCore.SignalR;

namespace Clinic.Hubb 
{
    public class NotificationHub:Hub
    {

        public override async Task OnConnectedAsync()
        {
            var doctorId = Context.GetHttpContext()?
                .Request.Query["doctorId"];

            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                $"doctor-{doctorId}");

            await base.OnConnectedAsync();
        }

    }
}
