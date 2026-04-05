using Discounts.Application.Common.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.System.Queries.GetSettings
{
    public record GetSettingsQuery : IRequest<GlobalSettingsDto>;
}
