using Microsoft.AspNetCore.Http;

namespace MinhaApi.Services;

public sealed class LocalImageStorage
{
    private static readonly HashSet<string> ExtensoesPermitidas = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png"
    };

    private const long LimiteBytes = 2 * 1024 * 1024;
    private readonly string _diretorio;

    public LocalImageStorage(IWebHostEnvironment ambiente)
    {
        var raiz = ambiente.WebRootPath ?? Path.Combine(ambiente.ContentRootPath, "wwwroot");
        _diretorio = Path.Combine(raiz, "uploads");
    }

    public async Task<string?> SalvarAsync(IFormFile? arquivo, CancellationToken cancellationToken)
    {
        if (arquivo == null || arquivo.Length == 0) return null;
        if (arquivo.Length > LimiteBytes) throw new ArgumentException("A imagem deve ter no máximo 2 MB.");

        var extensao = Path.GetExtension(arquivo.FileName);
        if (!ExtensoesPermitidas.Contains(extensao) || arquivo.ContentType is not ("image/jpeg" or "image/png"))
            throw new ArgumentException("Envie uma imagem JPG ou PNG.");

        Directory.CreateDirectory(_diretorio);
        var nome = $"{Guid.NewGuid():N}{extensao.ToLowerInvariant()}";
        var destino = Path.Combine(_diretorio, nome);
        await using var stream = File.Create(destino);
        await arquivo.CopyToAsync(stream, cancellationToken);
        return $"/uploads/{nome}";
    }
}
