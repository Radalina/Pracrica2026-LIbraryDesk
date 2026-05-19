using System;

namespace Library.Models
{
    public class Settings
    {
        // Loan settings
        public int LoanDurationDays { get; set; } = 14;
        public int MaxBooksPerUser { get; set; } = 5;
        public decimal PenaltyPerDay { get; set; } = 2.00m;

        // Notifications
        public int RemindBeforeDays { get; set; } = 2;
        public bool NotifyOnOverdue { get; set; } = true;
        public bool SendEmailNotifications { get; set; } = true;

        // Library info
        public string LibraryName { get; set; } = "Biblioteca Centrală";
        public string Address { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";

        // Other settings
        public bool EnableRecommendations { get; set; } = true;
        public bool KeepBorrowHistory { get; set; } = true;
        public bool EnableRatings { get; set; } = true;

        // Security
        public string AdminPassword { get; set; } = "admin"; // simple default; changeable via UI

        // Backup info
        public DateTime? LastBackup { get; set; }
        // UI
        public string Theme { get; set; } = "Dark"; // "Dark" or "Light"
        public string Language { get; set; } = "ro"; // "ro" or "en"
        public string UserAvatarPath { get; set; } = "";
        public string AdminAvatarPath { get; set; } = "";
    }
}
