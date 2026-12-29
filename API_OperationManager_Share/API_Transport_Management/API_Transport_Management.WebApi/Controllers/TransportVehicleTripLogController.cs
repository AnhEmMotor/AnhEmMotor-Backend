using API_Transport_Management.Application.Services;
using API_Transport_Management.Models.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Transport_Management.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [Authorize]
    public class TransportVehicleTripLogController : ControllerBase
    {
        private readonly IS_TransportVehicleTripLog _s_TransportVehicleTripLog;

        public TransportVehicleTripLogController(IS_TransportVehicleTripLog transportVehicleTripLog)
        {
            _s_TransportVehicleTripLog = transportVehicleTripLog;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromQuery] MReq_TransportVehicleTripLog request)
        {
            var res = await _s_TransportVehicleTripLog.Create(request);
            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> ProcessPendingGps([FromQuery] MReq_TransportVehicleTripLog_ProcessPendingGps request)
        {
            var res = await _s_TransportVehicleTripLog.ProcessPendingGps(request);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByFullParam([FromQuery] MReq_TransportVehicleTripLog_FullParam request)
        {
            var res = await _s_TransportVehicleTripLog.GetListByFullParam(request);
            return Ok(res);
        }
    }
}
