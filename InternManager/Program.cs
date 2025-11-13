using InternManager.Common.Configuration;
using InternManager.Models;
using InternManager.Service.ICreateAccount;
using InternManager.Service.IIntern;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Npgsql;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var myCors = "_myAllowSpecificOrigins";
var jwtSetting = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();

var dataSourceBuilder = new NpgsqlDataSourceBuilder(builder.Configuration.GetConnectionString("DefaultConnections"));
dataSourceBuilder.MapEnum<InternStatusEnum>("intern_status_enum");
dataSourceBuilder.MapEnum<RoleEnum>("role_enum");
dataSourceBuilder.MapEnum<FormStatusEnum>("form_status_enum");
var dataSource = dataSourceBuilder.Build();

builder.Services.AddOptions<JwtSettings>().Bind(builder.Configuration.GetSection("JwtSettings")).ValidateDataAnnotations().ValidateOnStart();

builder.Services.AddScoped<IAccountService, CreateAccount>();
builder.Services.AddScoped<IInternService, InternManager.Service.IIntern.InternService>();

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
{
    options.UseNpgsql(dataSource, o =>
    {
        o.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
        o.MapEnum<InternStatusEnum>("intern_status_enum");
        o.MapEnum<RoleEnum>("role_enum");
        o.MapEnum<FormStatusEnum>("form_status_enum");
    });
});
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
        });
builder.Services.AddAuthorization(o =>
{
    o.AddPolicy("sinhvien", p => p.RequireClaim(ClaimTypes.Role, new[] { "donvi", "sinhvien", "khoa", "admin" }));
    o.AddPolicy("giamsat", p => p.RequireClaim(ClaimTypes.Role, "sinhvien", "giamsat", "donvi", "khoa"));
    o.AddPolicy("donvi", p => p.RequireClaim(ClaimTypes.Role, "donvi","khoa", "admin"));
    o.AddPolicy("khoa", p => p.RequireClaim(ClaimTypes.Role, "khoa", "admin"));
    o.AddPolicy("admin", p => p.RequireClaim(ClaimTypes.Role, "admin"));
});
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<InternManagerContext>();
        context.Database.Migrate();
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogInformation("Database migration completed successfully.");
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating the database.");
        throw;
    }
}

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
