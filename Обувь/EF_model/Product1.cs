namespace Обувь.EF_model
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Product1
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Product1()
        {
            OrderDetail = new HashSet<OrderDetail>();
        }

        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ID { get; set; }

        [Required]
        [StringLength(20)]
        public string Article { get; set; }

        [Required]
        [StringLength(30)]
        public string Name { get; set; }

        public int UnitID { get; set; }

        [Column(TypeName = "money")]
        public decimal Cost { get; set; }

        public int ProviderID { get; set; }

        public int ManufaactoryID { get; set; }

        public int CategoryID { get; set; }

        public decimal Sale { get; set; }

        public decimal Stock { get; set; }

        [Required]
        public string Title { get; set; }

        public virtual Category Category { get; set; }

        public virtual Manufactory Manufactory { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OrderDetail> OrderDetail { get; set; }

        public virtual Provider Provider { get; set; }

        public virtual Unit Unit { get; set; }
    }
}
