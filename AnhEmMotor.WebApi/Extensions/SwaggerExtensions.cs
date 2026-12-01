using Microsoft.OpenApi;

namespace WebAPI.Extensions;

public static class SwaggerExtensions
{
    public static IServiceCollection AddCustomSwagger(this IServiceCollection services, IWebHostEnvironment environment)
    {
        services.AddSwaggerGen(
            options =>
            {
                options.AddSecurityDefinition(
                    "bearer",
                    new OpenApiSecurityScheme
                        {
                            Description =
                                "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
                            Name = "Authorization",
                            In = ParameterLocation.Header,
                            Type = SecuritySchemeType.Http,
                            Scheme = "bearer",
                            BearerFormat = "JWT",
                        });
                options.AddSecurityRequirement(
                    document => new OpenApiSecurityRequirement
                        {
                            [new OpenApiSecuritySchemeReference("bearer", document)] = []
                        });
                if (environment.IsEnvironment("Test") == false)
                {
                    var xmlFilePath = Path.Combine(AppContext.BaseDirectory, "api.xml");
                    if (File.Exists(xmlFilePath))
                    {
                        options.IncludeXmlComments(xmlFilePath);
                    }
                }
                options.EnableAnnotations();
                options.CustomSchemaIds(type => type.FullName);
            });
        return services;
    }
}
