using Domain.Enums;
using FluentValidation;

namespace Application.Features.Suppliers.Commands.UpdateSupplierStatus;

public class UpdateSupplierStatusCommandValidator : AbstractValidator<UpdateSupplierStatusCommand>
{
    public UpdateSupplierStatusCommandValidator()
    {
        RuleFor(x => x.Status)
            .Must(status => Enum.IsDefined(typeof(EN_Supplier_Status), status))
            .WithMessage("Status must be one of: -1 (Deleted), 0 (Inactive), 1 (Active).");
    }
}
