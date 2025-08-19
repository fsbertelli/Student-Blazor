using Microsoft.AspNetCore.Components.Forms;
using System.ComponentModel.DataAnnotations;

namespace StudentBlazor.Models
{
    public class Course
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, StringLength(120, MinimumLength = 2)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty;

        [Required]
        public DateOnly StartDate { get; set; }

        [Required, Range(1,500)]
        public int WorkloadHours { get; set; }

        public bool IsActive { get; set; }

    }
}
