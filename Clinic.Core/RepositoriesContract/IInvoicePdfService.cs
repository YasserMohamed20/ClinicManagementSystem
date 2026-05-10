using Clinic.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Core.RepositoriesContract
{
    public interface IInvoicePdfService
    {
        byte[] GenerateInvoicePdf(Invoice invoice, Appointment appointment);

    }
}
