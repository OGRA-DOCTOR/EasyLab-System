using AutoMapper;
using EasyLab.Core.DTOs;
using EasyLab.Core.Models;

namespace EasyLab.Server.Api.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // This creates a two-way map between Patient and PatientDto
            CreateMap<Patient, PatientDto>().ReverseMap();
            CreateMap<Test, TestDto>().ReverseMap();
            CreateMap<Order, OrderDto>().ReverseMap();
            CreateMap<OrderLine, OrderLineDto>().ReverseMap();
            CreateMap<Invoice, InvoiceDto>().ReverseMap();
            CreateMap<ReferenceRange, ReferenceRangeDto>().ReverseMap();
            CreateMap<InventoryItem, InventoryItemDto>().ReverseMap();
        }
    }
}