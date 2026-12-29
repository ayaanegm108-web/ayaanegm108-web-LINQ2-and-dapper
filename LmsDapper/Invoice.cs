using System;
using System.Collections.Generic;
using System.Text;

namespace LmsDapper
{
    public class Invoice
    {
        public long Id { get; set; }
        public string InvoiceNumber { get; set; } = "";
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public StudentProfile Student { get; set; } = null!;
    }
}
