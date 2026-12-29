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
    public class TransportStandardRouteController : ControllerBase
    {
        private readonly IS_TransportStandardRoute _s_TransportStandardRoute;

        public TransportStandardRouteController(IS_TransportStandardRoute service) => _s_TransportStandardRoute = service;

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromQuery] MReq_TransportStandardRoute request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_TransportStandardRoute>(
                    0,
                    400,
                    DataAnnotationExtensionMethod.GetErrorMessage(ModelState)
                ));

            var res = await _s_TransportStandardRoute.Create(request);

            return Ok(res);
        }

        [HttpPut]
        [Authorize]
        public async Task<IActionResult> Update([FromQuery] MReq_TransportStandardRoute request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_TransportStandardRoute>(
                    0,
                    400,
                    DataAnnotationExtensionMethod.GetErrorMessage(ModelState)
                ));

            var res = await _s_TransportStandardRoute.Update(request);

            return Ok(res);
        }

        [HttpPut]
        [Authorize]
        public async Task<IActionResult> UpdateStatus(
            [FromQuery] int id,
            [FromQuery] short status,
            [FromQuery] int supplierId)
        {
            var res = await _s_TransportStandardRoute.UpdateStatus(id, status, supplierId);

            return Ok(res);
        }

        [HttpDelete]
        [Authorize]
        public async Task<IActionResult> Delete([FromQuery] int id, [FromQuery] int supplierId)
        {
            var res = await _s_TransportStandardRoute.UpdateStatus(id, -1, supplierId);

            return Ok(res);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetById([FromQuery] int id, [FromQuery] int supplierId)
        {
            var res = await _s_TransportStandardRoute.GetById(id, supplierId);

            return Ok(res);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetListByFullParam([FromQuery] MReq_TransportStandardRoute_FullParam request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<List<MRes_TransportStandardRoute>>(
                    0,
                    400,
                    DataAnnotationExtensionMethod.GetErrorMessage(ModelState)
                ));

            var res = await _s_TransportStandardRoute.GetListByFullParam(request);

            return Ok(res);
        }
    }
}
