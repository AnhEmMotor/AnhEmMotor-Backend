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
    public class TransportRequestController : ControllerBase
    {
        private readonly IS_TransportRequest _s_TransportRequest;

        public TransportRequestController(IS_TransportRequest transportRequest)
        {
            _s_TransportRequest = transportRequest;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromQuery] MReq_TransportRequest request)
        {
            if (!ModelState.IsValid)
            {
                return Ok(new ResponseData<MRes_TransportRequest>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            }
            var res = await _s_TransportRequest.Create(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromQuery] MReq_TransportRequest request)
        {
            if (!ModelState.IsValid)
            {
                return Ok(new ResponseData<MRes_TransportRequest>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            }
            var res = await _s_TransportRequest.Update(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Cancel([FromQuery] int id, [FromQuery] int supplierId)
        {
            var res = await _s_TransportRequest.Cancel(id, supplierId);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] int id, [FromQuery] int supplierId)
        {
            var res = await _s_TransportRequest.Delete(id, supplierId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] int id, [FromQuery] int supplierId)
        {
            var res = await _s_TransportRequest.GetById(id, supplierId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByFullParam([FromQuery] MReq_TransportRequest_FullParam request)
        {
            if (!ModelState.IsValid)
            {
                return Ok(new ResponseData<List<MRes_TransportRequest>>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            }
            var res = await _s_TransportRequest.GetListByFullParam(request);
            return Ok(res);
        }
    }
}
