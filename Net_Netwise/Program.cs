using Net_Netwise.Domain.Interfaces;
using Net_Netwise.Infrastructure.Configuration;
using Net_Netwise.Infrastructure.Queues;
using Net_Netwise.Infrastructure.Repositories;
using Net_Netwise.Infrastructure.Services;
using Net_Netwise.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders(); 
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Information);

// Add services to the container.
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<Program>());
builder.Services.AddScoped<ICatFactRepository, CatFactRepository>();
builder.Services.AddSingleton<IFactQueue, FactQueue>();
builder.Services.AddHostedService<FactWriterBackgroundService>();
builder.Services.Configure<FileStorageSettings>(builder.Configuration.GetSection(FileStorageSettings.SectionName));
builder.Services.AddTransient<IFileStoragePathProvider, FileStoragePathProvider>();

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
