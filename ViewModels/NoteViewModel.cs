using System.ComponentModel.DataAnnotations;

namespace Task9.ViewModels
{
    public class NoteViewModel
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Content { get; set; } = string.Empty;
    }
}