using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthApp.Models
{
    [Table("categories")]
    public class Category
    {
        [Key]
        public int id { get; set; }
        [Required]
        [DataType(DataType.Text)]
        public string name { get; set; }
    }
}
