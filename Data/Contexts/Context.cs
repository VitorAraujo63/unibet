using Microsoft.EntityFrameworkCore;
using UniBet.Entities;

namespace UniBet.Data.Contexts;

public class Context : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Deposit> Deposits { get; set; }

    public Context(DbContextOptions<Context> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasKey(usr => usr.Id);
        
        modelBuilder.Entity<Deposit>()
            .HasKey(dpst => dpst.Id);

        modelBuilder.Entity<Deposit>()
            .HasOne(dpst => dpst.User)
            .WithMany(usr => usr.Deposits)
            .HasForeignKey(dpst => dpst.UserId);
        
        base.OnModelCreating(modelBuilder);
    }
}