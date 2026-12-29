using API_Transport_Management.Application.Services;
using API_Transport_Management.Models.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Transport_Management.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [Authorize]
    public class TransportVehicleTripExpenseController : ControllerBase
    {
        private readonly IS_TransportVehicleTripExpense _s_TransportVehicleTripExpense;

        public TransportVehicleTripExpenseController(IS_TransportVehicleTripExpense transportVehicleTripExpense)
        {
            _s_TransportVehicleTripExpense = transportVehicleTripExpense;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromQuery] MReq_TransportVehicleTripExpense request)
        {
            var res = await _s_TransportVehicleTripExpense.Create(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromQuery] MReq_TransportVehicleTripExpense request)
        {
            var res = await _s_TransportVehicleTripExpense.Update(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatus([FromQuery] int id, [FromQuery] int supplierId, [FromQuery] short status)
        {
            var res = await _s_TransportVehicleTripExpense.UpdateStatus(id, supplierId, status);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] int id, [FromQuery] int supplierId)
        {
            var res = await _s_TransportVehicleTripExpense.GetById(id, supplierId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByFullParam([FromQuery] MReq_TransportVehicleTripExpense_FullParam request)
        {
            var res = await _s_TransportVehicleTripExpense.GetListByFullParam(request);
            return Ok(res);
        }
    }
}
