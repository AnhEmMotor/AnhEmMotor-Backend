using API_Transport_Management.Application.Services;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using API_Transport_Management.WebApi.Lib;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Transport_Management.WebApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]/[action]")]
    public class ConnectionController : ControllerBase
    {
        private readonly IS_Connection _s_Connection;

        public ConnectionController(IS_Connection Connection)
        {
            _s_Connection = Connection;
        }

        [HttpPost]
        public async Task<IActionResult> Create(MReq_Connection request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_Connection>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_Connection.Create(request);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(string id)
        {
            var res = await _s_Connection.Delete(id);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteAll()
        {
            var res = await _s_Connection.DeleteAll();
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteByAccountId(int accountId)
        {
            var res = await _s_Connection.DeleteByAccountId(accountId);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteByExceptAccountId(int accountId)
        {
            var res = await _s_Connection.DeleteByExceptAccountId(accountId);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteBySequenceAccountId(string sequenceAccountId)
        {
            var res = await _s_Connection.DeleteBySequenceAccountId(sequenceAccountId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById(string id)
        {
            var res = await _s_Connection.GetById(id);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByPaging(MReq_ConnectionPaging request)
        {
            var res = await _s_Connection.GetListByPaging(request);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByAccountId(int? accountId)
        {
            var res = await _s_Connection.GetListByAccountId(accountId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListBySequenceAccountId(string sequenceAccountId)
        {
            var res = await _s_Connection.GetListBySequenceAccountId(sequenceAccountId);
            return Ok(res);
        }
    }
}
