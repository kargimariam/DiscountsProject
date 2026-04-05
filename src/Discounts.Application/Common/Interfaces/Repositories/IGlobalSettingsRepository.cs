using Discounts.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Common.Interfaces.Repositories
{
    public interface IGlobalSettingsRepository
    {
        Task<GlobalSetting?> GetAsync(CancellationToken ct);
    }
}
