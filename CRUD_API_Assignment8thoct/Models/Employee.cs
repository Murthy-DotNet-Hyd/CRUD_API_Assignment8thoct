using System.ComponentModel.DataAnnotations;

namespace CRUD_API_Assignment8thoct.Models
{
    public class Employee
    {
       
        [Required(ErrorMessage = "ID is mandatory.")]
        public int Id { get; set; }

      
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 30 characters.")]
        public string Name { get; set; }

       
        [Required(ErrorMessage = "Department is required.")]
        public string Department { get; set; }

       
        [Required(ErrorMessage = "Mobile number is required.")]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Mobile number must be exactly 10 digits.")]
        public string MobileNumber { get; set; }

        
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }
    }
}
