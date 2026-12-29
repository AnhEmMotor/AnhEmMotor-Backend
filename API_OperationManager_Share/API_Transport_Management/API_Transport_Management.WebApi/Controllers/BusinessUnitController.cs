using API_Transport_Management.Application.Services;
using API_Transport_Management.Application.Ultilities;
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
    public class BusinessUnitController : ControllerBase
    {
        private readonly IS_BusinessUnit _s_BusinessUnit;
        private readonly ICurrentUser _currentUser;

        public BusinessUnitController(
            IS_BusinessUnit service,
            ICurrentUser currentUser
        )
        {
            _s_BusinessUnit = service;
            _currentUser = currentUser;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromQuery] MReq_BusinessUnit request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_BusinessUnit>(
                    0,
                    400,
                    DataAnnotationExtensionMethod.GetErrorMessage(ModelState)
                ));
            var res = await _s_BusinessUnit.Create(
                request,
                _currentUser.AccountId,
                _currentUser.AccountType
            );
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromQuery] MReq_BusinessUnit request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_BusinessUnit>(
                    0,
                    400,
                    DataAnnotationExtensionMethod.GetErrorMessage(ModelState)
                ));
            var res = await _s_BusinessUnit.Update(
                request,
                _currentUser.AccountId,
                _currentUser.AccountType
            );
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatus([FromQuery] int id, [FromQuery] short status, [FromQuery] int updatedBy, [FromQuery] int supplierId)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_BusinessUnit>(
                    0,
                    400,
                    DataAnnotationExtensionMethod.GetErrorMessage(ModelState)
                ));
            var res = await _s_BusinessUnit.UpdateStatus(
                id,
                status,
                updatedBy,
                _currentUser.AccountId,
                supplierId,
                _currentUser.AccountType
            );
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] int id, [FromQuery] int updatedBy, [FromQuery] int supplierId)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_BusinessUnit>(
                    0,
                    400,
                    DataAnnotationExtensionMethod.GetErrorMessage(ModelState)
                ));
            var res = await _s_BusinessUnit.UpdateStatus(
                id,
                -1,
                updatedBy,
                _currentUser.AccountId,
                supplierId,
                _currentUser.AccountType
            );
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] int id, [FromQuery] int supplierId)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_BusinessUnit>(
                    0,
                    400,
                    DataAnnotationExtensionMethod.GetErrorMessage(ModelState)
                ));
            var res = await _s_BusinessUnit.GetById(
                id,
                _currentUser.AccountId,
                supplierId,
                _currentUser.AccountType
            );
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByPaging([FromQuery] MReq_BusinessUnitPaging request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<List<MRes_BusinessUnit>>(
                    0,
                    400,
                    DataAnnotationExtensionMethod.GetErrorMessage(ModelState)
                ));
            var res = await _s_BusinessUnit.GetListByPaging(
                request,
                _currentUser.AccountId,
                _currentUser.AccountType
            );
            return Ok(res);
        }
    }
}
