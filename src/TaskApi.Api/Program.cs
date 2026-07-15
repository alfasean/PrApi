using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using QuestPDF.Infrastructure;
using TaskApi.Api.Common;
using TaskApi.Api.Configurations;
using TaskApi.Api.Endpoints;
using System;

var builder = WebApplication.CreateBuilder(args);

QuestPDF.Settings.License = LicenseType.Community;

builder.AddValidationSetup();
builder.Services.AddAuthSetup(builder.Configuration);
builder.Services.AddSwaggerSetup();
builder.Services.AddPersistenceSetup(builder.Configuration);
builder.Services.AddApplicationSetup();
builder.Services.AddCompressionSetup();
builder.Services.AddHttpContextAccessor();
builder.Services.AddMediatRSetup();
builder.Services.AddExceptionHandler<ExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddOptions<HostOptions>()
    .Configure(options => options.ShutdownTimeout = TimeSpan.FromMinutes(1));

builder.Logging.ClearProviders();

if (builder.Environment.EnvironmentName != "Testing")
{
    builder.Host.UseLoggingSetup(builder.Configuration);
}

var app = builder.Build();

app.UseExceptionHandler();
app.UseResponseCompression();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseCors(x =>
{
    x.AllowAnyOrigin();
    x.AllowAnyMethod();
    x.AllowAnyHeader();
});
app.UseRouting();
app.UseSwaggerSetup();
app.UseAuthentication();
app.UseAuthorization();

var apiGroup = app.MapGroup("api");
app.MapGet("/", () => "I'm alive!");
apiGroup.MapDepartmentEndpoints();
apiGroup.MapProductEndpoints();
apiGroup.MapStockEndpoints();
apiGroup.MapPurchaseRequestEndpoints();

await app.RunAsync();
