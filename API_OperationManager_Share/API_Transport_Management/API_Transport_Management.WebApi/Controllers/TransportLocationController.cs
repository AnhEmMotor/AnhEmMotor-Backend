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
    public class TransportLocationController : ControllerBase
    {
        private readonly IS_TransportLocation _s_TransportLocation;

        public TransportLocationController(IS_TransportLocation transportLocation)
        {
            _s_TransportLocation = transportLocation;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromQuery] MReq_TransportLocation request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_TransportLocation>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_TransportLocation.Create(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromQuery] MReq_TransportLocation request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_TransportLocation>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_TransportLocation.Update(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatus([FromQuery] int id, [FromQuery] short status, [FromQuery] int supplierId)
        {
            var res = await _s_TransportLocation.UpdateStatus(id, status, supplierId);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] int id, [FromQuery] int supplierId)
        {
            var res = await _s_TransportLocation.UpdateStatus(id, -1, supplierId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] int id, [FromQuery] int supplierId)
        {
            var res = await _s_TransportLocation.GetById(id, supplierId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByFullParam([FromQuery] MReq_TransportLocation_FullParam request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<List<MRes_TransportLocation>>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_TransportLocation.GetListByFullParam(request);
            return Ok(res);
        }
    }
}
