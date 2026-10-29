using AcademicAttendanceApi.Data;
using AcademicAttendance.Shared.Controllers;
using AcademicAttendance.Shared.Extensions;
using AcademicAttendance.Shared.Services;

var builder = WebApplication.CreateBuilder(args);

// Database connection
builder.Services.AddDatabase<AppDbContext>(builder.Configuration);

// Identity user
builder.Services.AddAppIdentity<AppDbContext>();

// Services
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<RoleService>();

// Authentication token
builder.Services.AddJwtAuthentication(builder.Configuration);

// Discover controllers inside the DLL
builder.Services.AddControllers()
    .AddApplicationPart(typeof(AuthController).Assembly);

// Swagger configuration from Shared DLL
builder.Services.AddSwaggerConfiguration();

// Convert all routes to lowercase
builder.Services.AddRouting(option => option.LowercaseUrls = true);

// Configure problem details with custom exception handler
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var app = builder.Build();

// Seed identity data
await app.Services.SeedIdentityAsync();

// Add exception handler middleware
app.UseExceptionHandler();

// Swagger middleware from Shared DLL
app.UseSwaggerConfiguration();

app.UseHttpsRedirection();

// Authentication middleware
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();