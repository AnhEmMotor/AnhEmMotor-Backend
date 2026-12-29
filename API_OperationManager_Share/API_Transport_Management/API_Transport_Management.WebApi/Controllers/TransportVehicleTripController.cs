using API_Transport_Management.Application.Services;
using API_Transport_Management.Models.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Transport_Management.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [Authorize]
    public class TransportVehicleTripController : ControllerBase
    {
        private readonly IS_TransportVehicleTrip _s_TransportVehicleTrip;

        public TransportVehicleTripController(IS_TransportVehicleTrip transportVehicleTrip)
        {
            _s_TransportVehicleTrip = transportVehicleTrip;
        }

        [HttpPut]
        public async Task<IActionResult> Start([FromQuery] MReq_TransportVehicleTrip_Start request)
        {
            var res = await _s_TransportVehicleTrip.Start(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Complete([FromQuery] MReq_TransportVehicleTrip_Complete request)
        {
            var res = await _s_TransportVehicleTrip.Complete(request);
            return Ok(res);
        }
    }
}
