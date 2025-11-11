using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthApp.Models
{
    [Table("account")]
    public class Account
    {
        [Key]
        public int id { get; set; }
        [Required]
        [DataType(DataType.Text)]
        public string fullname { get; set; }
        [Required]
        [DataType(DataType.Text)]
        public string username { get; set; }
        [Required]
        [DataType(DataType.Text)]
        public string password { get; set; }

    }
}
