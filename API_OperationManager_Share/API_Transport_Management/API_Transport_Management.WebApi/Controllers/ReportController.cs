using API_Transport_Management.Application.Services;
using API_Transport_Management.Models.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Transport_Management.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [Authorize]
    public class ReportController : ControllerBase
    {
        private readonly IS_Report _s_Report;

        public ReportController(IS_Report report)
        {
            _s_Report = report;
        }

        [HttpGet]
        public async Task<IActionResult> GetOverview([FromQuery] MReq_Report_Overview request)
        {
            var res = await _s_Report.GetOverview(request);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetOperationDetail([FromQuery] MReq_Report_OperationDetail request)
        {
            var res = await _s_Report.GetOperationDetail(request);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetExpenseDetail([FromQuery] MReq_Report_ExpenseDetail request)
        {
            var res = await _s_Report.GetExpenseDetail(request);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetIncidentDetail([FromQuery] MReq_Report_IncidentDetail request)
        {
            var res = await _s_Report.GetIncidentDetail(request);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetFleetUsageDetail([FromQuery] MReq_Report_FleetUsageDetail request)
        {
            var res = await _s_Report.GetFleetUsageDetail(request);
            return Ok(res);
        }
    }
}
