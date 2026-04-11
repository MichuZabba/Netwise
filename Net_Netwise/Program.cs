using Net_Netwise.Domain.Interfaces;
using Net_Netwise.Infrastructure.Queues;
using Net_Netwise.Infrastructure.Repositories;
using Net_Netwise.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<ICatFactRepository, CatFactRepository>();
builder.Services.AddScoped<ICatFactService, CatFactService>();
builder.Services.AddSingleton<IFactQueue, FactQueue>();
builder.Services.AddHostedService<FactWriterBackgroundService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
