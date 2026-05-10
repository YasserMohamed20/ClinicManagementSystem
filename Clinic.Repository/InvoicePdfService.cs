using Clinic.Core.Entities;
using Clinic.Core.RepositoriesContract;
using QuestPDF.Fluent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Repository
{
    public class InvoicePdfService : IInvoicePdfService
    {
        public byte[] GenerateInvoicePdf(Invoice invoice, Appointment appointment)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header()
                        .Text("Invoice")
                        .FontSize(25)
                        .Bold();

                    page.Content().Column(col =>
                    {
                        col.Item().Text($"Invoice Number: {invoice.InvoiceNumber}");
                        col.Item().Text($"Patient Name: {appointment.Patient.Name}");
                        col.Item().Text($"Age: {appointment.Patient.Age}");
                        col.Item().Text($"Price: {invoice.AmountOfPrice}");
                        col.Item().Text($"Visit Type: {appointment.VisitType}");
                        col.Item().Text($"Date: {invoice.CreatedAt}");
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text("Clinic System");
                });
            });

            return document.GeneratePdf();
        }
    }
}
