using AutoMapper;
using Mono.Data.Bill;
using Mono.DTO.bill;

namespace Mono.AutoMapper.Web
{
    public class ShoppingCard : Profile
    {
        public ShoppingCard()
        {
            CreateMap<ShoppingCardModel, ShoppingCardGet>();
        }
    }
}
