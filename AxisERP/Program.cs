using System;
using AxisERP.Data;
using AxisERP.Repositories.AuthRepositories;
using AxisERP.Repositories.CategoryRepositories;
using AxisERP.Repositories.CompanyRepositories;
using AxisERP.Repositories.CustomerRepositories;
using AxisERP.Repositories.InventoryRepositories;
using AxisERP.Repositories.ProductRepositories;
using AxisERP.Repositories.ProductWarehouseRepositories;
using AxisERP.Services.VoucherServices;
using AxisERP.Repositories.VoucherRepositories;
using AxisERP.Repositories.UnitRepositories;
using AxisERP.Repositories.VendorRepositories;
using AxisERP.Repositories.WarehouseRepositories;
using AxisERP.Services.AuthServices;
using AxisERP.Services.CategoryServices;
using AxisERP.Services.CompanyServices;
using AxisERP.Services.CustomerServices;
using AxisERP.Services.EmailServices;
using AxisERP.Services.ImageServices;
using AxisERP.Services.InventoryServices;
using AxisERP.Services.JwtServices;
using AxisERP.Services.OtpServices;
using AxisERP.Services.ProductServices;
using AxisERP.Services.ProductWarehouseServices;
using AxisERP.Services.PurchaseServices;
using AxisERP.Services.SaleServices;
using AxisERP.Services.UnitServices;
using AxisERP.Services.VendorServices;
using AxisERP.Services.WarehouseServices;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions =>
        sqlOptions.EnableRetryOnFailure()));
builder.Services.AddControllers();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAuthRepository,AuthRepository>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();
builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<IImageService, ImageService>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IUnitRepository, UnitRepository>();
builder.Services.AddScoped<IUnitService, UnitService>();
builder.Services.AddScoped<IProductWarehouseRepository, ProductWarehouseRepository>();
builder.Services.AddScoped<IProductWarehouseService, ProductWarehouseService>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

builder.Services.AddScoped<IPurchaseService, PurchaseService>();
builder.Services.AddScoped<IWarehouseRepository, WarehouseRepository>();
builder.Services.AddScoped<IWarehouseService, WarehouseService>();
builder.Services.AddScoped<IVendorRepository, VendorRepository>();
builder.Services.AddScoped<IVendorService, VendorService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IVoucherRepository, VoucherRepository>();
builder.Services.AddScoped<IVoucherService, VoucherService>();
builder.Services.AddScoped<ISaleService, SaleService>();
builder.Services.AddScoped<OtpService>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173") // React dev server
                  .AllowAnyHeader()
                  .AllowAnyMethod();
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

app.UseAuthorization();
app.UseCors("AllowReactApp");

app.MapControllers();

app.Run();
