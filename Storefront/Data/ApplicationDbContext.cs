using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace eStore.Storefront.Data;

/// <summary>Stores gateway identity accounts.</summary>
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<ApplicationUser>(user =>
        {
            user.HasIndex(applicationUser => applicationUser.NormalizedEmail).IsUnique();
            user.ToTable(table => table.HasCheckConstraint(
                "CK_AspNetUsers_Email_AtSign",
                "[Email] IS NOT NULL AND LEN(LTRIM(RTRIM([Email]))) > 0 AND CHARINDEX('@', [Email]) > 1 AND CHARINDEX('@', [Email]) < LEN([Email]) AND CHARINDEX('@', [Email], CHARINDEX('@', [Email]) + 1) = 0"));
        });
    }
}
