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
    public class LogExportDataController : ControllerBase
    {
        private readonly IS_LogExportData _s_LogExportData;

        public LogExportDataController(IS_LogExportData LogExportData)
        {
            _s_LogExportData = LogExportData;
        }

        [HttpPost]
        public async Task<IActionResult> Create(MReq_LogExportData request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_LogExportData>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_LogExportData.Create(request);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(long id)
        {
            var res = await _s_LogExportData.Delete(id);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById(long id)
        {
            var res = await _s_LogExportData.GetById(id);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByPaging(MReq_LogExportDataPaging request)
        {
            var res = await _s_LogExportData.GetListByPaging(request);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByTypeCreatedByFDateTDate(int? type, int? createdBy, DateTime? fDate, DateTime? tDate)
        {
            var res = await _s_LogExportData.GetListByTypeCreatedByFDateTDate(type, createdBy, fDate, tDate);
            return Ok(res);
        }
    }
}
