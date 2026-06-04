
using RealSimulation4.Models;
using System.ComponentModel.DataAnnotations;

namespace RealSimulation4.Models
{
    public class Game : BaseEntity
    {
        [Required(ErrorMessage = "Title is required.")]
        [MinLength(1, ErrorMessage ="cox qisadi")]
        [MaxLength(255, ErrorMessage ="cox uzundu")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Title is required.")]
        [MinLength(1, ErrorMessage = "cox qisadi")]
        [MaxLength(255, ErrorMessage = "cox uzundu")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Title is required.")]
        public int Price { get; set; }
        public int? OldPrice { get; set; }
        [Required(ErrorMessage = "Title is required.")]
        public string Image {  get; set; }
    }
}
