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
    public class LinkedAppController : ControllerBase
    {
        private readonly IS_LinkedApp _s_LinkedApp;

        public LinkedAppController(IS_LinkedApp LinkedApp)
        {
            _s_LinkedApp = LinkedApp;
        }

        [HttpPost]
        public async Task<IActionResult> Create(MReq_LinkedApp request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_LinkedApp>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_LinkedApp.Create(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Update(MReq_LinkedApp request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_LinkedApp>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_LinkedApp.Update(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatus(int id, short status, int updatedBy)
        {
            var res = await _s_LinkedApp.UpdateStatus(id, status, updatedBy);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatusList(string sequenceIds, short status, int updatedBy)
        {
            var res = await _s_LinkedApp.UpdateStatusList(sequenceIds, status, updatedBy);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id, int updatedBy)
        {
            var res = await _s_LinkedApp.UpdateStatus(id, -1, updatedBy);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteHard(int id)
        {
            var res = await _s_LinkedApp.Delete(id);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var res = await _s_LinkedApp.GetById(id);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByStatus(short status)
        {
            var res = await _s_LinkedApp.GetListByStatus(status);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListBySequenceStatusSearchTextFdateTdate(string sequenceStatus, string searchText, DateTime? fDate, DateTime? tDate)
        {
            var res = await _s_LinkedApp.GetListBySequenceStatusSearchTextFdateTdate(sequenceStatus, searchText, fDate, tDate);
            return Ok(res);
        }

    }
}
