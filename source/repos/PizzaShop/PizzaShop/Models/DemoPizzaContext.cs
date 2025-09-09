using Microsoft.EntityFrameworkCore;

namespace PizzaShop.Models;

public partial class DemoPizzaContext : DbContext
{
    public DemoPizzaContext() { }

    public DemoPizzaContext(DbContextOptions<DemoPizzaContext> options) : base(options) { }

    public virtual DbSet<Pizza> Pizzas { get; set; }
    public virtual DbSet<CartItem> CartItems { get; set; }
    public virtual DbSet<Order> Orders { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=demoPizza;Trusted_Connection=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pizza>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Pizza__3214EC0764C75546");
            entity.ToTable("Pizza");
            entity.Property(e => e.Size).HasMaxLength(20).IsUnicode(false);
            entity.Property(e => e.Type).HasMaxLength(50).IsUnicode(false);
        });

        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
