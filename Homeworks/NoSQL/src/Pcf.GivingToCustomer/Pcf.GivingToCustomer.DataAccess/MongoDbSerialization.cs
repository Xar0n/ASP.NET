using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.Serializers;
using Pcf.GivingToCustomer.Core.Domain;

namespace Pcf.GivingToCustomer.DataAccess
{
    public static class MongoDbSerialization
    {
        private static bool _isConfigured;

        public static void Configure()
        {
            if (_isConfigured)
            {
                return;
            }

            ConventionRegistry.Register(
                "PcfGivingToCustomerGuidAsString",
                new ConventionPack { new GuidAsStringConvention() },
                type => type.Namespace != null &&
                        type.Namespace.StartsWith("Pcf.GivingToCustomer.Core.Domain", StringComparison.Ordinal));

            if (!BsonClassMap.IsClassMapRegistered(typeof(Customer)))
            {
                BsonClassMap.RegisterClassMap<Customer>(classMap =>
                {
                    classMap.AutoMap();

                    if (classMap.GetMemberMap(nameof(Customer.FullName)) != null)
                    {
                        classMap.UnmapMember(customer => customer.FullName);
                    }
                });
            }

            if (!BsonClassMap.IsClassMapRegistered(typeof(CustomerPreference)))
            {
                BsonClassMap.RegisterClassMap<CustomerPreference>(classMap =>
                {
                    classMap.AutoMap();
                    classMap.UnmapMember(link => link.Customer);
                });
            }

            if (!BsonClassMap.IsClassMapRegistered(typeof(PromoCodeCustomer)))
            {
                BsonClassMap.RegisterClassMap<PromoCodeCustomer>(classMap =>
                {
                    classMap.AutoMap();
                    classMap.UnmapMember(link => link.Customer);
                });
            }

            _isConfigured = true;
        }

        private sealed class GuidAsStringConvention : ConventionBase, IMemberMapConvention
        {
            public void Apply(BsonMemberMap memberMap)
            {
                if (memberMap.MemberType == typeof(Guid))
                {
                    memberMap.SetSerializer(new GuidSerializer(BsonType.String));
                }
            }
        }
    }
}
