using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL
{
    // ---------- LabDB (Exercises 1–3) ----------
    [Table("Customers")]
    public class Customer
    {
        public int Id { get; set; }               // CustomerId
        [Required, StringLength(100)] public string Name { get; set; }
        [Required, StringLength(100)] public string Email { get; set; }
    }

    [Table("Suppliers")]
    public class Supplier
    {
        public int Id { get; set; }
        [Required, StringLength(100)] public string Name { get; set; }
        [StringLength(20)] public string Phone { get; set; }
        [StringLength(200)] public string Address { get; set; }
        public override string ToString() => Name;
    }

    [Table("Products")]
    public class Product
    {
        public int Id { get; set; }
        [Required, StringLength(100)] public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int SupplierId { get; set; }
    }

    [Table("tblUsers")]
    public class User
    {
        [Key] public int UserID { get; set; }
        [Required, StringLength(50)] public string Username { get; set; }
        [Required, StringLength(50)] public string Password { get; set; }
    }
}
