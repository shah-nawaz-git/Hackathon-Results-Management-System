using System;
using System.ComponentModel.DataAnnotations;

namespace HackathonApp.Data.Entities
{
    public class Project
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string TeamName { get; set; } = null!;

        [Required, MaxLength(120)]
        public string ProjectName { get; set; } = null!;

        [Required, MaxLength(50)]
        public string Category { get; set; } = null!;

        public DateTime EventDate { get; set; }

        // decimal(5,2) -> up to 999.99 but we only need 0-100.00
        public decimal Score { get; set; }

        public int Members { get; set; }

        [Required, MaxLength(100)]
        public string Captain { get; set; } = null!;
    }
}
