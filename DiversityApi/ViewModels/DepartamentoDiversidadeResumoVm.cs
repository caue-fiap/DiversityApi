namespace DiversityApi.ViewModels
{
    public class DepartamentoDiversidadeResumoVm
    {
        public int IdDepto { get; set; }
        public string NomeDepto { get; set; } = string.Empty;

        public int TotalFuncionarios { get; set; }
        public int TotalPcd { get; set; }
        public double PercentualPcd { get; set; }
    }
}
