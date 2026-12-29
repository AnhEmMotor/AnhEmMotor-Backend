using Domain.Enums;
using FluentValidation;

namespace Application.Features.Suppliers.Commands.UpdateManySupplierStatus;

public class UpdateManySupplierStatusCommandValidator : AbstractValidator<UpdateManySupplierStatusCommand>
{
    public UpdateManySupplierStatusCommandValidator()
    {
        RuleFor(x => x.Ids)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Bạn chưa truyền danh sách Supplier ID để cập nhật.")
            .Must(ids => ids.Count <= 20)
            .WithMessage("Để đảm bảo an toàn dữ liệu, chỉ được cập nhật tối đa 20 nhà cung cấp một lần.");
        RuleFor(x => x.Status)
            .Must(status => Enum.IsDefined(typeof(EN_Supplier_Status), status))
            .WithMessage((command, status) => $"Trạng thái '{status}' không hợp lệ. Chỉ chấp nhận: -1 (Deleted), 0 (Inactive), 1 (Active).");
        RuleForEach(x => x.Ids).NotEmpty();
    }
}
