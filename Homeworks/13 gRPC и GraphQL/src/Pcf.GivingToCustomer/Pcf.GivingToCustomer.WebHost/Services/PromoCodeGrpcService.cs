using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Pcf.Contracts.GivingToCustomer;
using Pcf.GivingToCustomer.Core.Abstractions.Repositories;
using Pcf.GivingToCustomer.Core.Domain;
using Pcf.GivingToCustomer.WebHost.Mappers;
using Pcf.GivingToCustomer.WebHost.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Pcf.GivingToCustomer.WebHost.Services;

public class PromoCodeGrpcService
    : PromocodeDistribution.PromocodeDistributionBase
{
    private readonly IRepository<PromoCode> _promoCodes;
    private readonly IRepository<Preference> _preferences;
    private readonly IRepository<Customer> _customers;

    public PromoCodeGrpcService(
        IRepository<PromoCode> promoCodes,
        IRepository<Preference> preferences,
        IRepository<Customer> customers)
    {
        _promoCodes = promoCodes;
        _preferences = preferences;
        _customers = customers;
    }

    public override async Task<GivePromoCodeResponse> GiveToCustomers(
        Contracts.GivingToCustomer.GivePromoCodeRequest request,
        ServerCallContext context)
    {
        if (!Guid.TryParse(request.PreferenceId, out var preferenceId) ||
            !Guid.TryParse(request.PromoCodeId, out var promoCodeId) ||
            !Guid.TryParse(request.PartnerId, out var partnerId))
        {
            throw new RpcException(
                new Status(StatusCode.InvalidArgument, "Некорректный Guid"));
        }

        var preference = await _preferences.GetByIdAsync(preferenceId);

        if (preference is null)
        {
            throw new RpcException(
                new Status(StatusCode.NotFound, "Предпочтение не найдено"));
        }

        var customers = await _customers.GetWhere(customer =>
            customer.Preferences.Any(x => x.Preference.Id == preferenceId));

        var model = new Models.GivePromoCodeRequest
        {
            PromoCodeId = promoCodeId,
            PartnerId = partnerId,
            PreferenceId = preferenceId,
            PromoCode = request.PromoCode,
            ServiceInfo = request.ServiceInfo,
            BeginDate = request.BeginDate.ToDateTime().ToString("O"),
            EndDate = request.EndDate.ToDateTime().ToString("O")
        };

        var promoCode = PromoCodeMapper.MapFromModel(
            model, preference, customers);

        await _promoCodes.AddAsync(promoCode);

        return new Contracts.GivingToCustomer.GivePromoCodeResponse
        {
            PromoCodeId = promoCode.Id.ToString(),
            CustomersCount = promoCode.Customers.Count
        };
    }
}