using AutoMapper;
using CafeLatte.Application.CoffeeShops.Commands;
using CafeLatte.Application.CoffeeShops.DTOs;
using CafeLatte.Domain.Models;

namespace CafeLatte.Application.Mappings;

// TODO: Implement the CoffeeShopMappingProfile
public class CoffeeShopMappingProfile : Profile
{
    public CoffeeShopMappingProfile()
    {
        // Explicit mapping for CoffeeShop creation
        CreateMap<CreateCoffeeShopCommand, CoffeeShop>()
            .ConstructUsing(src => new CoffeeShop(
                Guid.NewGuid(),
                src.CoffeeShopDto.Name,
                src.CoffeeShopDto.Address,
                src.CoffeeShopDto.OpeningTime,
                src.CoffeeShopDto.ClosingTime,
                src.CoffeeShopDto.Location,
                src.CoffeeShopDto.Rating
            ));

        // Explicit mapping for CoffeeShop updates
        CreateMap<CoffeeShopDetailsDto, CoffeeShop>()
            .ConstructUsing(src => new CoffeeShop(
                src.Id,
                src.Name,
                src.Address,
                src.OpeningTime,
                src.ClosingTime,
                src.Location,
                src.Rating
            ));

        CreateMap<CoffeeShop, CoffeeShopDetailsDto>()
            .ForMember(dest => dest.IsOpen, opt => opt.MapFrom(src =>
                DateTime.Now.TimeOfDay >= src.OpeningTime && DateTime.Now.TimeOfDay <= src.ClosingTime));
    }
}