
using System.ComponentModel.DataAnnotations;

namespace Classmates.Models;

public class AddStudentsModel
{
    [Required(ErrorMessage = "Full name is required")]
    public String FullName { get; set; }
    
    
    
    
    [Required(ErrorMessage = "Address is required")] 
    public String Address { get; set; }
    
}