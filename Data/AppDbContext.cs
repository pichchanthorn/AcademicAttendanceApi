
using AcademicAttendance.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace AcademicAttendanceApi.Data;

public class AppDbContext(
    DbContextOptions<AppDbContext> options,
    IHttpContextAccessor httpContextAccessor)
    : AppDbContextBase<AppDbContext>(options, httpContextAccessor)
{
}
