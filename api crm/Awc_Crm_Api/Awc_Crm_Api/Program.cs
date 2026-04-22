using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Awc_Crm_Api.Data;
using Awc_Crm_Api.Mapping;
using Awc_Crm_Api.Repositories;
using Awc_Crm_Api.Services;
using Awc_Crm_Api.Configuration;  // Add this for ApiSettings

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Configure Database Context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Repositories
builder.Services.AddScoped<ILeadRepository, LeadRepository>();
builder.Services.AddScoped<IProductMasterRepository, ProductMasterRepository>();
builder.Services.AddScoped<ISubProductRepository, SubProductRepository>();
builder.Services.AddScoped<IIndustryRepository, IndustryRepository>();
builder.Services.AddScoped<IServiceTypeRepository, ServiceTypeRepository>();
builder.Services.AddScoped<IServiceCategoryRepository, ServiceCategoryRepository>();
builder.Services.AddScoped<IOpportunityStatusRepository, OpportunityStatusRepository>();
builder.Services.AddScoped<IBantAnalysis, BantAnalysis>();
// Register Services
builder.Services.AddScoped<ILeadOpportunityService, LeadOpportunityService>();
builder.Services.AddScoped<ILeadStageHelper, LeadStageHelper>();

// Register AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Register HttpClient and ApiService
builder.Services.AddHttpClient<IApiService, ApiService>();

// Add API Settings - FIXED: Now using the correct class
builder.Services.Configure<ApiSettings>(builder.Configuration.GetSection("ApiSettings"));

// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "AWC CRM API",
        Version = "v1",
        Description = "API for managing leads in AWC CRM system"
    });
});

// Configure CORS (if needed for frontend)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Use CORS (if enabled)
app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

// Test database connection on startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    try
    {
        if (dbContext.Database.CanConnect())
        {
            Console.WriteLine("✅ Database connection successful!");
        }
        else
        {
            Console.WriteLine("❌ Cannot connect to database");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Database connection error: {ex.Message}");
    }
}

app.Run();