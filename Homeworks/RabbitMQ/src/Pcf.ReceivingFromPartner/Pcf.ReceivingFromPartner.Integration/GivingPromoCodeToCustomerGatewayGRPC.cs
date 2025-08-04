using GivingPromoCodeGRPCClient;
using Grpc.Net.Client;
using Pcf.ReceivingFromPartner.Core.Abstractions.Gateways;
using Pcf.ReceivingFromPartner.Core.Domain;
using Pcf.ReceivingFromPartner.Integration.Dto;
using System.Threading.Tasks;

namespace Pcf.ReceivingFromPartner.Integration
{
    public class GivingPromoCodeToCustomerGatewayGRPC : IGivingPromoCodeToCustomerGateway
    {
        private readonly string _grpcServerAddress;

        public GivingPromoCodeToCustomerGatewayGRPC(string grpcServerAddress)
        {
            _grpcServerAddress = grpcServerAddress;
        }

        public async Task GivePromoCodeToCustomer(PromoCode promoCode)
        {
            var dto = new GivePromoCodeToCustomerDto()
            {
                PartnerId = promoCode.Partner.Id,
                BeginDate = promoCode.BeginDate.ToShortDateString(),
                EndDate = promoCode.EndDate.ToShortDateString(),
                PreferenceId = promoCode.PreferenceId,
                PromoCode = promoCode.Code,
                ServiceInfo = promoCode.ServiceInfo,
                PartnerManagerId = promoCode.PartnerManagerId
            };

            using var channel = GrpcChannel.ForAddress(_grpcServerAddress);

            var client = new GivePromoCodeToCustomerService.GivePromoCodeToCustomerServiceClient(channel);

            var reply = client.GivePromoCodeToCustomer(new GivePromoCodeToCustomerRequest
            {
                ServiceInfo = promoCode.ServiceInfo,
                PartnerId = promoCode.PartnerId.ToString(),
                PromoCodeId = promoCode.Id.ToString(),
                PromoCode = promoCode.Code,
                PreferenceId = promoCode.PreferenceId.ToString(),
                BeginDate = promoCode.BeginDate.ToString(),
                EndDate = promoCode.EndDate.ToString(),
                PartnerManagerId = promoCode.PartnerManagerId.ToString()
            });
        }
    }
}
