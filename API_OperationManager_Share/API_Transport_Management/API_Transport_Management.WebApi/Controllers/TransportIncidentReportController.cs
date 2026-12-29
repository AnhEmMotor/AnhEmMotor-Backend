using API_Transport_Management.Application.Services;
using API_Transport_Management.Models.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Transport_Management.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [Authorize]
    public class TransportIncidentReportController : ControllerBase
    {
        private readonly IS_TransportIncidentReport _s_TransportIncidentReport;

        public TransportIncidentReportController(IS_TransportIncidentReport transportIncidentReport)
        {
            _s_TransportIncidentReport = transportIncidentReport;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromQuery] MReq_TransportIncidentReport request)
        {
            var res = await _s_TransportIncidentReport.Create(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Resolve([FromQuery] MReq_TransportIncidentReport_Resolve request)
        {
            var res = await _s_TransportIncidentReport.Resolve(request);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] int id, [FromQuery] int supplierId)
        {
            var res = await _s_TransportIncidentReport.GetById(id, supplierId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByFullParam([FromQuery] MReq_TransportIncidentReport_FullParam request)
        {
            var res = await _s_TransportIncidentReport.GetListByFullParam(request);
            return Ok(res);
        }
    }
}
