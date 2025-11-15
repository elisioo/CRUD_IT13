using System;

namespace Ordering_Sorono_IT13.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string Customer { get; set; } = "";
        public string Items { get; set; } = "";
        public decimal Total { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime Date { get; set; }
        public bool IsArchived { get; set; } = false;
        public DateTime? ArchivedDate { get; set; }
    }
}