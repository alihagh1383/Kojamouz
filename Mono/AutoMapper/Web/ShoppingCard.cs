using AutoMapper;
using Mono.Data.Web;
using Mono.DTO.Web;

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
