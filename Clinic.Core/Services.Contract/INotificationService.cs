using Clinic.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Core.Services.Contract
{
    public interface INotificationService
    {
        public Task<Notification> SendPatientAddedNotification(string userId, string patientName);

    }
}
