using System.ComponentModel.DataAnnotations;

namespace MeuTodo.ViewModels
{
    public class CreateToDoViewModel
    {
        [Required]
        public string? Title { get; set; } 
    }
}
