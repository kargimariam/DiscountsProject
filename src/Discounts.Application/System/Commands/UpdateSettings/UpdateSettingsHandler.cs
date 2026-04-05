using Discounts.Application.Common.Interfaces;
using Discounts.Application.Common.Interfaces.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.System.Commands.UpdateSettings
{
    public class UpdateSettingsHandler : IRequestHandler<UpdateSettingsCommand>
    {
        private readonly IGlobalSettingsRepository _settingsRepo;
        private readonly IUnitOfWork _unitOfWork;
        public UpdateSettingsHandler(IGlobalSettingsRepository settingsRepo, IUnitOfWork unitOfWork)
        {
            _settingsRepo = settingsRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(UpdateSettingsCommand request, CancellationToken ct)
        {
            var settings = await _settingsRepo.GetAsync(ct);

            if (settings != null)
            {
                settings.BookingDurationMinutes = request.BookingDurationMinutes;
                settings.MerchantEditPeriodHours = request.MerchantEditPeriodHours;

                await _unitOfWork.SaveChangesAsync(ct);

            }
        }
    }
}
