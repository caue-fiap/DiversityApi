namespace DiversityApi.Domain
{
    public class Departamento
    {
        public int IdDepto { get; set; }
        public string NomeDepto { get; set; } = string.Empty;

        public ICollection<Funcionario> Funcionarios { get; set; } = new List<Funcionario>();
    }
}
