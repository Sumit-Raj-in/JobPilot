using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace JobPilot.Api.Data;

// IdentityDbContext already contains the login tables (AspNetUsers, AspNetRoles, ...).
// App tables (Applications, Resumes) will be added here as DbSet<T> properties.
public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<IdentityUser>(options)
{
}
