namespace DiversityApi.Domain
{
    public class Funcionario
    {
        public int IdFunc { get; set; }
        public string NomeCompleto { get; set; } = string.Empty;
        public string Cargo { get; set; } = string.Empty;
        public string Genero { get; set; } = string.Empty;
        public string Etnia { get; set; } = string.Empty;
        public bool Pcd { get; set; }  

        public int? IdDepto { get; set; }
        public Departamento? Departamento { get; set; }
    }
}
