using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SchoolManagementApp.Models
{
    [Table("tblUser")] 
    public class User
    {
        [Key] 
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] 
        public int UserID { get; set; }

        [Required] 
        [StringLength(50)] 
        public string Username { get; set; }

        [Required]
        [StringLength(100)] 
        [DataType(DataType.Password)] 
        public string Password { get; set; }

        [Required]
        [StringLength(100)]
        [EmailAddress] 
        public string Email { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)] 
        public DateTime CreatedDate { get; set; }
    }
}
