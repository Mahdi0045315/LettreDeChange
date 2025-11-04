using Microsoft.EntityFrameworkCore;

namespace Models
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Client> Clients { get; set; }
        public DbSet<Police> Polices { get; set; }
        public DbSet<Echeance> Echeances { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Chaine de connexion directe ici
            optionsBuilder.UseSqlServer("server=(localdb)\\MSSQLLocalDB;database=LettreChangeDb;Trusted_Connection=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Clés primaires
            modelBuilder.Entity<Client>().HasKey(c => c.IdClient);
            modelBuilder.Entity<Police>().HasKey(p => p.IdPol);
            modelBuilder.Entity<Echeance>().HasKey(e => e.IdEch);

            // Relations
            modelBuilder.Entity<Client>()
                .HasMany(c => c.Polices)
                .WithOne(p => p.Client)
                .HasForeignKey(p => p.ClientId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Police>()
                .HasMany(p => p.Echeances)
                .WithOne(e => e.Police)
                .HasForeignKey(e => e.PoliceId)
                .OnDelete(DeleteBehavior.Cascade);

            // Précision pour les colonnes DECIMAL
            modelBuilder.Entity<Police>()
                .Property(p => p.MontTot)
                .HasPrecision(18, 2); // 18 chiffres, dont 2 après la virgule

            modelBuilder.Entity<Echeance>()
                .Property(e => e.Montant)
                .HasPrecision(18, 2);
            modelBuilder.Entity<Client>()
                .Property(c => c.NumRIP)
                .HasPrecision(20, 0); 
        }


    }
}