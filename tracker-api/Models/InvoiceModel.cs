using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TrackerApi.Enums;

namespace TrackerApi.Models
{
    public class InvoiceModel
    {
        [Key]
        public int InvoiceNumber { get; set; }
        public required int CustomerId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime DueDate { get; set; }
        [Precision(18, 4)]
        [Column(TypeName = "decimal(18, 4)")]
        public decimal InvoiceAmount { get; set; }
        [Precision(18, 4)]
        [Column(TypeName = "decimal(18, 4)")]
        public decimal PaidAmount { get; set; }
        [Precision(18, 4)]
        [Column(TypeName = "decimal(18, 4)")]
        public decimal Balance { get; set; }
        public InvoiceStatus Status { get; set; }
    }
}
