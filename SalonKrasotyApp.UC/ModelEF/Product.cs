using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ModelEF
{
    
    [Table("Product")]
    public partial class Product
    {
        public Product()
        {
            ProductSale = new HashSet<ProductSale>();
            Product1 = new HashSet<Product>();
            Product2 = new HashSet<Product>();
        }

        public int ID { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [Column(TypeName = "money")]
        public decimal Cost { get; set; }

        public string Description { get; set; }

        [StringLength(1000)]
        public string MainImagePath { get; set; }

        public bool IsActive { get; set; }

        public int? ManufacturerID { get; set; }

        public virtual Manufacturer Manufacturer { get; set; }

       
        public virtual ICollection<ProductSale> ProductSale { get; set; }

        
        public virtual ICollection<Product> Product1 { get; set; }

        
        public virtual ICollection<Product> Product2 { get; set; }
    }
}
