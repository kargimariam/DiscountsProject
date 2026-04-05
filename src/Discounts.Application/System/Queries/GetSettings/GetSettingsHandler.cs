using Discounts.Application.Common.Interfaces;
using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Discounts.Application.System.Queries.GetSettings
{
    public class GetSettingsHandler : IRequestHandler<GetSettingsQuery, GlobalSettingsDto>
    {
        private readonly IGlobalSettingsRepository _settingsRepo;

        public GetSettingsHandler(IGlobalSettingsRepository settingsRepo)
        {
            _settingsRepo = settingsRepo;
        }

        public async Task<GlobalSettingsDto> Handle(GetSettingsQuery request, CancellationToken ct)
        {
            var s = await _settingsRepo.GetAsync(ct);

            return new GlobalSettingsDto(
                s?.BookingDurationMinutes ?? 30,
                s?.MerchantEditPeriodHours ?? 24);
        }
    }
}
