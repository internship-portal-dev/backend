using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using InternManager.Common.Configuration;
using InternManager.Models;

var builder = WebApplication.CreateBuilder(args);
var myCors = "_myAllowSpecificOrigins";
var jwtSetting = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();

builder.Services.AddOptions<JwtSettings>().Bind(builder.Configuration.GetSection("JwtSettings")).ValidateDataAnnotations().ValidateOnStart();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "intern-manager", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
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
                },
                Scheme = "bearer",
                Name = "Bearer",
                In = ParameterLocation.Header,
            },
            Array.Empty<string>()
        }
    });
});
builder.Services.AddDbContext<InternManagerContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnections")));
builder.Services.AddCors(options =>
{
    options.AddPolicy(myCors,

                          policy =>
                          {
                              policy.WithOrigins(builder.Configuration.GetSection("CorsSettings:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>())
                              .AllowAnyHeader()
                              .AllowAnyMethod()
                              .AllowCredentials();
                          });
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddMediatR(typeof(Program).Assembly);
builder.Services.AddAuthentication()
        .AddJwtBearer(jwtOptions =>
        {
            jwtOptions.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateIssuerSigningKey = true,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSetting.Key)),
                ValidAudience = jwtSetting.Audience,
                ValidIssuer = jwtSetting.Issuer,
            };

            jwtOptions.MapInboundClaims = true;

            jwtOptions.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    context.Token = context.Request.Cookies["accessToken"];
                    return Task.CompletedTask;
                }
            };
        });
builder.Services.AddAuthorization(o =>
{
    o.AddPolicy("sinhvien", p => p.RequireClaim(ClaimTypes.Role, "sinhvien"));
    o.AddPolicy("donvi", p => p.RequireClaim(ClaimTypes.Role, "donvi"));
    o.AddPolicy("khoa", p => p.RequireClaim(ClaimTypes.Role, "khoa"));
});
builder.Services.AddHttpContextAccessor();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseCors(myCors);
app.UseAuthorization();
app.MapControllers();
app.Run();
