using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
namespace hugotorrico.Models
{
    public class Customer
    {
        public int CustomerId { get; set; } // ← cambia este nombre

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string DocumentNumber { get; set; }

        public List<Invoice> Invoices { get; set; }
    }
}
