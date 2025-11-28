namespace DiversityApi.Domain
{
    public class LogAuditoriaDiversidade
    {
        public int IdLog { get; set; }
        public string Evento { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public DateTime DataHora { get; set; }
        public string UsuarioDb { get; set; } = string.Empty;
    }
}
