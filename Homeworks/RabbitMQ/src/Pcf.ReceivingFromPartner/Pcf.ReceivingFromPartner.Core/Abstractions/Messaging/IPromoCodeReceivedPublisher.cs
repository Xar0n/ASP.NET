using System.Threading.Tasks;
using Pcf.ReceivingFromPartner.Core.Domain;

namespace Pcf.ReceivingFromPartner.Core.Abstractions.Messaging
{
    public interface IPromoCodeReceivedPublisher
    {
        Task PublishAsync(PromoCode promoCode);
    }
}
