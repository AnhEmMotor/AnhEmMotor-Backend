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
    public class AccessLogController : ControllerBase
    {
        private readonly IS_AccessLog _s_AccessLog;

        public AccessLogController(IS_AccessLog AccessLog)
        {
            _s_AccessLog = AccessLog;
        }

        [HttpPost]
        public async Task<IActionResult> Create(MReq_AccessLog request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_AccessLog>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_AccessLog.Create(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Update(MReq_AccessLog request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_AccessLog>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_AccessLog.Update(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatus(int id, short status, int updatedBy)
        {
            var res = await _s_AccessLog.UpdateStatus(id, status, updatedBy);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id, int updatedBy)
        {
            var res = await _s_AccessLog.UpdateStatus(id, -1, updatedBy);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteHard(int id)
        {
            var res = await _s_AccessLog.Delete(id);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> ClearAllAndReseed()
        {
            var res = await _s_AccessLog.ClearAllAndReseed();
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> ClearByAccountId(int accountId)
        {
            var res = await _s_AccessLog.ClearByAccountId(accountId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var res = await _s_AccessLog.GetById(id);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByStatus(short status)
        {
            var res = await _s_AccessLog.GetListByStatus(status);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByPaging(MReq_AccessLogPaging request)
        {
            var res = await _s_AccessLog.GetListByPaging(request);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByFullParam(string sequenceStatus, int accountId, DateTime? byDate, DateTime? fDate, DateTime? tDate)
        {
            var res = await _s_AccessLog.GetListByFullParam(sequenceStatus, accountId, byDate, fDate, tDate);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> CheckSessionIsAvailable(int id, string accessToken)
        {
            var res = await _s_AccessLog.CheckSessionIsAvailable(id, accessToken);
            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> DisableSessionById(int id, string accessToken)
        {
            var res = await _s_AccessLog.DisableSessionById(id, accessToken);
            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> DisableSessionAllExceptId(int id, string accessToken)
        {
            var res = await _s_AccessLog.DisableSessionAllExceptId(id, accessToken);
            return Ok(res);
        }

    }
}
