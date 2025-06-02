using AutoMapper;
using Mono.Data.Bill;
using Mono.Events.Wallet;

namespace Mono.AutoMapper.Bill
{
    public class ExternalPayment : Profile
    {
        public ExternalPayment()
        {
            CreateMap<ExternalPaymentModel, SubmitExternalPayment>();
        }
    }
}
