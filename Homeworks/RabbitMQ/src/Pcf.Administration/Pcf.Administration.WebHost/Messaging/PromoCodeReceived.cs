using System;

namespace Pcf.Administration.WebHost.Messaging
{
    /// <summary>
    /// Контракт события о получении промокода (дублируется в каждом сервисе).
    /// </summary>
    public class PromoCodeReceived
    {
        public Guid PromoCodeId { get; set; }

        public string PromoCode { get; set; }

        public string ServiceInfo { get; set; }

        public Guid PartnerId { get; set; }

        public Guid PreferenceId { get; set; }

        public string BeginDate { get; set; }

        public string EndDate { get; set; }

        public Guid? PartnerManagerId { get; set; }
    }
}
