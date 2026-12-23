
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

using SCG.AuditoriumBooking.api.Application.Abstractions.Persistence;
using SCG.AuditoriumBooking.api.Application.Abstractions.Security;
using SCG.AuditoriumBooking.api.Application.Abstractions.Storage;
using SCG.AuditoriumBooking.api.Application.Features.Bookings.Services;
using SCG.AuditoriumBooking.api.Application.Features.Dashboard.Services;
using SCG.AuditoriumBooking.api.Domain.Entities;
using SCG.AuditoriumBooking.api.Infrastructure.Persistence;
using SCG.AuditoriumBooking.api.Infrastructure.Persistence.Repositories;
using SCG.AuditoriumBooking.api.Infrastructure.Security;
using SCG.AuditoriumBooking.api.Infrastructure.Storage;
using SCG.AuditoriumBooking.api.Logging;
using SCG.AuditoriumBooking.Application.Features.AuditLogs.Services;
using SCG.AuditoriumBooking.Application.Features.Auditoriums.Services;
using SCG.AuditoriumBooking.Application.Features.Authentication.AuditoriumAdminRequest.Services;
using SCG.AuditoriumBooking.Application.Features.Authentication.Login.Services;
using SCG.AuditoriumBooking.Application.Features.Authentication.Register.Services;
using SCG.AuditoriumBooking.Application.Features.UserManagement.Services;
using Serilog;
using Serilog.Sinks.MSSqlServer;

using System.Data;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// --------------------------------------------------
// Controllers and database
// --------------------------------------------------

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DbConnection")));

// --------------------------------------------------
// Application services
// --------------------------------------------------

builder.Services.AddScoped<LoginService>();
builder.Services.AddScoped<RegisterUserService>();
builder.Services.AddScoped<ManageAuditoriumRequestsService>();
builder.Services.AddScoped<GetAuditLogsService>();
builder.Services.AddScoped<AuditoriumService>();
builder.Services.AddScoped<UserManagementService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IAuditoriumAvailabilityService, AuditoriumAvailabilityService>();
builder.Services.AddScoped<
    ISuperAdminDashboardService,
    SuperAdminDashboardService>();


// --------------------------------------------------
// Repositories
// --------------------------------------------------

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
builder.Services.AddScoped<IAuditoriumRepository, AuditoriumRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<ISuperAdminDashboardRepository,
SuperAdminDashboardRepository>();

// --------------------------------------------------
// Security services
// --------------------------------------------------

builder.Services.AddScoped<IPasswordVerifier, IdentityPasswordVerifier>();
builder.Services.AddScoped<ITokenService, JwtTokenService>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// --------------------------------------------------
// Auditorium image storage
// --------------------------------------------------

builder.Services.AddScoped<
    IAuditoriumImageStorage,
    AuditoriumImageStorage>();

// --------------------------------------------------
// Swagger configuration
// --------------------------------------------------

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token."
    });

    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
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

// --------------------------------------------------
// JWT configuration
// --------------------------------------------------

var jwt = builder.Configuration.GetSection("Jwt");

var jwtKey = jwt["Key"]
    ?? throw new InvalidOperationException("JWT key is missing.");

if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException(
        "JWT key must contain at least 32 bytes.");
}

var issuer = jwt["Issuer"]
    ?? throw new InvalidOperationException("JWT issuer is missing.");

var audience = jwt["Audience"]
    ?? throw new InvalidOperationException("JWT audience is missing.");

// --------------------------------------------------
// Serilog configuration
// --------------------------------------------------

builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .MinimumLevel.Override(
            "Microsoft.Hosting.Lifetime",
            Serilog.Events.LogEventLevel.Information);
});

// --------------------------------------------------
// SQL Server audit logging configuration
// --------------------------------------------------

var connectionString =
    builder.Configuration.GetConnectionString("DbConnection")
    ?? throw new InvalidOperationException(
        "Database connection string is missing.");

var columnOptions = new ColumnOptions
{
    Store = new List<StandardColumn>
    {
        StandardColumn.TimeStamp
    }
};

columnOptions.TimeStamp.ColumnName = "CreatedAt";
columnOptions.TimeStamp.DataType = SqlDbType.DateTime2;
columnOptions.TimeStamp.ConvertToUtc = true;

columnOptions.AdditionalColumns = new List<SqlColumn>
{
    new()
    {
        ColumnName = "UserId",
        PropertyName = "UserId",
        DataType = SqlDbType.Int,
        AllowNull = true
    },
    new()
    {
        ColumnName = "Action",
        PropertyName = "Action",
        DataType = SqlDbType.NVarChar,
        DataLength = 100,
        AllowNull = false
    },
    new()
    {
        ColumnName = "Status",
        PropertyName = "Status",
        DataType = SqlDbType.NVarChar,
        DataLength = 30,
        AllowNull = false
    },
    new()
    {
        ColumnName = "Description",
        PropertyName = "Description",
        DataType = SqlDbType.NVarChar,
        DataLength = 500,
        AllowNull = true
    }
};

var auditSerilog = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.MSSqlServer(
        connectionString: connectionString,
        sinkOptions: new MSSqlServerSinkOptions
        {
            TableName = "AuditLogs",
            SchemaName = "dbo",
            AutoCreateSqlTable = false,
            BatchPostingLimit = 1,
            BatchPeriod = TimeSpan.FromSeconds(1)
        },
        columnOptions: columnOptions)
    .CreateLogger();

builder.Services.AddSingleton<AuditLogger>(
    _ => new AuditLogger(auditSerilog));

// --------------------------------------------------
// Authentication - JWT Bearer
// --------------------------------------------------


builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,

            ValidateAudience = true,
            ValidAudience = audience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),

            NameClaimType = ClaimTypes.Name,
            RoleClaimType = ClaimTypes.Role
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var userIdValue = context.Principal?
                    .FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (!int.TryParse(userIdValue, out var userId))
                {
                    context.Fail("Invalid user identity.");
                    return;
                }

                var userRepository = context.HttpContext
                    .RequestServices
                    .GetRequiredService<IUserRepository>();

                var user = await userRepository.FindByIdAsync(
                    userId,
                    context.HttpContext.RequestAborted);

                if (user is null || !user.IsActive)
                {
                    context.Fail("User account is inactive or unavailable.");
                }
            }
        };
    });

builder.Services.AddAuthorization();

// --------------------------------------------------
// Build application
// --------------------------------------------------

var app = builder.Build();

// --------------------------------------------------
// Display API startup addresses
// --------------------------------------------------

app.Lifetime.ApplicationStarted.Register(() =>
{
    var server = app.Services.GetRequiredService<IServer>();

    var addresses = server.Features
        .Get<IServerAddressesFeature>()?
        .Addresses;

    Console.WriteLine();
    Console.WriteLine("AUDITORIUM BOOKING API STARTED");

    if (addresses != null)
    {
        foreach (var address in addresses)
        {
            Console.WriteLine($"Now listening on: {address}");
        }
    }

    Console.WriteLine();
});

// --------------------------------------------------
// Swagger
// --------------------------------------------------

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// --------------------------------------------------
// Middleware pipeline
// --------------------------------------------------

app.UseHttpsRedirection();

app.UseSerilogRequestLogging();

// Default wwwroot static files
app.UseStaticFiles();

// Public auditorium image storage
var auditoriumImagesPath = Path.Combine(
    app.Environment.ContentRootPath,
    "Uploads",
    "Auditoriums");

Directory.CreateDirectory(auditoriumImagesPath);

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(auditoriumImagesPath),
    RequestPath = "/uploads/auditoriums"
});

// Authentication and authorization
app.UseAuthentication();
app.UseAuthorization();

// Map API controller routes
app.MapControllers();

// --------------------------------------------------
// Run application
// --------------------------------------------------

try
{
    Log.Information("Auditorium Booking API starting");

    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Auditorium Booking API terminated unexpectedly");
}
finally
{
    await Log.CloseAndFlushAsync();
}
