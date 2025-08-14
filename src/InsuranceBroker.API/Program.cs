using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using InsuranceBroker.Application.Abstractions;
using InsuranceBroker.Application.Policies;
using InsuranceBroker.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS for local Angular dev
builder.Services.AddCors(opt => {
    opt.AddPolicy("ng-local", p => p
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials()
        .WithOrigins("http://localhost:4200"));
});

// Infrastructure & Application
builder.Services.AddInfrastructure();

// JWT
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key))
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("ng-local");
app.UseAuthentication();
app.UseAuthorization();

// Minimal Auth endpoint (demo)
app.MapPost("/api/auth/login", ([FromBody] LoginRequest req, IOptions<JwtOptions> opts) =>
{
    // Demo user check (replace with Identity later)
    if (req.Username.Equals("admin@demo.com", StringComparison.OrdinalIgnoreCase) && req.Password == "Pass@123")
    {
        var jwt = opts.Value;
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, req.Username),
            new Claim(ClaimTypes.Role, "Admin"),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(jwt.Issuer, jwt.Audience, claims, expires: DateTime.UtcNow.AddHours(8), signingCredentials: credentials);
        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        return Results.Ok(new { token = tokenString });
    }
    return Results.Unauthorized();
})
.WithName("Login")
.WithOpenApi();

// Policies endpoints
app.MapGet("/api/policies", [Authorize] async (IAppDbContext db, CancellationToken ct) =>
{
    var list = await PolicyHandlers.GetAllAsync(db, ct);
    return Results.Ok(list);
})
.WithName("GetPolicies")
.WithOpenApi();

app.MapGet("/api/policies/{id:guid}", [Authorize] async (Guid id, IAppDbContext db, CancellationToken ct) =>
{
    var item = await PolicyHandlers.GetByIdAsync(db, id, ct);
    return item is null ? Results.NotFound() : Results.Ok(item);
})
.WithName("GetPolicyById")
.WithOpenApi();

app.MapPost("/api/policies", [Authorize] async ([FromBody] CreatePolicyRequest req, IAppDbContext db, CancellationToken ct) =>
{
    var created = await PolicyHandlers.CreateAsync(db, req, ct);
    return Results.Created($"/api/policies/{created.Id}", created);
})
.WithName("CreatePolicy")
.WithOpenApi();

app.MapPut("/api/policies/{id:guid}", [Authorize] async (Guid id, [FromBody] UpdatePolicyRequest req, IAppDbContext db, CancellationToken ct) =>
{
    var ok = await PolicyHandlers.UpdateAsync(db, id, req, ct);
    return ok ? Results.NoContent() : Results.NotFound();
})
.WithName("UpdatePolicy")
.WithOpenApi();

app.MapDelete("/api/policies/{id:guid}", [Authorize] async (Guid id, IAppDbContext db, CancellationToken ct) =>
{
    var ok = await PolicyHandlers.DeleteAsync(db, id, ct);
    return ok ? Results.NoContent() : Results.NotFound();
})
.WithName("DeletePolicy")
.WithOpenApi();

// Seed demo data
SeedData(app);

app.Run();

static void SeedData(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<InsuranceBroker.Application.Abstractions.IAppDbContext>();
    var ct = new CancellationToken();
    // Add a couple of demo policies if empty
    var existing = db.Policies.Any();
    if (!existing)
    {
        db.Policies.Add(new InsuranceBroker.Domain.Entities.Policy
        {
            PolicyNumber = "POL-1001",
            HolderName = "John Doe",
            Product = "Health",
            Premium = 12000,
            StartDate = DateOnly.FromDateTime(DateTime.Today),
            EndDate = DateOnly.FromDateTime(DateTime.Today.AddYears(1))
        });
        db.Policies.Add(new InsuranceBroker.Domain.Entities.Policy
        {
            PolicyNumber = "POL-1002",
            HolderName = "Jane Smith",
            Product = "Motor",
            Premium = 8500,
            StartDate = DateOnly.FromDateTime(DateTime.Today),
            EndDate = DateOnly.FromDateTime(DateTime.Today.AddYears(1))
        });
        db.SaveChangesAsync(ct).GetAwaiter().GetResult();
    }
}

public record LoginRequest(string Username, string Password);
public record JwtOptions
{
    public string Issuer { get; init; } = "InsuranceBroker";
    public string Audience { get; init; } = "InsuranceBrokerClients";
    public string Key { get; init; } = "THIS_IS_A_DEV_ONLY_KEY_CHANGE_ME";
}
