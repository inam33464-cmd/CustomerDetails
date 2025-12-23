using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CustomerDetails.Models
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }
        [Column("Customer Name" , TypeName = "varchar(100)")]
        [Required]
        public string  CustomerName { get; set; }

        [Column("Customer Address", TypeName = "varchar(100)")]
        [Required]
        public string  CustomerAddress { get; set; }

        [Column("Customer PhoneNumber ", TypeName = "varchar(100)")]
        [Required]

        public string  CustomerPhoneNumber { get; set; }

        [Column("Customer Email", TypeName = "varchar(100)")]
        [Required]
        public string  CustomerEmail { get; set; }

    }
}
