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
    public class AccountBusinessUnitController : ControllerBase
    {
        private readonly IS_AccountBusinessUnit _service;
        public AccountBusinessUnitController(IS_AccountBusinessUnit service) => _service = service;

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromQuery] MReq_AccountBusinessUnit request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_AccountBusinessUnit>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _service.Create(request);
            return Ok(res);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateList([FromQuery] MReq_AccountBusinessUnit_List request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<List<MRes_AccountBusinessUnit>>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _service.CreateList(request);
            return Ok(res);
        }

        [HttpPut]
        [Authorize]
        public async Task<IActionResult> Update([FromQuery] MReq_AccountBusinessUnitUpdate request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_AccountBusinessUnit>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _service.Update(request);
            return Ok(res);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetById([FromQuery] int id, [FromQuery] int supplierId)
        {
            var res = await _service.GetById(id, supplierId);
            return Ok(res);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetListByFullParam([FromQuery] MReq_AccountBusinessUnitFullParam request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<List<MRes_AccountBusinessUnit>>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _service.GetListByFullParam(request);
            return Ok(res);
        }
    }
}
