using API_Transport_Management.Application.Services;
using API_Transport_Management.Models.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Transport_Management.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [Authorize]
    public class VehicleBorrowingController : ControllerBase
    {
        private readonly IS_VehicleBorrowing _s_VehicleBorrowing;

        public VehicleBorrowingController(IS_VehicleBorrowing vehicleBorrowing)
        {
            _s_VehicleBorrowing = vehicleBorrowing;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromQuery] MReq_VehicleBorrowing request)
        {
            var res = await _s_VehicleBorrowing.Create(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromQuery] MReq_VehicleBorrowing request)
        {
            var res = await _s_VehicleBorrowing.Update(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateExpectedAt([FromQuery] MReq_VehicleBorrowing_ExpectedAt request)
        {
            var res = await _s_VehicleBorrowing.UpdateExpectedAt(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatus([FromQuery] int id, [FromQuery] short status, [FromQuery] int supplierId)
        {
            var res = await _s_VehicleBorrowing.UpdateStatus(id, status, supplierId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] int id, [FromQuery] int supplierId)
        {
            var res = await _s_VehicleBorrowing.GetById(id, supplierId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByFullParam([FromQuery] MReq_VehicleBorrowing_FullParam request)
        {
            var res = await _s_VehicleBorrowing.GetListByFullParam(request);
            return Ok(res);
        }
    }
}
