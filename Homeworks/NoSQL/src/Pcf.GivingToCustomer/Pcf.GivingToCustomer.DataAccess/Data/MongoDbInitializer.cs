using System.Collections.Generic;
using System.Linq;
using Pcf.GivingToCustomer.Core.Domain;

namespace Pcf.GivingToCustomer.DataAccess.Data
{
    public class MongoDbInitializer
        : IDbInitializer
    {
        private readonly MongoDbContext _context;

        public MongoDbInitializer(MongoDbContext context)
        {
            _context = context;
        }

        public void InitializeDb()
        {
            _context.DropCollection<Preference>();
            _context.DropCollection<Customer>();
            _context.DropCollection<PromoCode>();

            var preferences = FakeDataFactory.Preferences;
            var customers = FakeDataFactory.Customers;

            foreach (var customer in customers)
            {
                customer.PromoCodes ??= new List<PromoCodeCustomer>();

                if (customer.Preferences == null)
                {
                    continue;
                }

                foreach (var preferenceLink in customer.Preferences)
                {
                    preferenceLink.Preference = preferences
                        .FirstOrDefault(preference => preference.Id == preferenceLink.PreferenceId);
                }
            }

            _context.GetCollection<Preference>().InsertMany(preferences);
            _context.GetCollection<Customer>().InsertMany(customers);
        }
    }
}
