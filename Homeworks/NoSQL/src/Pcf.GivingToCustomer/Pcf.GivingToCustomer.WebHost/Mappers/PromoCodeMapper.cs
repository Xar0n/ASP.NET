using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Pcf.GivingToCustomer.Core.Domain;
using Pcf.GivingToCustomer.WebHost.Models;

 namespace Pcf.GivingToCustomer.WebHost.Mappers
{
    public class PromoCodeMapper
    {
        public static PromoCode MapFromModel(GivePromoCodeRequest request, Preference preference, IEnumerable<Customer> customers) {

            var promocode = new PromoCode();
            promocode.Id = request.PromoCodeId == Guid.Empty
                ? Guid.NewGuid()
                : request.PromoCodeId;
            
            promocode.PartnerId = request.PartnerId;
            promocode.Code = request.PromoCode;
            promocode.ServiceInfo = request.ServiceInfo;
           
            promocode.BeginDate = DateTime.Parse(request.BeginDate);
            promocode.EndDate = DateTime.Parse(request.EndDate);

            promocode.Preference = preference;
            promocode.PreferenceId = preference.Id;

            promocode.Customers = new List<PromoCodeCustomer>();

            foreach (var item in customers)
            {
                promocode.Customers.Add(new PromoCodeCustomer()
                {
                    Id = Guid.NewGuid(),
                    CustomerId = item.Id,
                    PromoCodeId = promocode.Id
                });
            };

            return promocode;
        }

        public static PromoCodeCustomer MapCustomerLink(PromoCode promoCode, Guid customerId)
        {
            return new PromoCodeCustomer()
            {
                Id = Guid.NewGuid(),
                CustomerId = customerId,
                PromoCodeId = promoCode.Id,
                PromoCode = new PromoCode()
                {
                    Id = promoCode.Id,
                    Code = promoCode.Code,
                    ServiceInfo = promoCode.ServiceInfo,
                    BeginDate = promoCode.BeginDate,
                    EndDate = promoCode.EndDate,
                    PartnerId = promoCode.PartnerId,
                    PreferenceId = promoCode.PreferenceId,
                    Preference = promoCode.Preference
                }
            };
        }
    }
}
