using System.ComponentModel.DataAnnotations;

namespace RealSimulation4.ViewModels.Account
{
    public class LoginVM
    {
        [MaxLength(30, ErrorMessage = "Uzundu")]
        public string UserNameOrEmail { get; set; }

        [DataType(DataType.Password)]
        public string Password { get; set; }

        public bool IsPeristent { get; set; }
    }
}
