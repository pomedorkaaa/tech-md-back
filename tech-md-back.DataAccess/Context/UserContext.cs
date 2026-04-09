using Microsoft.EntityFrameworkCore;
using tech_md_back.Domain;


namespace tech_md_back.DataAccess.Context
{
  public class UserContext : DbContext
  {
    public DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
      if (!optionsBuilder.IsConfigured)
      {
        optionsBuilder.UseSqlServer(DbSession.ConnectionString);
      }
    }
  }
}
