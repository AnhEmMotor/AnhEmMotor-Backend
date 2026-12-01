using Application.Common.Converters;
using Application.Common.Models;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.Json.Serialization;
using WebAPI.Converters;
using WebAPI.Middleware;

namespace WebAPI.Extensions;

public static class MvcExtensions
{
    public static IServiceCollection AddCustomMvc(this IServiceCollection services)
    {
        services.Configure<RouteOptions>(
            options =>
            {
            });
        services.AddApiVersioning(
            config =>
            {
                config.DefaultApiVersion = new ApiVersion(1, 0);
                config.AssumeDefaultVersionWhenUnspecified = true;
                config.ReportApiVersions = true;
                config.ApiVersionReader = new UrlSegmentApiVersionReader();
            })
            .AddMvc()
            .AddApiExplorer(
                options =>
                {
                    options.GroupNameFormat = "'v'VVV";
                    options.SubstituteApiVersionInUrl = true;
                });
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();
        services.AddControllers()
            .ConfigureApiBehaviorOptions(
                options =>
                {
                    options.InvalidModelStateResponseFactory = context =>
                    {
                        var details = context.ModelState
                            .Where(kv => kv.Value?.Errors is { Count: > 0 })
                            .SelectMany(
                                kv => kv.Value!.Errors.Select(
                                    err => new ErrorDetail
                                    {
                                        Field = kv.Key,
                                        Message = string.IsNullOrWhiteSpace(err.ErrorMessage)
                                            ? "Invalid value."
                                            : err.ErrorMessage
                                    }))
                            .ToList();

                        var response = new ErrorResponse(
                            details.FirstOrDefault()?.Message ?? "One or more validation errors occurred.")
                        {
                            Type = "Validation",
                            Errors = details
                        };
                        return new BadRequestObjectResult(response);
                    };
                })
            .AddJsonOptions(
                options =>
                {
                    options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
                    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                    options.JsonSerializerOptions.Converters
                        .Add(new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper));
                    options.JsonSerializerOptions.Converters.Add(new EmptyStringConverter());
                    options.JsonSerializerOptions.Converters.Add(new NullableDecimalConverter());
                    options.JsonSerializerOptions.Converters.Add(new NullableDateTimeConverter());
                });
        return services;
    }
}
