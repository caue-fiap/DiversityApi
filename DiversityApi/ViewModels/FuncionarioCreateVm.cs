using System.ComponentModel.DataAnnotations;

namespace DiversityApi.ViewModels
{
    public class FuncionarioCreateVm
    {
        [Required]
        public int IdFunc { get; set; }  

        [Required]
        [MaxLength(200)]
        public string NomeCompleto { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Cargo { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Genero { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Etnia { get; set; } = string.Empty;

        [Required]
        public bool Pcd { get; set; }

        public int? IdDepto { get; set; }  
    }
}

