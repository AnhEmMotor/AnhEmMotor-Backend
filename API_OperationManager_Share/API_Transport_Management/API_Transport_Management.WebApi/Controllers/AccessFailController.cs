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
    public class AccessFailController : ControllerBase
    {
        private readonly IS_AccessFail _s_AccessFail;

        public AccessFailController(IS_AccessFail AccessFail)
        {
            _s_AccessFail = AccessFail;
        }

        [HttpPost]
        public async Task<IActionResult> Create(MReq_AccessFail request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_AccessFail>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_AccessFail.Create(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Update(MReq_AccessFail request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_AccessFail>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_AccessFail.Update(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> ResetTimeFail(int id)
        {
            var res = await _s_AccessFail.ResetTimeFail(id);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteHard(int id)
        {
            var res = await _s_AccessFail.Delete(id);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> ClearAllAndReseed()
        {
            var res = await _s_AccessFail.ClearAllAndReseed();
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> ClearByAccount(string userName)
        {
            var res = await _s_AccessFail.ClearByAccount(userName);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var res = await _s_AccessFail.GetById(id);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByPaging(MReq_AccessFailPaging request)
        {
            var res = await _s_AccessFail.GetListByPaging(request);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByFullParam(string userName, DateTime? byDate, DateTime? fDate, DateTime? tDate)
        {
            var res = await _s_AccessFail.GetListByFullParam(userName, byDate, fDate, tDate);
            return Ok(res);
        }

    }
}
