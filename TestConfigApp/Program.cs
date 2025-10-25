using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerUI;
using TestConfig.Application.Hubs;
using TestConfig.Application.HubServices;
using TestConfig.Application.Interfaces;
using TestConfig.Application.Services;
using TestConfig.Domain.DomainServices;
using TestConfig.Domain.Interfaces;
using TestConfig.Infrastructure;
using TestConfig.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("Database")
                       ?? throw new InvalidOperationException("Connection string Database not foud");

builder.Services.AddDbContext<ConfigDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

builder.Services.AddScoped<IConfigurationRepository, ConfigurationRepository>()
    .AddScoped<IDomainConfigService, DomainConfigService>();

builder.Services.AddScoped<IConfigurationService, ConfigurationService>()
    .AddScoped<INotifyService, NotifyService>();

builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.Converters.Add(new Newtonsoft.Json.Converters.StringEnumConverter());
        options.SerializerSettings.Formatting = Newtonsoft.Json.Formatting.Indented;
        options.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore;
        options.SerializerSettings.ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver();
    });

builder.Services.AddSwaggerGen(opt =>
{
    opt.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v 0.1",
        Title = "Test Configuration Application",
        Description = ""
    });

    var basePath = AppContext.BaseDirectory;
    opt.IncludeXmlComments(Path.Combine(basePath, $"{builder.Environment.ApplicationName}.xml"));
    opt.SupportNonNullableReferenceTypes();
});
builder.Services.AddSwaggerGenNewtonsoftSupport();

builder.Services.AddSignalR();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ConfigDbContext>();
    context.Database.EnsureCreated();
}

app.UseRouting();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseSwagger();
app.UseSwaggerUI(options => { options.DocExpansion(DocExpansion.List); });

app.MapControllers();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapHub<NotificationHub>("/notificationHub");

app.Run();