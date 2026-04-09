using System.ComponentModel.DataAnnotations;

namespace HostelManagementSystem.Models
{
    public class Student
    {
        [Key]
        public int StudentID { get; set; }

        [Required, Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, Display(Name = "Phone Number")]
        public string Phone { get; set; }

        [Required]
        public string UniversityID { get; set; }

        public DateTime RegistrationDate { get; set; } = DateTime.Now;
    }
}