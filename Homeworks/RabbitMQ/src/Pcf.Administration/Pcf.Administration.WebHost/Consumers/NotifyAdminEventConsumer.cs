using MassTransit;
using Pcf.Administration.Core.Services;
using Pcf.Common.DTO;
using System;
using System.Threading.Tasks;

namespace Pcf.Administration.WebHost.Consumers
{
    public class NotifyAdminEventConsumer : IConsumer<NotifyAdminAboutPartnerManagerPromoCodeDTO>
    {
        private readonly IEmployeeService _employeeService;
        public NotifyAdminEventConsumer(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public async Task Consume(ConsumeContext<NotifyAdminAboutPartnerManagerPromoCodeDTO> context)
        {
            await _employeeService.UpdateAppliedPromocodesAsync(context.Message.EmployeeGuid);
        }
    }
}
