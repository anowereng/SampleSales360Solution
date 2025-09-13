using Microsoft.EntityFrameworkCore;
using Serilog;
using SampleSales360Solution.Data;
using SampleSales360Solution.Extensions;
using SampleSales360Solution.Mappings;
using SampleSales360Solution.Middleware;
using SampleSales360Solution.Database.Services;
using Microsoft.OpenApi.Models;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog to write to a text file in common drive
Log.Logger = new LoggerConfiguration()
    .WriteTo.File("C:/Logs/SampleSales360Solution/app-.txt", 
        rollingInterval: RollingInterval.Day,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers();

// Configure Entity Framework
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Database Services
builder.Services.AddScoped<IStoredProcedureManager, StoredProcedureManager>();

// Auto-register all application services (repositories and business services)
// Choose one of the following approaches:

// Option 1: Automatic service discovery (recommended for large applications)
builder.Services.AddAllApplicationServices();

// Option 2: Explicit service registration (better for IntelliSense and compile-time checking)
// builder.Services.AddBusinessServices();

// Configure AutoMapper
builder.Services.AddAutoMapper(typeof(ProductMappingProfile));

// Add API Explorer and Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SampleSales360Solution API",
        Version = "v1",
        Description = "A comprehensive sales management API with reorganized controllers for better maintainability",
        Contact = new OpenApiContact
        {
            Name = "Development Team",
            Email = "dev@samplesales360.com"
        }
    });

    // Add XML comments for better documentation
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }

    // Tag controllers for better organization in Swagger UI
    c.TagActionsBy(api =>
    {
        if (api.ActionDescriptor is Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor controllerAction)
        {
            var controllerName = controllerAction.ControllerName;
            var namespaceName = controllerAction.ControllerTypeInfo.Namespace;

            // Organize by namespace for better grouping
            if (namespaceName?.Contains("Products") == true)
            {
                return new[] { $"Products - {controllerName}" };
            }
            else if (namespaceName?.Contains("Brands") == true)
            {
                return new[] { $"Brands - {controllerName}" };
            }
            else if (namespaceName?.Contains("SubBrands") == true)
            {
                return new[] { $"SubBrands - {controllerName}" };
            }
            
            return new[] { controllerName };
        }
        return new[] { "Unknown" };
    });

    c.DocInclusionPredicate((name, api) => true);
});

var app = builder.Build();

// Seed sample data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        await context.Database.EnsureCreatedAsync();
        await SampleDataSeeder.SeedDataAsync(context);
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database");
    }
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "SampleSales360Solution API v1");
        c.RoutePrefix = "swagger";
        c.DisplayRequestDuration();
        c.EnableDeepLinking();
        c.EnableFilter();
        c.ShowExtensions();
        c.EnableValidator();
        c.SupportedSubmitMethods();
    });
}

// Use Global Exception Handler
app.UseMiddleware<GlobalExceptionHandler>();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
