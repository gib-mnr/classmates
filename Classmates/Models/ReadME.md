
using System.ComponentModel.DataAnnotations;

namespace Classmates.Models;

public class AddStudentsModel
{

    [Required(ErrorMessage = "First name is required")]
    public String FullName { get; set; } = string.Empty;

}