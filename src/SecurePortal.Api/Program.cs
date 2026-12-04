using SecurePortal.Application.Accounts.GetAccountById;
using SecurePortal.Infrastructure;
using System.Net.Http.Headers;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;

const string angularDevCorsPolicy = "AngularDevCors";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure();
builder.Services.AddScoped<GetAccountByIdHandler>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["Jwt:Authority"];
        options.Audience = builder.Configuration["Jwt:Audience"];
    });
builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy(angularDevCorsPolicy, policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors(angularDevCorsPolicy);
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/api/accounts/{id:guid}", async (
    Guid id,
    HttpContext httpContext,
    GetAccountByIdHandler handler,
    CancellationToken cancellationToken) =>
{
    var requesterId = httpContext.User.Identity?.IsAuthenticated == true
        ? httpContext.User.FindFirstValue("sub")
            ?? httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)
        : null;

    if (requesterId is null
        && app.Environment.IsDevelopment()
        && !HasBearerToken(httpContext.Request))
    {
        requesterId = httpContext.Request.Headers["X-Requester-Id"].FirstOrDefault();
    }

    try
    {
        var query = new GetAccountByIdQuery(id, requesterId ?? string.Empty);
        var account = await handler.HandleAsync(query, cancellationToken);

        return account is null
            ? Results.NotFound()
            : Results.Ok(account);
    }
    catch (UnauthorizedAccessException)
    {
        return Results.Problem(
            statusCode: StatusCodes.Status403Forbidden,
            title: "Forbidden",
            detail: "You do not have permission to access this account.");
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(ex.Message);
    }
})
.WithName("GetAccountById");

app.Run();

static bool HasBearerToken(HttpRequest request)
{
    return AuthenticationHeaderValue.TryParse(request.Headers.Authorization, out var authorization)
        && authorization.Scheme.Equals(JwtBearerDefaults.AuthenticationScheme, StringComparison.OrdinalIgnoreCase)
        && !string.IsNullOrWhiteSpace(authorization.Parameter);
}
