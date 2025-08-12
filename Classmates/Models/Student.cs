// Models/Student.cs
using System.ComponentModel.DataAnnotations;

namespace Classmates.Models
{
    public class Student
    {
        // Primary key for database 
        public int Id { get; set; }
        
     
        
        
        
        
        
        
        
        
        
        
            /* 4. Data Annotations
       These are attributes above the properties that add 
       validation rules
       and display formatting, and database mapping.
       FirstName property: */
        // First Name with validation
        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        [Display(Name = "First Name")]
        public string Name { get; set; } = string.Empty;
        
        // string.Empty → Initializes the property with an
        // empty string instead of null.
        
        

        // Email with validation
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;
// Phone
        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Enter a valid phone number")]
        public string Phone { get; set; } = string.Empty;

        // Emergency Contact
        [Phone(ErrorMessage = "Enter a valid phone number")]
        [Display(Name = "Emergency Contact")]
        public string? EmergencyContact { get; set; }

        // Year
        [Required(ErrorMessage = "Please select year")]
        [Range(1, 4, ErrorMessage = "Year must be between 1 and 4")]
        public int Year { get; set; }
        
        // Semester
        [Required(ErrorMessage = "Please select semester")]
        [Range(1, 2, ErrorMessage = "Semester must be 1 or 2")] 
        public int Semester { get; set; }

        // Date of Birth
        [Required(ErrorMessage = "Date of birth is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        // Full name property for display purposes
        public string FullName => $"{Name}";
    }
}