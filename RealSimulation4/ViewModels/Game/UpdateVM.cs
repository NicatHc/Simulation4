using System.ComponentModel.DataAnnotations;

namespace RealSimulation4.ViewModels.Game
{
    public class UpdateVM
    {
        [Required(ErrorMessage = "Title is required.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Title is required.")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Title is required.")]
        public int Price { get; set; }
        public int? OldPrice { get; set; }
        public IFormFile? Photo { get; set; }

        public string? Image {  get; set; }
    }
}
