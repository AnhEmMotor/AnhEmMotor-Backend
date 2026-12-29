using API_Transport_Management.Application.Services;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using API_Transport_Management.WebApi.Lib;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace API_Transport_Management.WebApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]/[action]")]
    public class FunctionController : ControllerBase
    {
        private readonly IS_Function _s_Function;

        public FunctionController(IS_Function Function)
        {
            _s_Function = Function;
        }

        [HttpPost]
        public async Task<IActionResult> Create(MReq_Function request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_Function>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_Function.Create(request);
            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSecond(string json)
        {
            var res = await _s_Function.CreateSecond(json);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Update(MReq_Function request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_Function>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_Function.Update(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatus(int id, short status, int updatedBy)
        {
            var res = await _s_Function.UpdateStatus(id, status, updatedBy);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatusList(short status)
        {
            var res = await _s_Function.UpdateStatusList(status);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateSort(string json)
        {
            var res = await _s_Function.UpdateSort(json);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteBy(int id, int deleteBy)
        {
            var res = await _s_Function.UpdateStatus(id, -1, deleteBy);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteHard(int id)
        {
            var res = await _s_Function.Delete(id);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var res = await _s_Function.GetById(id);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByStatus(short status)
        {
            var res = await _s_Function.GetListByStatus(status);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListFunctionSequenceStatus(string sequenceStatus)
        {
            var res = await _s_Function.GetListBySequenceStatus(sequenceStatus);
            return Ok(res);
        }

    }
}
