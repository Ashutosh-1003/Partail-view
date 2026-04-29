using System.ComponentModel.DataAnnotations;

namespace Partail_view.Models
{
    public class Student
    {
        [Required(ErrorMessage = "Please enter you id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter your name")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can contain only letters and spaces")]
        public String Name { get; set; }

        [Required(ErrorMessage = "Please enter you Address")]
        public string Address { get; set; }
      

        [Required(ErrorMessage = "Please enter your email")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Please enter a valid email address")]
        public String Email { get; set; }  
        
        
    }
}
