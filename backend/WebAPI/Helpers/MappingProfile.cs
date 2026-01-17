using AutoMapper;
using Core.Entities;
using Core.Models.Request.ParkingLotRequest;
using Core.Models.Request.PricingRequest;
using Core.Models.Request.ProductRequest;
using Core.Models.Request.UserRequest;
using Presentation.Models.Presenter.ParkingLot;
using Presentation.Models.Presenter.Product;
using Presentation.Models.Presenter.User;

namespace Presentation.Helpers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ProductFormPresenter, UpdatePricingRequest>().ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.Id));
            CreateMap<ProductFormPresenter, AddProductRequest>();
            CreateMap<ParkingLotFormPresenter, AddParkingLotRequest>();
            CreateMap<ParkingLot, GetParkingLotDetailForProviderPresenter>();
            CreateMap<UpdateProfilePresenter, UpdateUserProfileRequest>();
        }
    }
}
