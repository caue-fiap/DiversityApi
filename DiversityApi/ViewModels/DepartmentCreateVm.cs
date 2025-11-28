using System.ComponentModel.DataAnnotations;

namespace DiversityApi.ViewModels
{
    public class DepartmentCreateVm
    {
        [Required]
        public int IdDepto { get; set; }

        [Required]
        [MaxLength(100)]
        public string NomeDepto { get; set; } = string.Empty;
    }
}
