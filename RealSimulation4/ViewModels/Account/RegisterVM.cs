using System.ComponentModel.DataAnnotations;

namespace RealSimulation4.ViewModels.Account
{
    public class RegisterVM
    {
        public string Name { get; set; }
        public string SurName { get; set; }

        [MinLength(3, ErrorMessage = "Qisadir")]
        [MaxLength(20, ErrorMessage = "Uzundur")]
        public string UserName { get; set; }
        [MinLength(3, ErrorMessage = "Qisadir")]
        [MaxLength(40, ErrorMessage = "Uzundur")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [MinLength(3, ErrorMessage = "Qisadir")]
        [MaxLength(40, ErrorMessage = "Uzundur")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
    }
}
