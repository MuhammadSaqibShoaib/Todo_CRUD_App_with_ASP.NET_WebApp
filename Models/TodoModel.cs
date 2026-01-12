
using System.ComponentModel.DataAnnotations;

namespace CRUDAppUsingASPWebAPI.Models
{
    public class TodoModel
    {
        [Required]
        public int id { get; set; }
        [Required]
        public string title { get; set; }
        [Required]
        public bool isCompleted { get; set; }
    }
}
