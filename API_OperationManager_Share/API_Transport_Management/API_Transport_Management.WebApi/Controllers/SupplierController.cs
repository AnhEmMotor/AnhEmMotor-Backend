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
    public class SupplierController : ControllerBase
    {
        private readonly IS_Supplier _s_Supplier;
        private readonly ICurrentUser _currentUser;

        public SupplierController(
            IS_Supplier service,
            ICurrentUser currentUser
        )
        {
            _s_Supplier = service;
            _currentUser = currentUser;
        }

        [HttpPost]
        public async Task<IActionResult> SwitchSupplier([FromQuery] int supplierId)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<string>(
                    0,
                    400,
                    DataAnnotationExtensionMethod.GetErrorMessage(ModelState)
                ));
            var res = await _s_Supplier.SwitchSupplier(
                supplierId,
                _currentUser.AccountId
            );
            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromQuery] MReq_Supplier request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_Supplier>(
                    0,
                    400,
                    DataAnnotationExtensionMethod.GetErrorMessage(ModelState)
                ));
            var res = await _s_Supplier.Create(
                request,
                _currentUser.AccountId,
                _currentUser.SupplierId,
                _currentUser.AccountType
            );
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromQuery] MReq_Supplier request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_Supplier>(
                    0,
                    400,
                    DataAnnotationExtensionMethod.GetErrorMessage(ModelState)
                ));
            var res = await _s_Supplier.Update(
                request,
                _currentUser.AccountId,
                _currentUser.SupplierId,
                _currentUser.AccountType
            );
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateSyncConfig([FromQuery] MReq_Supplier_SyncConfig request)
        {
            var res = await _s_Supplier.UpdateSyncConfig(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatus([FromQuery] int id, [FromQuery] short status, [FromQuery] int updatedBy)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_Supplier>(
                    0,
                    400,
                    DataAnnotationExtensionMethod.GetErrorMessage(ModelState)
                ));
            var res = await _s_Supplier.UpdateStatus(
                id,
                status,
                updatedBy,
                _currentUser.AccountId,
                _currentUser.SupplierId,
                _currentUser.AccountType
            );
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] int id, [FromQuery] int updatedBy)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_Supplier>(
                    0,
                    400,
                    DataAnnotationExtensionMethod.GetErrorMessage(ModelState)
                ));
            var res = await _s_Supplier.UpdateStatus(
                id,
                -1,
                updatedBy,
                _currentUser.AccountId,
                _currentUser.SupplierId,
                _currentUser.AccountType
            );
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetSyncConfig([FromQuery] int supplierId)
        {
            var res = await _s_Supplier.GetSyncConfig(supplierId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] int id)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_Supplier>(
                    0,
                    400,
                    DataAnnotationExtensionMethod.GetErrorMessage(ModelState)
                ));
            var res = await _s_Supplier.GetById(
                id,
                _currentUser.AccountId,
                _currentUser.SupplierId,
                _currentUser.AccountType
            );
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByPaging([FromQuery] MReq_SupplierPaging request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<List<MRes_Supplier>>(
                    0,
                    400,
                    DataAnnotationExtensionMethod.GetErrorMessage(ModelState)
                ));
            var res = await _s_Supplier.GetListByPaging(
                request,
                _currentUser.AccountId,
                _currentUser.SupplierId,
                _currentUser.AccountType
            );
            return Ok(res);
        }
    }
}
