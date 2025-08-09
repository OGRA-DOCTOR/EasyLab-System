// --- بداية الكود الكامل والمصحح والنهائي ---

using EasyLab.Core.Interfaces;
using EasyLab.Data;
using AutoMapper;
using EasyLab.Server.Api.Mappings; // <-- (مهم جدًا) إضافة using لملف الـ Profile
using EasyLab.Server.Api.Services;
using EasyLab.Server.Api.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// --- بدء منطقة تسجيل الخدمات ---

// 1. تسجيل خدمة قاعدة البيانات (DbContext)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. تسجيل خدمة AutoMapper بالطريقة الصحيحة والنهائية
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<MappingProfile>();
});

// 3. تسجيل خدمة المرضى (Service)
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<ITestService, TestService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IOrderLineService, OrderLineService>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();
builder.Services.AddScoped<IReferenceRangeService, ReferenceRangeService>();
builder.Services.AddScoped<IInventoryItemService, InventoryItemService>();
builder.Services.AddScoped<IUserService, UserService>();

// 4. تسجيل قواعد التحقق (Validators) الخاصة بـ FluentValidation
builder.Services.AddScoped<IValidator<EasyLab.Core.DTOs.PatientDto>, PatientDtoValidator>();
builder.Services.AddScoped<IValidator<EasyLab.Core.DTOs.TestDto>, TestDtoValidator>();
builder.Services.AddScoped<IValidator<EasyLab.Core.DTOs.OrderDto>, OrderDtoValidator>();
builder.Services.AddScoped<IValidator<EasyLab.Core.DTOs.OrderLineDto>, OrderLineDtoValidator>();
builder.Services.AddScoped<IValidator<EasyLab.Core.DTOs.InvoiceDto>, InvoiceDtoValidator>();
builder.Services.AddScoped<IValidator<EasyLab.Core.DTOs.ReferenceRangeDto>, ReferenceRangeDtoValidator>();
builder.Services.AddScoped<IValidator<EasyLab.Core.DTOs.InventoryItemDto>, InventoryItemDtoValidator>();

// 5. تسجيل وحدات التحكم (Controllers)
builder.Services.AddControllers();

// 6. تسجيل خدمات Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --- نهاية منطقة تسجيل الخدمات ---


// AuthN: JWT Bearer
var jwtKey = builder.Configuration["Jwt:Key"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "easylab";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "easylab.clients";

if (!string.IsNullOrWhiteSpace(jwtKey))
{
    var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = signingKey
        };
    });
}

// AuthZ: سياسات الصلاحيات الديناميكية عبر claim "permission"
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Patients.Read", p => p.RequireClaim("permission", "Patients.Read"));
    options.AddPolicy("Patients.Create", p => p.RequireClaim("permission", "Patients.Create"));
    options.AddPolicy("Patients.Update", p => p.RequireClaim("permission", "Patients.Update"));
    options.AddPolicy("Patients.Delete", p => p.RequireClaim("permission", "Patients.Delete"));

    options.AddPolicy("Tests.Read", p => p.RequireClaim("permission", "Tests.Read"));
    options.AddPolicy("Tests.Create", p => p.RequireClaim("permission", "Tests.Create"));
    options.AddPolicy("Tests.Update", p => p.RequireClaim("permission", "Tests.Update"));
    options.AddPolicy("Tests.Delete", p => p.RequireClaim("permission", "Tests.Delete"));

    options.AddPolicy("Orders.Read", p => p.RequireClaim("permission", "Orders.Read"));
    options.AddPolicy("Orders.Create", p => p.RequireClaim("permission", "Orders.Create"));
    options.AddPolicy("Orders.Update", p => p.RequireClaim("permission", "Orders.Update"));
    options.AddPolicy("Orders.Delete", p => p.RequireClaim("permission", "Orders.Delete"));

    options.AddPolicy("OrderLines.Read", p => p.RequireClaim("permission", "OrderLines.Read"));
    options.AddPolicy("OrderLines.Create", p => p.RequireClaim("permission", "OrderLines.Create"));
    options.AddPolicy("OrderLines.Update", p => p.RequireClaim("permission", "OrderLines.Update"));
    options.AddPolicy("OrderLines.Delete", p => p.RequireClaim("permission", "OrderLines.Delete"));

    options.AddPolicy("Invoices.Read", p => p.RequireClaim("permission", "Invoices.Read"));
    options.AddPolicy("Invoices.Create", p => p.RequireClaim("permission", "Invoices.Create"));
    options.AddPolicy("Invoices.Update", p => p.RequireClaim("permission", "Invoices.Update"));
    options.AddPolicy("Invoices.Delete", p => p.RequireClaim("permission", "Invoices.Delete"));

    options.AddPolicy("Inventory.Read", p => p.RequireClaim("permission", "Inventory.Read"));
    options.AddPolicy("Inventory.Create", p => p.RequireClaim("permission", "Inventory.Create"));
    options.AddPolicy("Inventory.Update", p => p.RequireClaim("permission", "Inventory.Update"));
    options.AddPolicy("Inventory.Delete", p => p.RequireClaim("permission", "Inventory.Delete"));

    options.AddPolicy("ReferenceRanges.Read", p => p.RequireClaim("permission", "ReferenceRanges.Read"));
    options.AddPolicy("ReferenceRanges.Create", p => p.RequireClaim("permission", "ReferenceRanges.Create"));
    options.AddPolicy("ReferenceRanges.Update", p => p.RequireClaim("permission", "ReferenceRanges.Update"));
    options.AddPolicy("ReferenceRanges.Delete", p => p.RequireClaim("permission", "ReferenceRanges.Delete"));
});

var app = builder.Build();

// --- بدء منطقة إعداد مسار الطلبات (Pipeline) ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// AuthN/AuthZ
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// --- نهاية منطقة إعداد مسار الطلبات (Pipeline) ---

app.Run();

// --- نهاية الكود الكامل والمصحح والنهائي ---