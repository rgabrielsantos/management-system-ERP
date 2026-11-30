namespace MinhaApi.Services;

public class EmailSettings
{
    public bool Ativo { get; set; } = false;
    public string Host { get; set; } = string.Empty;
    public int Porta { get; set; } = 587;
    public string Usuario { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
    public string Remetente { get; set; } = string.Empty;
    public string NomeRemetente { get; set; } = "Sistema de Gestão";
}