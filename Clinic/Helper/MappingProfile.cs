using AutoMapper;
using Clinic.Core.Entities;
using Clinic.DTO;

namespace Clinic.Helper
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Appointment, AppointmentToReturnDto>()
                   .ForMember(d => d.Patient, o => o.MapFrom(s => s.Patient));
            CreateMap<Patient, PatientToReturnDto>();
            CreateMap<Appointment, CreateAppointmentDto>().ReverseMap();
            CreateMap<AppUser, UserToReturnDto>();
            //CreateMap<Invoice, InvoiceToReturnDto>().ForMember(d => d.Appointment, o => o.MapFrom(s => new
            //{

            //    s.Appointment.Patient.Name,
            //    s.Appointment.VisitType,
            //    s.Appointment.Patient.Age,
           
            //}));

            //CreateMap<Invoice, InvoiceToReturnDto>()
            //          .ForMember(d => d.Appointment, o => o.MapFrom(s => s.Appointment.Patient.Name));
        }
    }
}
