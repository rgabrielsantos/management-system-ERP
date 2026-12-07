public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;


    // Campos do 2FA
    public string? CodigoHash { get; set; }
    public DateTime? CodigoExpira { get; set; }
    public int CodigoTentativas { get; set; }
}
