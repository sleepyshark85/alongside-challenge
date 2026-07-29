using AlongSide.VehiclePositionTrackingApi;
using AlongSide.VehiclePositionTrackingApi.Business;
using AlongSide.VehiclePositionTrackingApi.Implementations;
using AlongSide.VehiclePositionTrackingApi.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//Register services
builder.Services.AddScoped<RetrievePositionQuery>();
builder.Services.AddScoped<UpdatePositionCommand>();
builder.Services.AddSingleton<ILatestPositionStore, LatestPositionStore>();
builder.Services.AddScoped<IEventPublisher, EventPublisher>();
builder.Services.AddScoped<IEventHandler<PositionUpdatedEvent>, UpdateLatestPositionEventHandler>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
