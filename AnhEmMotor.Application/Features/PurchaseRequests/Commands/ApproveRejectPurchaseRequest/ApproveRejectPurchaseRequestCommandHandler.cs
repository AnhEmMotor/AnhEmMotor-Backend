using Application.Common.Models;
using Application.Interfaces.Repositories;
using Application.Interfaces.Repositories.PurchaseRequest;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;
using MediatR;
using System;

namespace Application.Features.PurchaseRequests.Commands.ApproveRejectPurchaseRequest
{
    public class ApproveRejectPurchaseRequestCommandHandler(
        IPurchaseRequestReadRepository readRepository,
        IPurchaseRequestUpdateRepository updateRepository,
        IPurchaseRequestInsertRepository insertRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserContext currentUserContext) : IRequestHandler<ApproveRejectPurchaseRequestCommand, Result>
    {
        public async Task<Result> Handle(
            ApproveRejectPurchaseRequestCommand request,
            CancellationToken cancellationToken)
        {
            var pr = await readRepository.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
            if (pr is null)
            {
                return Result.Failure(Error.NotFound($"Không tìm thấy yêu cầu mua hàng có ID {request.Id}.", "Id"));
            }
            if (request.Status != (short)EN_PurchaseRequest_Status.Approve &&
                request.Status != (short)EN_PurchaseRequest_Status.Reject)
            {
                return Result.Failure(Error.BadRequest("Trạng thái phê duyệt không hợp lệ.", "Status"));
            }
            if (pr.Status != (short)EN_PurchaseRequest_Status.Sent)
            {
                return Result.Failure(
                    Error.BadRequest(
                        "Chỉ có thể phê duyệt hoặc từ chối yêu cầu mua hàng đang ở trạng thái Sent.",
                        "Status"));
            }
            var currentUserId = currentUserContext.GetUserId();
            var oldStatus = pr.Status;
            pr.Status = request.Status;
            if (request.Status == (short)EN_PurchaseRequest_Status.Approve)
            {
                pr.ApprovedBy = currentUserId;
                pr.RejectedBy = null;
            } else if (request.Status == (short)EN_PurchaseRequest_Status.Reject)
            {
                pr.RejectedBy = currentUserId;
                pr.ApprovedBy = null;
            }
            updateRepository.Update(pr);
            var auditLog = new PurchaseRequestAuditLog
            {
                PurchaseRequest = pr,
                Action = "UpdateStatus",
                ChangedById = currentUserId,
                ChangedAt = DateTimeOffset.UtcNow,
                OldStatusId = oldStatus.ToString(),
                NewStatusId = pr.Status.ToString(),
                OldNotes = pr.Note,
                NewNotes = pr.Note
            };
            await insertRepository.InsertAuditLogsAsync([auditLog], cancellationToken).ConfigureAwait(false);
            await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return Result.Success();
        }
    }
}
