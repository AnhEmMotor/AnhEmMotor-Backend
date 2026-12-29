using API_Transport_Management.Application.Services;
using API_Transport_Management.Models.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Transport_Management.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [Authorize]
    public class VehicleMaintenanceController : ControllerBase
    {
        private readonly IS_VehicleMaintenance _s_VehicleMaintenance;

        public VehicleMaintenanceController(IS_VehicleMaintenance vehicleMaintenance)
        {
            _s_VehicleMaintenance = vehicleMaintenance;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromQuery] MReq_VehicleMaintenance request)
        {
            var res = await _s_VehicleMaintenance.Create(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromQuery] MReq_VehicleMaintenance request)
        {
            var res = await _s_VehicleMaintenance.Update(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatus([FromQuery] int id, [FromQuery] short status, [FromQuery] int supplierId)
        {
            var res = await _s_VehicleMaintenance.UpdateStatus(id, status, supplierId);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] int id, [FromQuery] int supplierId)
        {
            var res = await _s_VehicleMaintenance.UpdateStatus(id, -1, supplierId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] int id, [FromQuery] int supplierId)
        {
            var res = await _s_VehicleMaintenance.GetById(id, supplierId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByFullParam([FromQuery] MReq_VehicleMaintenance_FullParam request)
        {
            var res = await _s_VehicleMaintenance.GetListByFullParam(request);
            return Ok(res);
        }
    }
}
