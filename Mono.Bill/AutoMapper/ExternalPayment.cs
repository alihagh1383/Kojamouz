using AutoMapper;
using Mono.Bill.Data;
using Mono.Events.Wallet;

namespace Mono.Bill.AutoMapper
{
    public class ExternalPayment : Profile
    {
        public ExternalPayment()
        {
            CreateMap<ExternalPaymentModel, SubmitExternalPayment>();
        }
    }
}
