using System.Data.Entity;

namespace ModelEF
{
    
    public partial class BeautyShopDBEntities : DbContext
    {
        public BeautyShopDBEntities() : base("name=BeautyShopDBEntities")
        {
            
            Database.SetInitializer<BeautyShopDBEntities>(null);
        }

        public virtual DbSet<Manufacturer> Manufacturer { get; set; }
        public virtual DbSet<Product> Product { get; set; }
        public virtual DbSet<ProductSale> ProductSale { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Product>()
                .HasMany(p => p.Product1)
                .WithMany(p => p.Product2)
                .Map(m => m.ToTable("AttachedProduct")
                           .MapLeftKey("MainProductID")
                           .MapRightKey("AttachedProductID"));

            
            modelBuilder.Entity<Product>()
                .HasMany(p => p.ProductSale)
                .WithRequired(s => s.Product)
                .HasForeignKey(s => s.ProductID)
                .WillCascadeOnDelete(false);

            
            modelBuilder.Entity<Manufacturer>()
                .HasMany(m => m.Product)
                .WithOptional(p => p.Manufacturer)
                .HasForeignKey(p => p.ManufacturerID);
        }
    }
}
