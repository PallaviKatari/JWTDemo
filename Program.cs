using DotNetEnv;
using JWTDemo.Data;
using JWTDemo.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

// Load environment variables from .env file
Env.Load(); 

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token below (without the 'Bearer' prefix)"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//dotnet ef dbcontext scaffold "Server=(localdb)\MSSQLLocalDB;Database=JWTDb;Trusted_Connection=True;" Microsoft.EntityFrameworkCore.SqlServer -o Data -c AppDbContext --data-annotations
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

//Register the TokenService in the DI Container
builder.Services.AddScoped<TokenService>();
//You can generate a secure key using PowerShell:
//[convert]::ToBase64String((1..32 | ForEach - Object { Get - Random - Max 256}))
var jwtKey = Environment.GetEnvironmentVariable("JWT_KEY")!;
var jwtIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER")!;
var jwtAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE")!;

var key = Encoding.UTF8.GetBytes(jwtKey);

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });

builder.Services.AddAuthorization();

//Cross-Origin Resource Sharing - ACCESS THE API IN VARIOUS APPLICATIONS
//If I do not add the Cors policy and if any FrontEnd application tries to access my endpoint it will lead to CORS error
//Register the CORS service in my DI container
//If I have a Frontend application in Angular or React or Vue.js or Blazor WebAssembly or any other technology
//and if that application tries to access my API endpoints, it will lead to CORS error
//So, to avoid that CORS error, I am adding the CORS service in my DI container
//Specific Origins can also be added instead of AllowAnyOrigin()
//AllowAnyMethod() - GET, POST, PUT, DELETE, PATCH, etc.
//AllowOrigin for specific origins can also be added using WithOrigins("http://example.com")
builder.Services.AddCors(c => {
    c.AddPolicy("AllowOrigin", options => options.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

//I am adding my CORS Built-in Middleware to my HTTP Pipeline
app.UseCors(options => options.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

// Enable Swagger ALWAYS (dev + production)
app.UseSwagger();

app.UseSwaggerUI(options =>
{
    // Swagger at root URL
    options.RoutePrefix = string.Empty;
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "JWT Demo API V1");
});

// Optional: Redirect "/" → "/index.html" (Swagger)
app.MapGet("/", context =>
{
    context.Response.Redirect("/index.html");
    return Task.CompletedTask;
});


app.UseHttpsRedirection();

app.UseAuthentication();   // 🔹 required for JWT
app.UseAuthorization();

app.MapControllers();

app.Run();
