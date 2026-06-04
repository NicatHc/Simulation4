using System.ComponentModel.DataAnnotations;

namespace RealSimulation4.ViewModels.Game
{
    public class CreateVM
    {
        [Required(ErrorMessage = "Title is required.")]
        [MinLength(1, ErrorMessage = "cox qisadi")]
        [MaxLength(255, ErrorMessage = "cox uzundu")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Title is required.")]
        [MinLength(1, ErrorMessage = "cox qisadi")]
        [MaxLength(255, ErrorMessage = "cox uzundu")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Title is required.")]
        public int Price { get; set; }
        public int? OldPrice { get; set; }
        public IFormFile Photo { get; set; }
    }
}
