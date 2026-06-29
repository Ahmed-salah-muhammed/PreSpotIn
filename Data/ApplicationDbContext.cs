using preSpotIn.Models;
using System.Reflection.Emit;
using preSpotIn.Enums;

namespace preSpotIn.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Company> Companies { get; set; }
        public DbSet<Workspace> Workspaces { get; set; }
        public DbSet<Resource> Resources { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<WalletTransaction> WalletTransactions { get; set; }
        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // Mandatory for Identity tables mapping

            // 1. One-to-One: User <-> Company (B2B Owner)
            modelBuilder.Entity<Company>()
                .HasOne(c => c.Owner)
                .WithOne(u => u.OwnedCompany)
                .HasForeignKey<Company>(c => c.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            // 2. One-to-Many: Company -> Workspace
            modelBuilder.Entity<Workspace>()
                .HasOne(w => w.Company)
                .WithMany(c => c.Workspaces)
                .HasForeignKey(w => w.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);

            // 3. One-to-Many: Workspace -> Resource
            modelBuilder.Entity<Resource>()
                .HasOne(r => r.Workspace)
                .WithMany(w => w.Resources)
                .HasForeignKey(r => r.WorkspaceId)
                .OnDelete(DeleteBehavior.Cascade);

            // 4. One-to-Many: Resource -> Booking (Restrict to protect historical booking records)
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Resource)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.ResourceId)
                .OnDelete(DeleteBehavior.Restrict);

            // 5. One-to-One: Booking <-> Invoice
            modelBuilder.Entity<Invoice>()
                .HasOne(i => i.Booking)
                .WithOne(b => b.Invoice)
                .HasForeignKey<Invoice>(i => i.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            // 6. One-to-Many: Booking -> Order (Restrict cascade to prevent metadata issues on ongoing sessions)
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Booking)
                .WithMany(b => b.Orders)
                .HasForeignKey(o => o.BookingId)
                .OnDelete(DeleteBehavior.Restrict);

            // 7. Enums Configuration (Stores enums as clean readable strings instead of integers in DB)
            modelBuilder.Entity<Resource>().Property(r => r.Type).HasConversion<string>();
            modelBuilder.Entity<Booking>().Property(b => b.BookingType).HasConversion<string>();
            modelBuilder.Entity<Booking>().Property(b => b.Status).HasConversion<string>();
            modelBuilder.Entity<WalletTransaction>().Property(w => w.Type).HasConversion<string>();
            modelBuilder.Entity<Order>().Property(o => o.Status).HasConversion<string>();
        }
    }
}
