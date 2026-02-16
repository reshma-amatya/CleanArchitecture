using Application.TransPostService.DTOs;
using AutoMapper;
using Domain.TransPostService.Entities;

namespace Application.TransPostService.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            //CreateMap<Transaction, TransactionDto>()
            //    .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()));
            CreateMap<Transaction, TransactionDto>();
        }
    }
}
