using API_Transport_Management.Application.Mapper;
using API_Transport_Management.Application.Services;
using API_Transport_Management.Application.ServiceExternal;
using Microsoft.AspNetCore.DataProtection;
using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Models.Common;
using API_Transport_Management.WebApi.Lib;
using API_Transport_Management.Utilities.Constants;
using API_Transport_Management.WebApi.Middlewares;
using AspNetCoreRateLimit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Net;
using System.Net.Http.Headers;
using System.Text;

var builder = WebApplication.CreateBuilder(args);


void GetDefaultHttpClient(IServiceProvider serviceProvider, HttpClient httpClient, string hostUri)
{
    if (!string.IsNullOrEmpty(hostUri))
        httpClient.BaseAddress = new Uri(hostUri);
    //client.DefaultRequestHeaders.CacheControl = new CacheControlHeaderValue { NoCache = true };
    httpClient.Timeout = TimeSpan.FromMinutes(2);
    httpClient.DefaultRequestHeaders.Clear();
    httpClient.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml+json");
    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
}


HttpClientHandler GetDefaultHttpClientHandler()
{
    return new HttpClientHandler
    {
        AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
        UseCookies = false,
        AllowAutoRedirect = false,
        UseDefaultCredentials = true,
        ClientCertificateOptions = ClientCertificateOption.Manual,
        //ServerCertificateCustomValidationCallback = (httpRequestMessage, cert, cetChain, policyErrors) => true,
    };
}

static void InitUtilitiesService(IServiceCollection services)
{
    services.AddScoped<ICurrentUser, CurrentUser>();
    services.AddSingleton<IJwtHelper, JwtHelper>();
    services.AddScoped<ISendMailSMTP, SendMailSMTP>();
    services.AddScoped<ISendSmsVnpt, SendSmsVnpt>();
}

static void InitApplicationService(IServiceCollection services)
{
    services.AddScoped<IS_Account, S_Account>();
    services.AddScoped<IS_AccountBusinessUnit, S_AccountBusinessUnit>();
    services.AddScoped<IS_Supplier, S_Supplier>();
    services.AddScoped<IS_BusinessUnit, S_BusinessUnit>();
    services.AddScoped<IS_TransportLocation, S_TransportLocation>();
    services.AddScoped<IS_TransportVehicle, S_TransportVehicle>();
    services.AddScoped<IS_Trip, S_Trip>();
    services.AddScoped<IS_IntegrationOutbox, S_IntegrationOutbox>();
    services.AddScoped<IS_Integration, S_Integration>();
    services.AddSingleton<ISE_Integration, SE_Integration>();
    services.AddScoped<IS_TransportVehicleTrip, S_TransportVehicleTrip>();
    services.AddScoped<IS_TransportVehicleTripLog, S_TransportVehicleTripLog>();
    services.AddScoped<IS_TransportIncidentReport, S_TransportIncidentReport>();
    services.AddScoped<IS_VehicleHandover, S_VehicleHandover>();
    services.AddScoped<IS_VehicleBorrowing, S_VehicleBorrowing>();
    services.AddScoped<IS_TransportVehicleTripExpense, S_TransportVehicleTripExpense>();
    services.AddScoped<IS_Report, S_Report>();
    services.AddScoped<IS_TransportRequest, S_TransportRequest>();
    services.AddScoped<IS_TypeLatex, S_TypeLatex>();
    services.AddScoped<IS_MaintenanceCategory, S_MaintenanceCategory>();
    services.AddScoped<IS_VehicleMaintenance, S_VehicleMaintenance>();
    services.AddScoped<IS_WeightTicket, S_WeightTicket>();
    services.AddScoped<IS_TransportStandardRoute, S_TransportStandardRoute>();
    services.AddScoped<IS_Function, S_Function>();
    services.AddScoped<IS_Controller, S_Controller>();
    services.AddScoped<IS_Action, S_Action>();
    services.AddScoped<IS_AccountAction, S_AccountAction>();
    services.AddScoped<IS_GroupPermit, S_GroupPermit>();
    services.AddScoped<IS_GroupPermitAction, S_GroupPermitAction>();
    services.AddScoped<IS_ManagedAccount, S_ManagedAccount>();
    services.AddScoped<IS_SupplierConfig, S_SupplierConfig>();
    services.AddScoped<IS_AccessFail, S_AccessFail>();
    services.AddScoped<IS_AccessLog, S_AccessLog>();
    services.AddScoped<IS_LogSessionAccount, S_LogSessionAccount>();
    services.AddScoped<IS_VertifyPhone, S_VertifyPhone>();
    services.AddScoped<IS_Address, S_Address>();
    services.AddScoped<IS_Connection, S_Connection>();
    services.AddScoped<IS_Notification, S_Notification>();
    services.AddScoped<IS_LinkedApp, S_LinkedApp>();
    services.AddScoped<IS_LinkedAppConnect, S_LinkedAppConnect>();
    services.AddScoped<IS_LogExportData, S_LogExportData>();
    services.AddScoped<IS_Image, S_Image>();
}

// Add services to the container.

builder.Services.AddDbContext<MainDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("MainConnectString")));

builder.Services.AddAutoMapper(typeof(AutoMapperProfile).Assembly);

InitUtilitiesService(builder.Services);
InitApplicationService(builder.Services);
builder.Services.AddDataProtection().SetApplicationName("API_Transport_Management.Integration");
builder.Services.AddMemoryCache();
// Query chứa thông tin đăng nhập/payload: không log URL của HTTP client tích hợp.
builder.Services.AddHttpClient(nameof(SE_Integration), client => client.Timeout = TimeSpan.FromSeconds(20))
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false })
    .RemoveAllLoggers();
builder.Services.AddHttpClient(nameof(SendSmsVnpt), client => client.Timeout = TimeSpan.FromMinutes(1));
builder.Services.AddHttpClient("LinkedAppWebHook", client => client.Timeout = TimeSpan.FromSeconds(30));
builder.Services.Configure<Config_EsmsConfig>(builder.Configuration.GetSection("EsmsConfig"));

builder.Services.AddControllers(options => options.ModelBinderProviders.Insert(0, new RequestDtoModelBinderProvider()))

    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    })

    .ConfigureApiBehaviorOptions(options =>
{
    options.SuppressInferBindingSourcesForParameters = true; //Disable inference rules

    // Tự động hứng lỗi Validation và trả về Cấu trúc ResponseData chuẩn (Trả HTTP 200 kèm Result 0)
    options.InvalidModelStateResponseFactory = context =>
    {
        // Gộp tất cả các thông báo lỗi hoặc lấy thông báo lỗi đầu tiên
        var errors = context.ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .FirstOrDefault(); // Hoặc string.Join("; ", ...)

        var res = new API_Transport_Management.Models.Common.ResponseData<object>(0, (int)HttpStatusCode.BadRequest, errors ?? MessageErrorConstants.REQUEST_DATA_INVALID);
        return new OkObjectResult(res);
    };
});

//builder.Services.AddHttpClient("image")
//    .ConfigureHttpClient((serviceProvider, httpClient) => GetDefaultHttpClient(serviceProvider, httpClient, builder.Configuration.GetSection("ApiSettings:UrlApiImage").Value))
//    .SetHandlerLifetime(TimeSpan.FromMinutes(5)) //Default is 2 min
//    .ConfigurePrimaryHttpMessageHandler(x => GetDefaultHttpClientHandler());
//builder.Services.AddSingleton<IBase_CallApi, Base_CallApi>();
//builder.Services.AddSingleton<ICallApi, CallApi>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    //c.OperationFilter<API.H2ADBSite.Portal.Variables.AddAuthorizationHeaderOperationHeader>();
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "API_Transport_Management.WebApi", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[]{}
        }
    });
});

builder.Services.AddAuthentication(option =>
{
    option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    //option.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(option =>
{
    option.RequireHttpsMetadata = true;
    option.SaveToken = true;
    option.IncludeErrorDetails = true;
    option.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration.GetValue<string>("Jwt:Issuer"),
        ValidateAudience = true,
        ValidAudience = builder.Configuration.GetValue<string>("Jwt:Audience"),
        ValidateLifetime = true,
        RequireExpirationTime = true, //Expired or not
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration.GetValue<string>("Jwt:Key"))),
        ClockSkew = TimeSpan.Zero, //TimeSpan.Zero // new System.TimeSpan(0,0,30);
    };
    option.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                context.Response.Headers.Add("Token-Expired", "true");
            return Task.CompletedTask;
        }
    };
});

//Config IpRateLimit https://github.com/stefanprodan/AspNetCoreRateLimit/wiki/IpRateLimitMiddleware
builder.Services.AddMemoryCache();
builder.Services.Configure<IpRateLimitOptions>(builder.Configuration.GetSection("IpRateLimiting"));
builder.Services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
builder.Services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();
builder.Services.AddSingleton<IProcessingStrategy, AsyncKeyLockProcessingStrategy>();
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();

var path = Directory.GetCurrentDirectory();
builder.Logging.AddFile($"{path}\\Logs\\Logs.txt");


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    //app.UseSwaggerUI();
    app.UseSwaggerUI(c =>
    {
        c.DefaultModelExpandDepth(2);
        c.DefaultModelRendering(ModelRendering.Model);
        c.DefaultModelsExpandDepth(-1);
        c.DisplayOperationId();
        c.DisplayRequestDuration();
        c.DocExpansion(DocExpansion.None);
        c.EnableDeepLinking();
        c.EnableFilter();
        //c.MaxDisplayedTags(5);
        c.ShowExtensions();
        c.ShowCommonExtensions();
        c.EnableValidator();
        //c.SupportedSubmitMethods(SubmitMethod.Get, SubmitMethod.Head);
        c.UseRequestInterceptor("(request) => { return request; }");
    });
}
else
{
    app.UseDeveloperExceptionPage(); // Thêm dòng này để thấy rõ chi tiết lỗi khi test trên server dev
    app.UseHsts();
    if (builder.Configuration.GetValue<bool>("Swagger:Active"))
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.DefaultModelExpandDepth(2);
            c.DefaultModelRendering(ModelRendering.Model);
            c.DefaultModelsExpandDepth(-1);
            c.DisplayOperationId();
            c.DisplayRequestDuration();
            c.DocExpansion(DocExpansion.None);
            c.EnableDeepLinking();
            c.EnableFilter();
            //c.MaxDisplayedTags(5);
            c.ShowExtensions();
            c.ShowCommonExtensions();
            c.EnableValidator();
            //c.SupportedSubmitMethods(SubmitMethod.Get, SubmitMethod.Head);
            c.UseRequestInterceptor("(request) => { return request; }");
        });
    }
}

app.UseIpRateLimiting(); //Apply IpRateLimit in middleware

app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
