using System;

namespace Ordering_Sorono_IT13.Models
{
    public class MenuItem
    {
        public int Id { get; set; }
        public string ItemName { get; set; } = "";
        public string Category { get; set; } = "";
        public decimal Price { get; set; }
        public string Description { get; set; } = "";
        public bool IsAvailable { get; set; } = true;
        public DateTime DateAdded { get; set; }
        public bool IsArchived { get; set; } = false;
        public DateTime? ArchivedDate { get; set; }
    }
}