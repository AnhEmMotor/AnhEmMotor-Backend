using API_Transport_Management.Application.Services;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using API_Transport_Management.WebApi.Lib;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Transport_Management.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [Authorize]
    public class TransportVehicleController : ControllerBase
    {
        private readonly IS_TransportVehicle _s_TransportVehicle;

        public TransportVehicleController(IS_TransportVehicle transportVehicle)
        {
            _s_TransportVehicle = transportVehicle;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromQuery] MReq_TransportVehicle request)
        {
            if (!ModelState.IsValid)
            {
                return Ok(new ResponseData<MRes_TransportVehicle>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            }

            var res = await _s_TransportVehicle.Create(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromQuery] MReq_TransportVehicle request)
        {
            if (!ModelState.IsValid)
            {
                return Ok(new ResponseData<MRes_TransportVehicle>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            }

            var res = await _s_TransportVehicle.Update(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateInspection([FromQuery] MReq_TransportVehicle_Inspection request)
        {
            var res = await _s_TransportVehicle.UpdateInspection(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatus([FromQuery] int id, [FromQuery] short status, [FromQuery] int supplierId)
        {
            var res = await _s_TransportVehicle.UpdateStatus(id, status, supplierId);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] int id, [FromQuery] int supplierId)
        {
            var res = await _s_TransportVehicle.UpdateStatus(id, -1, supplierId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] int id, [FromQuery] int supplierId)
        {
            var res = await _s_TransportVehicle.GetById(id, supplierId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByFullParam([FromQuery] MReq_TransportVehicle_FullParam request)
        {
            if (!ModelState.IsValid)
            {
                return Ok(new ResponseData<List<MRes_TransportVehicle>>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            }

            var res = await _s_TransportVehicle.GetListByFullParam(request);
            return Ok(res);
        }
    }
}
