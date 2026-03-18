using System.ComponentModel.DataAnnotations;

namespace Faller_ELNET1_MVC.Models
{
    public class Student
    {
        [Key]
        [Display(Name = "Student ID")]
        public int Id { get; set; }
        
        [Required]
        [Display(Name = "Student Name")]
        public string Name { get; set; }

        //[Required(ErrorMessage = "Email is required")]
        //[RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Please enter a valid email address (e.g., name@example.com)")]
        //public string Email { get; set; }
        public string Course { get; set; }
        public int Age { get; set; }

        //[Required]
        //[Display(Name = "Student Name")]
        //public DateTime EnrollmentDate { get; set; }
    }
}
