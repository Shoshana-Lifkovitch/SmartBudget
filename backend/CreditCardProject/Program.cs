using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Repository;
using Repository.interfaces;
using Repository.Repositories;
using Repository.Entities;
using Service.Interface;
using Service.Services;
using Service.BackgroundServices;
using Service.Dto;
using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. הגדרות בסיסיות
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHttpClient();


// 2. בסיס נתונים
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<IContext, DataContext>(options =>
    options.UseSqlServer(connectionString));

// --- הגדרות JWT ---
var jwtSettings = builder.Configuration.GetSection("Jwt");
var keyString = jwtSettings["Key"];
var key = Encoding.UTF8.GetBytes(keyString);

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
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireAssertion(context =>
            context.User.HasClaim(c =>
                (c.Type == "admin" || c.Type == "IsAdmin") &&
                c.Value.ToLower() == "true")));
});
// 3. רישום Repositories
builder.Services.AddScoped<IRepository<User>, UserRepository>();
builder.Services.AddScoped<IRepository<Alert>, AlertRepository>();
builder.Services.AddScoped<IRepository<Category>, CategoryRepository>();
builder.Services.AddScoped<IRepository<Expense>, ExpenseRepository>();
builder.Services.AddScoped<IRepository<Invoice>, InvoiceRepository>();
builder.Services.AddScoped<IRepository<MonthlyBudget>, MonthlyBudgetRepository>();
builder.Services.AddScoped<IRepository<VendorRule>, VendorRuleRepository>();
// הוסיפי את השורה הזו בסעיף 3 (רישום Repositories)
builder.Services.AddScoped<IRepository<DefaultCategory>, DefaultCategoryRepository>();

// 4. רישום Services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAlertService, AlertService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IExpenseService, ExpenseService>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();
builder.Services.AddScoped<IMonthlyService, MonthlyService>();
builder.Services.AddScoped<IVendorService, VendorService>();
builder.Services.AddScoped<ILogin, LoginService>();
builder.Services.AddScoped<AlertRepository>();



// רישום מחלקות ספציפיות אם ה-Services דורשים אותן ישירות
builder.Services.AddScoped<MonthlyBudgetRepository>();
builder.Services.AddScoped<VendorRuleRepository>();
builder.Services.AddScoped<CategoryRepository>();

// 5. רישום Background Service
builder.Services.AddHostedService<EmailInvoiceProcessor>();

// 6. Gemini API Client
string geminiKey = builder.Configuration["GeminiApiKey"];
builder.Services.AddScoped<GoogleAIClient>(sp =>
{
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    return new GoogleAIClient(geminiKey, factory);
});

// 7. AutoMapper
builder.Services.AddAutoMapper(typeof(MyMapper));

// 8. Swagger עם תמיכה ב-JWT
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "CreditCardProject API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "כתבי: Bearer {token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new string[] {}
        }
    });
});

// 9. הגדרת CORS מאוחדת (שימי לב לכתובות!)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:5174", "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// --- Pipeline ---
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

// חשוב: UseCors חייב לבוא לפני Authentication ו-Authorization
app.UseCors("AllowReactApp");

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();