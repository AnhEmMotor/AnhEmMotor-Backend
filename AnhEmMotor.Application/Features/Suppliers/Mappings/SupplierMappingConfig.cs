using Application.ApiContracts.Supplier.Responses;
using Application.Features.Suppliers.Commands.CreateSupplier;
using Application.Features.Suppliers.Commands.UpdateSupplier;
using Application.Features.Suppliers.Commands.UpdateSupplierStatus;
using Domain.Entities;
using Domain.Enums;
using Mapster;

namespace Application.Features.Suppliers.Mappings;

public class SupplierMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CreateSupplierCommand, Supplier>().Map(dest => dest.Status, src => (short)EN_Supplier_Status.Active);
        config.NewConfig<Supplier, SupplierResponse>();
        config.NewConfig<Supplier, SupplierForInventoryReceiptManagerResponse>();
        config.NewConfig<UpdateSupplierCommand, Supplier>().IgnoreNullValues(true);
        config.NewConfig<UpdateSupplierStatusCommand, Supplier>().IgnoreNullValues(true);
    }
}
