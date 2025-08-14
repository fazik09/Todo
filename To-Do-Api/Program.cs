using System.Text;
using To_Do_Api.Application.Queries;
using To_Do_Api.Application.Validators;
using To_Do_Api.Domain.Interfaces;
using To_Do_Api.Infrastructure.Persistance;
using To_Do_Api.Infrastructure.Repositories;
using Carter;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using To_Do_Api.Application.Commands;
using To_Do_Api.Application.Features.Users.Commands;
using To_Do_Api.Application.Features.Users.Queries;
using To_Do_Api.Application.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\""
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
            new string[] { }
        }
    });
});
builder.Services.AddDbContext<TodoDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSql"));
});

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(GetTodoByIdQuery).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(GetAllTodosQuery).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(UpdateTodoCommand).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(DeleteTodoCommand).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(CreateTodoCommand).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(GetUserByIdQuery).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(GetAllUsersQuery).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(UpdateUserCommand).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(DeleteUserCommand).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(CreateUserCommand).Assembly);
});

builder.Services.AddCarter();

builder.Services.AddScoped<ITodoRepository, TodoRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddValidatorsFromAssemblyContaining<TodosValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<UserValidator>();
builder.Services.AddScoped<TokenService>();

var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.ASCII.GetBytes(jwtSettings["Key"]!);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key),
        
    };
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Admin", policy => policy.RequireRole("Admin"));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if ( app.Environment.IsDevelopment() )
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();
app.MapCarter();

app.MapGet("/api/test", ([FromServices] TodoDbContext _context) =>
{
    return Results.Ok(_context.Users.FirstOrDefault(u => u.Username == "admin@gmail.com"));
});

app.Run();
