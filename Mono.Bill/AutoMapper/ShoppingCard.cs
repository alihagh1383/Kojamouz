using AutoMapper;
using Mono.Bill.Data;
using Mono.Bill.DTO;

namespace Mono.Bill.AutoMapper
{
    public class ShoppingCard : Profile
    {
        public ShoppingCard()
        {
            CreateMap<ShoppingCardModel, ShoppingCardGet>();
        }
    }
}
