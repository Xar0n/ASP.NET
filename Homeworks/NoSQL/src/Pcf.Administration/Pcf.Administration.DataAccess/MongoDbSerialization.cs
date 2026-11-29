using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.Serializers;
using Pcf.Administration.Core.Domain.Administration;

namespace Pcf.Administration.DataAccess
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
                "PcfGuidAsString",
                new ConventionPack { new GuidAsStringConvention() },
                type => type.Namespace != null &&
                        type.Namespace.StartsWith("Pcf.Administration.Core.Domain", StringComparison.Ordinal));

            if (!BsonClassMap.IsClassMapRegistered(typeof(Employee)))
            {
                BsonClassMap.RegisterClassMap<Employee>(classMap =>
                {
                    classMap.AutoMap();

                    if (classMap.GetMemberMap(nameof(Employee.FullName)) != null)
                    {
                        classMap.UnmapMember(employee => employee.FullName);
                    }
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
