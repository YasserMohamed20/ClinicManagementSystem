using Clinic.Core.Entities;
using Clinic.Core.RepositoriesContract;
using Clinic.Core.Services.Contract;
using Clinic.Repository;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IGenericRepository<Notification> _notificationRepo;
        private readonly IRealTimeNotifier _notifier;

        public NotificationService(
            IGenericRepository<Notification> notificationRepo,
            IRealTimeNotifier notifier)
        {
            _notificationRepo = notificationRepo;
            _notifier = notifier;
        }

        public async Task<Notification> SendPatientAddedNotification(string userId, string patientName)
        {
            // 1️⃣ Create Notification Object
            var notification = new Notification
            {
                UserId = userId,
                Title = "مريض جديد",
                Message = $"تم إضافة المريض {patientName}"
            };

            // 2️⃣ Save in DB
            await _notificationRepo.AddAsync(notification);

            // 3️⃣ Send Real-time (SignalR)
            await _notifier.SendToDoctor(
                userId,
                notification.Title,
                notification.Message);
            return notification;

        }
    }
}
