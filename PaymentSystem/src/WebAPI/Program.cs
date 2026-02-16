using Application.Common.Interfaces;
using Application.PaymentService.Services;
using Application.TransPostService.Interfaces;
using Application.TransPostService.Mapping;
using Application.TransPostService.Services;
using Domain.PaymentService.Repositories;
using Domain.TransPostService.Repositories;
using Infrastructure.Persistence;
using Infrastructure.Repositories.PaymentService;
using Infrastructure.Repositories.TransPostService;
using Infrastructure.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Add DbContext
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlServerOptions => sqlServerOptions.EnableRetryOnFailure(
                maxRetryCount: 5,                     // Number of retries
                maxRetryDelay: TimeSpan.FromSeconds(30), // Maximum delay between retries
                errorNumbersToAdd: null)               // Additional SQL error numbers to treat as transient
        )
        .LogTo(Console.WriteLine, LogLevel.Information) // Optional: Log SQL commands
        .EnableSensitiveDataLogging()                  // Optional: Include parameter values in logs
        );

}
else
{
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection"),
            sqlServerOptions => sqlServerOptions.EnableRetryOnFailure()
        )
    );
}

// Add AutoMapper with explicit profile registration
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<AutoMapperProfile>();
    // Add other profiles here if needed
});

// Register services
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<IAccountService, AccountService>();


// Register repositories
builder.Services.AddScoped<IMediator, Mediator>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

// Register services
builder.Services.AddScoped<IPaymentProcessingService, PaymentProcessingService>();

// Register HTTP clients
builder.Services.AddHttpClient<IAccountServiceClient, AccountServiceClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["AccountService:BaseUrl"]);
});
 
// Register MediatR
builder.Services.AddMediatR(cfg => 
{
    cfg.RegisterServicesFromAssembly(typeof(Application.DependencyInjection).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
// Register Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "TransPostService API",
        Version = "v1",
        Description = "Transaction Post Service API"
    });
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "TransPostService API v1");
    });
}

// Add this before app.UseRouting()
//app.UseMiddleware<IdempotencyMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
