using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shekho.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }
        [Required]
        public string CourseTitle { get; set; }
        public string CourseDescription { get; set; }
        public decimal CoursePrice { get; set; }
        public bool IsFree { get; set; }
        public string? ThumbnailPath { get; set; }
        public bool IsApproved { get; set; }
        public bool IsPublished { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string? InstructorId { get; set; }
        
        [ForeignKey("InstructorId")]
        [ValidateNever]
        public IdentityUser User { get; set; }
        public ICollection<CourseSection>? courseSections { get; set; }

    }
}
