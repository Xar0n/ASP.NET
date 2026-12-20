using Google.Protobuf.WellKnownTypes;
using Pcf.Contracts.GivingToCustomer;
using Pcf.ReceivingFromPartner.Core.Abstractions.Gateways;
using Pcf.ReceivingFromPartner.Core.Domain;
using System.Threading.Tasks;

namespace Pcf.ReceivingFromPartner.Integration;

public class GivingPromoCodeToCustomerGrpcGateway
    : IGivingPromoCodeToCustomerGateway
{
    private readonly PromocodeDistribution.PromocodeDistributionClient _client;

    public GivingPromoCodeToCustomerGrpcGateway(
        PromocodeDistribution.PromocodeDistributionClient client)
    {
        _client = client;
    }

    public async Task GivePromoCodeToCustomer(PromoCode promoCode)
    {
        var request = new GivePromoCodeRequest
        {
            PromoCodeId = promoCode.Id.ToString(),
            PartnerId = promoCode.PartnerId.ToString(),
            PreferenceId = promoCode.PreferenceId.ToString(),
            PromoCode = promoCode.Code,
            ServiceInfo = promoCode.ServiceInfo,
            BeginDate = Timestamp.FromDateTime(
                promoCode.BeginDate.ToUniversalTime()),
            EndDate = Timestamp.FromDateTime(
                promoCode.EndDate.ToUniversalTime())
        };

        await _client.GiveToCustomersAsync(request);
    }
}