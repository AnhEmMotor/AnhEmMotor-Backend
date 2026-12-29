using API_Transport_Management.Application.Services;
using API_Transport_Management.Models.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Transport_Management.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [Authorize]
    public class TripController : ControllerBase
    {
        private readonly IS_Trip _s_Trip;

        public TripController(IS_Trip trip)
        {
            _s_Trip = trip;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromQuery] MReq_Trip request)
        {
            var res = await _s_Trip.Create(request);
            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> CreateDirect([FromQuery] MReq_Trip_CreateDirect request)
        {
            var res = await _s_Trip.CreateDirect(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromQuery] MReq_Trip_Update request)
        {
            var res = await _s_Trip.Update(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Cancel([FromQuery] int id, [FromQuery] int supplierId)
        {
            var res = await _s_Trip.Cancel(id, supplierId);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> CancelByIncident([FromQuery] MReq_Trip_CancelByIncident request)
        {
            var res = await _s_Trip.CancelByIncident(request);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] int id, [FromQuery] int supplierId)
        {
            var res = await _s_Trip.GetById(id, supplierId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByFullParam([FromQuery] MReq_Trip_FullParam request)
        {
            var res = await _s_Trip.GetListByFullParam(request);
            return Ok(res);
        }
    }
}
