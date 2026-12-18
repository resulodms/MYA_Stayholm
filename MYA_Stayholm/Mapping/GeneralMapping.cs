using AutoMapper;
using MYA_Stayholm.Dtos.CategoryDtos;
using MYA_Stayholm.Dtos.ReservationDtos;
using MYA_Stayholm.Dtos.ReviewDtos;
using MYA_Stayholm.Entities;

namespace MYA_Stayholm.Mapping
{
    public class GeneralMapping:Profile
    {
        public GeneralMapping()
        {
            CreateMap<Category, CreateCategoryDto>().ReverseMap();
            CreateMap<Category, UpdateCategoryDto>().ReverseMap();
            CreateMap<Category, GetByIdCategoryDto>().ReverseMap();
            CreateMap<Category, ResultCategoryDto>().ReverseMap();

            CreateMap<Review, CreateReviewDto>().ReverseMap();
            CreateMap<Review, UpdateReviewDto>().ReverseMap();
            CreateMap<Review, GetByIdReviewDto>().ReverseMap();
            CreateMap<Review, ResultReviewDto>().ReverseMap();

            CreateMap<Reservation, ResultReservationDto>().ReverseMap();
            CreateMap<Reservation, CreateReservationDto>().ReverseMap();
            CreateMap<Reservation, UpdateReservationDto>().ReverseMap();
            CreateMap<Reservation, GetByIdReservationDto>().ReverseMap();


        }
    }
}
