using System;

namespace Library.Models
{
    public class Book
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string CoverImagePath { get; set; } = string.Empty;
        public bool IsBorrowed { get; set; }
        public string? BorrowedBy { get; set; }
        public DateTime? DueDate { get; set; }
        public double Rating { get; set; }
    }
}
