using MySqlConnector;
public class UsuarioRepository : IUsuarioRepository
{
    private readonly string _cs;


    public UsuarioRepository(IConfiguration config)
        => _cs = config.GetConnectionString("DefaultConnection")!;


    public Usuario? BuscarPorEmail(string email)
    {
        using var conn = new MySqlConnection(_cs);
        conn.Open();


        using var cmd = new MySqlCommand(
            "SELECT * FROM usuarios WHERE email = @Email AND ativo = 1",
            conn);
        cmd.Parameters.AddWithValue("@Email", email);


        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;


        return new Usuario
        {
            Id = r.GetInt32("id"),
            Nome = r.GetString("nome"),
            Email = r.GetString("email"),
            SenhaHash = r.GetString("senha_hash"),
            Ativo = r.GetBoolean("ativo"),
            CodigoHash = r.IsDBNull(r.GetOrdinal("codigo_2fa_hash")) ? null : r.GetString("codigo_2fa_hash"),
            CodigoExpira = r.IsDBNull(r.GetOrdinal("codigo_2fa_expira")) ? null : r.GetDateTime("codigo_2fa_expira"),
            CodigoTentativas = r.GetInt32("codigo_2fa_tentativas")
        };
    }


    public void SalvarCodigo(int id, string hash, DateTime expira)
    {
        using var conn = new MySqlConnection(_cs);
        conn.Open();


        using var cmd = new MySqlCommand(
            @"UPDATE usuarios
              SET codigo_2fa_hash = @Hash, codigo_2fa_expira = @Expira, codigo_2fa_tentativas = 0
              WHERE id = @Id", conn);
        cmd.Parameters.AddWithValue("@Hash", hash);
        cmd.Parameters.AddWithValue("@Expira", expira);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }


    public void AddTentativa(int id)
    {
        using var conn = new MySqlConnection(_cs);
        conn.Open();


        using var cmd = new MySqlCommand(
            "UPDATE usuarios SET codigo_2fa_tentativas = codigo_2fa_tentativas + 1 WHERE id = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }


    public void LimparCodigo(int id)
    {
        using var conn = new MySqlConnection(_cs);
        conn.Open();


        using var cmd = new MySqlCommand(
            @"UPDATE usuarios
              SET codigo_2fa_hash = NULL, codigo_2fa_expira = NULL, codigo_2fa_tentativas = 0
              WHERE id = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }
}