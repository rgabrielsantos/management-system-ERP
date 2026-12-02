using MySqlConnector;

namespace MinhaApi.Services;

public static class BootstrapUsuario
{
    public static async Task ExecutarAsync(string connectionString)
    {
        await using var conexao = new MySqlConnection(connectionString);
        await conexao.OpenAsync();
        await using var trava = new MySqlCommand("SELECT GET_LOCK('erp_bootstrap_usuario', 10)", conexao);
        if (Convert.ToInt32(await trava.ExecuteScalarAsync()) != 1)
            throw new InvalidOperationException("Não foi possível obter o bloqueio para configurar o primeiro usuário.");

        try
        {
            await using var contagem = new MySqlCommand("SELECT COUNT(*) FROM usuarios", conexao);
            if (Convert.ToInt32(await contagem.ExecuteScalarAsync()) > 0)
            {
                Console.WriteLine("Já existe usuário cadastrado. Nenhuma alteração foi feita.");
                return;
            }

            Console.Write("Nome do administrador: ");
            var nome = Console.ReadLine()?.Trim();
            Console.Write("E-mail: ");
            var email = Console.ReadLine()?.Trim();
            var senha = LerSenha();
            if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(email) || senha.Length < 12)
                throw new InvalidOperationException("Informe nome, e-mail e uma senha com pelo menos 12 caracteres.");

            var hash = BCrypt.Net.BCrypt.HashPassword(senha);
            await using var inserir = new MySqlCommand(
                "INSERT INTO usuarios (nome, email, senha_hash, ativo) VALUES (@Nome, @Email, @Hash, 1)", conexao);
            inserir.Parameters.AddWithValue("@Nome", nome);
            inserir.Parameters.AddWithValue("@Email", email);
            inserir.Parameters.AddWithValue("@Hash", hash);
            await inserir.ExecuteNonQueryAsync();
            Console.WriteLine("Primeiro usuário criado. Inicie a API normalmente para entrar.");
        }
        finally
        {
            await using var liberar = new MySqlCommand("SELECT RELEASE_LOCK('erp_bootstrap_usuario')", conexao);
            await liberar.ExecuteScalarAsync();
        }
    }

    private static string LerSenha()
    {
        Console.Write("Senha (mínimo 12 caracteres): ");
        var senha = new System.Text.StringBuilder();
        while (true)
        {
            var tecla = Console.ReadKey(intercept: true);
            if (tecla.Key == ConsoleKey.Enter) break;
            if (tecla.Key == ConsoleKey.Backspace)
            {
                if (senha.Length > 0) senha.Length--;
                continue;
            }
            if (!char.IsControl(tecla.KeyChar)) senha.Append(tecla.KeyChar);
        }
        Console.WriteLine();
        return senha.ToString();
    }
}
