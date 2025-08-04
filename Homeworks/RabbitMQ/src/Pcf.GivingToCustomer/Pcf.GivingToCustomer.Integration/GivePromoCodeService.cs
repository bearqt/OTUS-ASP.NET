using GivingPromoCodeGRPCService;
using Grpc.Core;
using Pcf.GivingToCustomer.Common.Mappers;
using Pcf.GivingToCustomer.Common.Models;
using Pcf.GivingToCustomer.Core.Abstractions.Repositories;
using Pcf.GivingToCustomer.Core.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Pcf.GivingToCustomer.Integration
{
    public class GivePromoCodeService : GivePromoCodeToCustomerService.GivePromoCodeToCustomerServiceBase
    {
        private readonly IRepository<PromoCode> _promoCodesRepository;
        private readonly IRepository<Preference> _preferencesRepository;
        private readonly IRepository<Customer> _customersRepository;

        public GivePromoCodeService(IRepository<PromoCode> promoCodesRepository,
            IRepository<Preference> preferencesRepository, IRepository<Customer> customersRepository)
        {
            _promoCodesRepository = promoCodesRepository;
            _preferencesRepository = preferencesRepository;
            _customersRepository = customersRepository;
        }


        public override async Task<GivePromoCodeToCustomerResponse> GivePromoCodeToCustomer(GivePromoCodeToCustomerRequest request, ServerCallContext context)
        {
            //Получаем предпочтение по имени
            var preference = await _preferencesRepository.GetByIdAsync(Guid.Parse(request.PreferenceId));

            if (preference == null)
            {
                return null;
            }

            // Получаем клиентов с этим предпочтением:
            var customers = await _customersRepository
                .GetWhere(d => d.Preferences.Any(x =>
                    x.Preference.Id == preference.Id));

            var givePromoCodeRequest = new GivePromoCodeRequest
            {
                ServiceInfo = request.ServiceInfo,
                PartnerId = Guid.Parse(request.PartnerId),
                PromoCodeId = Guid.Parse(request.PromoCodeId),
                PromoCode = request.PromoCode,
                PreferenceId = Guid.Parse(request.PreferenceId),
                BeginDate = request.BeginDate,
                EndDate = request.EndDate
            };
            PromoCode promoCode = PromoCodeMapper.MapFromModel(givePromoCodeRequest, preference, customers);

            await _promoCodesRepository.AddAsync(promoCode);

            return new GivePromoCodeToCustomerResponse
            {
                Message = "Yra! You molodec!"
            };
        }
    }
}
