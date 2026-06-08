namespace Обувь.EF_model
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Order")]
    public partial class Order
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Order()
        {
            OrderDetail = new HashSet<OrderDetail>();
        }

        public int ID { get; set; }

        [Column(TypeName = "date")]
        public DateTime Date1 { get; set; }

        [Column(TypeName = "date")]
        public DateTime Date2 { get; set; }

        public int PickPointID { get; set; }

        public int UserID { get; set; }

        [Required]
        [StringLength(10)]
        public string Code { get; set; }

        public int StatusID { get; set; }

        public virtual Pickpoint Pickpoint { get; set; }

        public virtual Status Status { get; set; }

        public virtual User User { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OrderDetail> OrderDetail { get; set; }
    }
}
