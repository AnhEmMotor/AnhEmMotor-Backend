using Application.ApiContracts.Supplier.Responses;
using Application.Common.Models;
using Application.Interfaces.Repositories.Supplier;
using Domain.Primitives;
using MediatR;

namespace Application.Features.Suppliers.Queries.GetSuppliersList;

public class GetSuppliersListQueryHandler(ISupplierReadRepository repository) : IRequestHandler<GetSuppliersListQuery, Result<PagedResult<SupplierResponse>>>
{
    public async Task<Result<PagedResult<SupplierResponse>>> Handle(
        GetSuppliersListQuery request,
        CancellationToken cancellationToken)
    {
        var result = await repository.GetPagedWithTotalInventoryReceiptAsync<SupplierResponse>(
            request.SieveModel!,
            cancellationToken: cancellationToken,
            status: request.Status)
            .ConfigureAwait(false);
        return result;
    }
}
