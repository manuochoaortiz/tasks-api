using System.ComponentModel.DataAnnotations;

namespace tasks.api.Models
{
    public class TodoItem
    {
        public int Id { get; set; }

        [Required]
        [MinLength(1)]
        public string Title { get; set; } = string.Empty;
        public bool Completed { get; set; }
    }
}
