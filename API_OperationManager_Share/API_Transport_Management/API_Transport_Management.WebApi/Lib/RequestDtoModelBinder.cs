using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace API_Transport_Management.WebApi.Lib;

/// <summary>Nhận DTO từ JSON hoặc form/query mà không gắn binding attribute vào action.</summary>
public sealed class RequestDtoModelBinderProvider : IModelBinderProvider
{
    public IModelBinder GetBinder(ModelBinderProviderContext context)
    {
        if (!context.Metadata.IsComplexType || context.Metadata.ModelType.Namespace != "API_Transport_Management.Models.Request")
            return null;
        var fallback = new ComplexObjectModelBinderProvider().GetBinder(context);
        var options = context.Services.GetRequiredService<IOptions<JsonOptions>>().Value.JsonSerializerOptions;
        return new RequestDtoModelBinder(fallback, options);
    }
}

internal sealed class RequestDtoModelBinder(IModelBinder fallback, JsonSerializerOptions options) : IModelBinder
{
    public async Task BindModelAsync(ModelBindingContext context)
    {
        var request = context.HttpContext.Request;
        if (!request.HasJsonContentType() || HttpMethods.IsGet(request.Method))
        {
            await fallback.BindModelAsync(context);
            return;
        }
        try
        {
            var model = await JsonSerializer.DeserializeAsync(request.Body, context.ModelType, options, context.HttpContext.RequestAborted);
            if (model == null)
                context.ModelState.TryAddModelError(context.ModelName, "Dữ liệu đầu vào không hợp lệ");
            else
                context.Result = ModelBindingResult.Success(model);
        }
        catch (JsonException)
        {
            context.ModelState.TryAddModelError(context.ModelName, "Dữ liệu JSON không đúng định dạng");
        }
    }
}
