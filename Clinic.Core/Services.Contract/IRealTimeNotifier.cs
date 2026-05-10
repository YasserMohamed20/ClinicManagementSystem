using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Core.Services.Contract
{
    public interface IRealTimeNotifier
    {
        Task SendToDoctor( string doctorId, string title, string message);
  
    }
}
