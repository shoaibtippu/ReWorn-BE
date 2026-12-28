using System.Text;
using FastEndpoints;
using FastEndpoints.Swagger;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using ReWorn.Adapters.Azure.Blob;
using ReWorn.Adapters.FastEndpoint;
using ReWorn.Adapters.PostgreSql;
using ReWorn.Adapters.PostgreSql.Contexts;
using ReWorn.Application.Configurations;
using ReWorn.Application.Ports.Out.Messaging;
using ReWorn.Host.Services;
using ReWorn.Common.Traits;
using ReWorn.Host;
using ReWorn.Host.Hubs;
using ReWorn.Host.Services;

// Catch unhandled exceptions that would otherwise crash silently
AppDomain.CurrentDomain.UnhandledException += (_, e) =>
{
    var msg = $"[CRASH {DateTime.UtcNow:O}] {e.ExceptionObject}";
    Console.Error.WriteLine(msg);
    File.AppendAllText("crash.log", msg + Environment.NewLine);
};

TaskScheduler.UnobservedTaskException += (_, e) =>
{
    var msg = $"[UNOBSERVED TASK {DateTime.UtcNow:O}] {e.Exception}";
    Console.Error.WriteLine(msg);
    File.AppendAllText("crash.log", msg + Environment.NewLine);
    e.SetObserved();
};

var builder = WebApplication.CreateBuilder(args);

// ── HTTP context / session ────────────────────────────────────────────
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ISessionInfoProvider, SessionInfoProvider>();

// ── JWT settings ──────────────────────────────────────────────────────
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
var jwt = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>()!;

// ── Identity ──────────────────────────────────────────────────────────
builder.Services.AddIdentityCore<IdentityUser>(opts =>
    {
        opts.Password.RequireNonAlphanumeric = false;
        opts.Password.RequireUppercase = false;
        opts.Password.RequiredLength = 8;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// ── Database ──────────────────────────────────────────────────────────
builder.Services.AddPostgreSqlAdapter(builder.Configuration);

// ── Blob storage ──────────────────────────────────────────────────────
builder.Services.AddAzureBlobAdapter(builder.Configuration);

// ── JWT Authentication ────────────────────────────────────────────────
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer("Bearer", opts =>
    {
        opts.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret))
        };
        opts.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hub/chat"))
                    context.Token = accessToken;
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorizationBuilder()
    .SetDefaultPolicy(new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build());

// ── FastEndpoints + Application services ─────────────────────────────
builder.Services.AddFastEndpointAdapter();

// ── CORS ──────────────────────────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "https://localhost:3000")
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

// ── HTTP client (used for Google userinfo calls) ──────────────────────
builder.Services.AddHttpClient("Google");

// ── SignalR ───────────────────────────────────────────────────────────
builder.Services.AddSignalR();
builder.Services.AddScoped<IChatNotifier, SignalRChatNotifier>();
builder.Services.AddScoped<INotificationPusher, SignalRNotificationPusher>();

// ── Swagger (FastEndpoints.Swagger / NSwag) ───────────────────────────
builder.Services
    .AddFastEndpoints()
    .SwaggerDocument(o =>
    {
        o.DocumentSettings = s =>
        {
            s.Title = "RE:WORN API";
            s.Version = "v1";
            s.Description = "Premium peer-to-peer thrift marketplace API";
        };
        o.AutoTagPathSegmentIndex = 3;
    });

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();

app.UseFastEndpoints(c =>
    {
        c.Endpoints.ShortNames = false;
    })
    .UseSwaggerGen();

app.MapHub<ChatHub>("/hub/chat");

// ── Seed default roles + demo data ───────────────────────────────────
try
{
    using var scope = app.Services.CreateScope();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    foreach (var role in new[] { "Buyer", "Seller", "Admin" })
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }

    var seeder = new DataSeeder(
        scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>(),
        scope.ServiceProvider.GetRequiredService<ApplicationDbContext>());
    await seeder.SeedAsync();
}
catch (Exception ex)
{
    var msg = $"[STARTUP ERROR {DateTime.UtcNow:O}] Seeder failed: {ex}";
    Console.Error.WriteLine(msg);
    File.AppendAllText("crash.log", msg + Environment.NewLine);
    // Don't rethrow — a seeder failure should not prevent the app from starting
}

app.Run();
