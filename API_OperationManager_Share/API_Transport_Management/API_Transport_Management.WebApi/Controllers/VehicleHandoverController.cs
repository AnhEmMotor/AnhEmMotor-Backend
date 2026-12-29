using API_Transport_Management.Application.Services;
using API_Transport_Management.Models.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Transport_Management.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [Authorize]
    public class VehicleHandoverController : ControllerBase
    {
        private readonly IS_VehicleHandover _s_VehicleHandover;

        public VehicleHandoverController(IS_VehicleHandover vehicleHandover)
        {
            _s_VehicleHandover = vehicleHandover;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromQuery] MReq_VehicleHandover request)
        {
            var res = await _s_VehicleHandover.Create(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromQuery] MReq_VehicleHandover request)
        {
            var res = await _s_VehicleHandover.Update(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatus([FromQuery] int id, [FromQuery] short status, [FromQuery] int supplierId)
        {
            var res = await _s_VehicleHandover.UpdateStatus(id, status, supplierId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] int id, [FromQuery] int supplierId)
        {
            var res = await _s_VehicleHandover.GetById(id, supplierId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByFullParam([FromQuery] MReq_VehicleHandover_FullParam request)
        {
            var res = await _s_VehicleHandover.GetListByFullParam(request);
            return Ok(res);
        }
    }
}
