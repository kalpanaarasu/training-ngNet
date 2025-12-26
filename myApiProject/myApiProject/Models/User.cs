using System.ComponentModel.DataAnnotations;

namespace myApiProject.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        [Required]       
        public string EmailId { get; set; }
        [Required]
         
        public string Password { get; set; }
        [Required]
       
        public string FullName { get; set; }
        [Required]
        public string MobileNo { get; set; }

      
    }
}
