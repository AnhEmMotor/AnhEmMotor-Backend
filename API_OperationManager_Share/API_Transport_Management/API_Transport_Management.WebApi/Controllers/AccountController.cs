using API_Transport_Management.Application.Services;
using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Application.ExtensionMethods;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Enums;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using API_Transport_Management.WebApi.Lib;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Transport_Management.WebApi.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class AccountController : ControllerBase
{
    private readonly IS_Account _s_Account;
    private readonly ICurrentUser _currentUser;

    public AccountController(IS_Account account, ICurrentUser currentUser)
    {
        _s_Account = account;
        _currentUser = currentUser;
    }

    [HttpPost]
    public async Task<IActionResult> LoginOps([FromQuery] MReq_AccountLogin request)
    {
        if (!ModelState.IsValid)
            return Ok(new ResponseData<MRes_AccountWithPermission>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
        var res = await _s_Account.LoginOps(request);
        return Ok(res);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromQuery] MReq_Account request)
    {
        if (!ModelState.IsValid)
            return Ok(new ResponseData<MRes_Account>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
        var res = await _s_Account.Create(request);
        return Ok(res);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> RegistAccountPermit([FromQuery] MReq_AccountCreate request, [FromQuery] EN_TypeSend typeSend, [FromQuery] string jsonlstActionId, [FromQuery] string linkLogin = "")
    {
        if (!ModelState.IsValid)
            return Ok(new ResponseData<MRes_Account>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
        var res = await _s_Account.RegistAccountPermit(request, typeSend, jsonlstActionId, linkLogin);
        return Ok(res);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> RegistAccountListWithPermit([FromQuery] int supplierId, [FromQuery] string accountType, [FromQuery] string jsonlstActionId, [FromQuery] string jsonAccountList, [FromQuery] int createdBy)
    {
        var res = await _s_Account.RegistAccountListWithPermit(supplierId, accountType, jsonlstActionId, jsonAccountList, createdBy);
        return Ok(res);
    }

    [HttpPost]
    public async Task<IActionResult> Register([FromQuery] MReq_AccountCreate request, [FromQuery] EN_TypeSend typeSend)
    {
        if (!ModelState.IsValid)
            return Ok(new ResponseData<MRes_Account>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
        var res = await _s_Account.Register(request, typeSend);
        return Ok(res);
    }

    [HttpPost]
    public async Task<IActionResult> CheckAccount([FromQuery] string accessToken, [FromQuery] string password)
    {
        var res = await _s_Account.CheckAccount(accessToken, password);
        return Ok(res);
    }

    [HttpPost]
    public async Task<IActionResult> FortgotPass([FromQuery] string userName, [FromQuery] EN_TypeSend typeSend)
    {
        var res = await _s_Account.FortgotPass(userName, typeSend);
        return Ok(res);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateListGroupPermit([FromQuery] int groupPermitId, [FromQuery] string jsonAccountId, [FromQuery] int createdBy = 0)
    {
        var res = await _s_Account.CreateListGroupPermit(groupPermitId, jsonAccountId, createdBy);
        return Ok(res);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> GetAccountWithPermissionByFunctionKeySessionId([FromQuery] int supplierId, [FromQuery] string functionKey, [FromQuery] int? sessionId)
    {
        var res = await _s_Account.GetAccountWithPermissionByFunctionKeySessionId(this.GetAccessTokenByHeaderAuthorization(), supplierId, functionKey, sessionId);
        return Ok(res);
    }

    [HttpPut]
    [Authorize]
    public async Task<IActionResult> Update([FromQuery] MReq_AccountUpdate request, [FromQuery] int updatedBy)
    {
        if (!ModelState.IsValid)
            return Ok(new ResponseData<int>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
        var res = await _s_Account.Update(request, updatedBy);
        return Ok(res);
    }

    [HttpPut]
    [Authorize]
    public async Task<IActionResult> UpdateInfo([FromQuery] MReq_AccountUpdate request)
    {
        if (!ModelState.IsValid)
            return Ok(new ResponseData<int>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
        var res = await _s_Account.UpdateInfo(request);
        return Ok(res);
    }

    [HttpPut]
    [Authorize]
    public async Task<IActionResult> AssignBusinessUnits([FromQuery] MReq_Account_AssignBusinessUnits request)
    {
        if (!ModelState.IsValid)
            return Ok(new ResponseData<List<int>>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
        var res = await _s_Account.AssignBusinessUnits(request, _currentUser.SupplierId);
        return Ok(res);
    }

    [HttpPut]
    [Authorize]
    public async Task<IActionResult> UpdateStatus([FromQuery] int id, [FromQuery] short status, [FromQuery] int updatedBy)
    {
        var res = await _s_Account.UpdateStatus(id, status, updatedBy);
        return Ok(res);
    }

    [HttpPut]
    [Authorize]
    public async Task<IActionResult> UpdateStatusList([FromQuery] string sequenceIds, [FromQuery] short status, [FromQuery] int updatedBy)
    {
        var res = await _s_Account.UpdateStatusList(sequenceIds, status, updatedBy);
        return Ok(res);
    }

    [HttpPut]
    [Authorize]
    public async Task<IActionResult> UpdatePasswordList([FromQuery] string sequencePhone, [FromQuery] string password)
    {
        var res = await _s_Account.ChangePasswordBySequencePhone(sequencePhone, password);
        return Ok(res);
    }

    [HttpPut]
    [Authorize]
    public async Task<IActionResult> ChangePassComparePass([FromQuery] string accessToken, [FromQuery] string oldPass, [FromQuery] string newPass)
    {
        var res = await _s_Account.ChangePassComparePass(accessToken, oldPass, newPass);
        return Ok(res);
    }

    [HttpPut]
    public async Task<IActionResult> ResetPass([FromQuery] int id, [FromQuery] string phone, [FromQuery] string newPass, [FromQuery] EN_TypeSend typeSend, [FromQuery] int updatedBy)
    {
        var res = await _s_Account.ResetPass(id, phone, newPass, typeSend, updatedBy);
        return Ok(res);
    }

    [HttpPut]
    public async Task<IActionResult> ActiveAndResetPass([FromQuery] int id, [FromQuery] string newPass, [FromQuery] EN_TypeSend typeSend, [FromQuery] int updatedBy)
    {
        var res = await _s_Account.ActiveAndResetPass(id, newPass, typeSend, updatedBy);
        return Ok(res);
    }

    [HttpPut]
    public async Task<IActionResult> VertifyForgotPass([FromQuery] int vertifyId, [FromQuery] string code, [FromQuery] string password)
    {
        var res = await _s_Account.VertifyForgotPass(vertifyId, code, password);
        return Ok(res);
    }

    [HttpPut]
    public async Task<IActionResult> VertifyRegister([FromQuery] int vertifyId, [FromQuery] string code)
    {
        var res = await _s_Account.VertifyRegister(vertifyId, code);
        return Ok(res);
    }

    [HttpDelete]
    [Authorize]
    public async Task<IActionResult> Delete([FromQuery] int id, [FromQuery] int updatedBy)
    {
        var res = await _s_Account.UpdateStatus(id, -1, updatedBy);
        return Ok(res);
    }

    [HttpDelete]
    [Authorize]
    public async Task<IActionResult> DeleteHard([FromQuery] int id)
    {
        var res = await _s_Account.Delete(id);
        return Ok(res);
    }

    [HttpDelete]
    [Authorize]
    public async Task<IActionResult> DeleteListGroupPermit([FromQuery] int groupPermitId, [FromQuery] string jsonAccountId, [FromQuery] int deletedBy = 0)
    {
        var res = await _s_Account.DeleteListGroupPermit(groupPermitId, jsonAccountId, deletedBy);
        return Ok(res);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetById([FromQuery] int id)
    {
        var res = await _s_Account.GetById(id);
        return Ok(res);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetListByStatus([FromQuery] short status)
    {
        var res = await _s_Account.GetListByStatus(status);
        return Ok(res);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetListByPaging([FromQuery] MReq_AccountPaging request)
    {
        var res = await _s_Account.GetListByPaging(request);
        return Ok(res);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetListByFullParam([FromQuery] MReq_Account_FullParam request)
    {
        var res = await _s_Account.GetListByFullParam(request);
        return Ok(res);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetListBySpFullParam([FromQuery] MReq_Account_FullParam request)
    {
        var res = await _s_Account.GetListBySpFullParam(request);
        return Ok(res);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetListFullParamAndResponse([FromQuery] MReq_Account_FullParamAndResponse request)
    {
        var res = await _s_Account.GetListFullParamAndResponse(request);
        return Ok(res);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetListBySequenceStatusAccountTypeSupplierId([FromQuery] string accessToken, [FromQuery] string sequenceStatus, [FromQuery] string accountType, [FromQuery] int supplierId, [FromQuery] int? groupPermitId)
    {
        var res = await _s_Account.GetListBySequenceStatusAccountTypeSupplierId(accessToken, sequenceStatus, accountType, supplierId, groupPermitId);
        return Ok(res);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetListByGroupPermitCode([FromQuery] string sequenceStatus, [FromQuery] string groupPermitCode)
    {
        var res = await _s_Account.GetListByGroupPermitCode(sequenceStatus, groupPermitCode);
        return Ok(res);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetListByExcludeGroupPermitId([FromQuery] string accessToken, [FromQuery] string sequenceStatus, [FromQuery] string accountType, [FromQuery] int supplierId, [FromQuery] int groupPermitId)
    {
        var res = await _s_Account.GetListByExcludeGroupPermitId(accessToken, sequenceStatus, accountType, supplierId, groupPermitId);
        return Ok(res);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetListBySequenceStatusKeyword([FromQuery] string sequenceStatus, [FromQuery] string keyword)
    {
        var res = await _s_Account.GetListBySequenceStatusKeyword(sequenceStatus, keyword);
        return Ok(res);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetListBySequenceStatusKeywordAccountType([FromQuery] string sequenceStatus, [FromQuery] string keyword, [FromQuery] string accountType)
    {
        var res = await _s_Account.GetListBySequenceStatusKeywordAccountType(sequenceStatus, keyword, accountType);
        return Ok(res);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetListBySequenceStatusKeywordSequenceAccountType([FromQuery] string sequenceStatus, [FromQuery] string keyword, [FromQuery] string sequenceAccountType)
    {
        var res = await _s_Account.GetListBySequenceStatusKeywordSequenceAccountType(sequenceStatus, keyword, sequenceAccountType);
        return Ok(res);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetListBySequenceStatusKeywordSequenceAccountTypeCheckManagerAccountId([FromQuery] string sequenceStatus, [FromQuery] string keyword, [FromQuery] string sequenceAccountType, [FromQuery] int managerAccountId)
    {
        var res = await _s_Account.GetListBySequenceStatusKeywordSequenceAccountTypeCheckManagerAccountId(sequenceStatus, keyword, sequenceAccountType, managerAccountId);
        return Ok(res);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetListBySequenceStatusKeywordCheckManagerAccountId([FromQuery] string sequenceStatus, [FromQuery] string keyword, [FromQuery] int managerAccountId)
    {
        var res = await _s_Account.GetListBySequenceStatusKeywordCheckManagerAccountId(sequenceStatus, keyword, managerAccountId);
        return Ok(res);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetListBySequenceStatusSequenceAccountTypeSupplierId([FromQuery] string accessToken, [FromQuery] string sequenceStatus, [FromQuery] string sequenceAccountType, [FromQuery] int supplierId)
    {
        var res = await _s_Account.GetListBySequenceStatusSequenceAccountTypeSupplierId(accessToken, sequenceStatus, sequenceAccountType, supplierId);
        return Ok(res);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetListByGroupPermitId([FromQuery] string sequenceGroupPermit)
    {
        var res = await _s_Account.GetListByGroupPermitId(sequenceGroupPermit);
        return Ok(res);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetListByOnlineConnection()
    {
        var res = await _s_Account.GetListByOnlineConnection();
        return Ok(res);
    }

    [HttpGet]
    public async Task<IActionResult> GetAccountWithPermission([FromQuery] string accessToken, [FromQuery] int supplierId)
    {
        var res = await _s_Account.GetAccountWithPermission(accessToken, supplierId);
        return Ok(res);
    }

    [HttpGet]
    public async Task<IActionResult> GetAccountWithPermissionOnlyFunctionKey([FromQuery] string accessToken, [FromQuery] int supplierId)
    {
        var res = await _s_Account.GetAccountWithPermissionOnlyFunctionKey(accessToken, supplierId);
        return Ok(res);
    }

    [HttpGet]
    public async Task<IActionResult> GetAccountWithPermissionByFunctionKey([FromQuery] string accessToken, [FromQuery] int supplierId, [FromQuery] string functionKey)
    {
        var res = await _s_Account.GetAccountWithPermissionByFunctionKey(accessToken, supplierId, functionKey);
        return Ok(res);
    }
}
