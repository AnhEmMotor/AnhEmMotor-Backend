using API_Transport_Management.Application.Services;
using API_Transport_Management.Models.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Transport_Management.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [Authorize]
    public class MaintenanceCategoryController : ControllerBase
    {
        private readonly IS_MaintenanceCategory _s_MaintenanceCategory;

        public MaintenanceCategoryController(IS_MaintenanceCategory maintenanceCategory)
        {
            _s_MaintenanceCategory = maintenanceCategory;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromQuery] MReq_MaintenanceCategory request)
        {
            var res = await _s_MaintenanceCategory.Create(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromQuery] MReq_MaintenanceCategory request)
        {
            var res = await _s_MaintenanceCategory.Update(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatus([FromQuery] int id, [FromQuery] short status, [FromQuery] int supplierId)
        {
            var res = await _s_MaintenanceCategory.UpdateStatus(id, status, supplierId);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] int id, [FromQuery] int supplierId)
        {
            var res = await _s_MaintenanceCategory.UpdateStatus(id, -1, supplierId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] int id, [FromQuery] int supplierId)
        {
            var res = await _s_MaintenanceCategory.GetById(id, supplierId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByFullParam([FromQuery] MReq_MaintenanceCategory_FullParam request)
        {
            var res = await _s_MaintenanceCategory.GetListByFullParam(request);
            return Ok(res);
        }
    }
}
