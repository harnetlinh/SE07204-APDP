using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthApp.Models
{
    [Table("tasks")]
    public class TaskJob
    {
        [Key]
        public int id { get; set; }
        [Required]
        [DataType(DataType.Text)]
        public string name { get; set; }
        [Required]
        public int category_id { get; set; }
        [Required]
        [DataType(DataType.Text)]
        public string description { get; set; }
        [Required]
        public int user_id { get; set; }
    }
}
