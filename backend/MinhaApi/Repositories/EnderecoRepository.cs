using MinhaApi.Models;
using MySqlConnector;

namespace MinhaApi.Repositories;

public class EnderecoRepository : IEnderecoRepository
{
    /// <summary>
    /// Colunas para um LEFT JOIN com a tabela enderecos (alias "e"), usadas por
    /// clientes e fornecedores. Os apelidos evitam conflito com colunas do dono.
    /// </summary>
    public const string ColunasJoin = @"
        e.id_endereco AS end_id, e.cep AS end_cep, e.logradouro AS end_logradouro,
        e.numero AS end_numero, e.complemento AS end_complemento, e.bairro AS end_bairro,
        e.cidade AS end_cidade, e.uf AS end_uf";

    private readonly string _connectionString;

    public EnderecoRepository(IConfiguration config)
        => _connectionString = config.GetConnectionString("DefaultConnection")!;

    /// <summary>Lê o endereço de uma linha que usou <see cref="ColunasJoin"/>; null se não houver.</summary>
    public static Endereco? LerDoJoin(MySqlDataReader reader)
    {
        if (reader.IsDBNull(reader.GetOrdinal("end_id"))) return null;

        return new Endereco
        {
            Id = reader.GetInt32("end_id"),
            Cep = reader.GetString("end_cep"),
            Logradouro = reader.GetString("end_logradouro"),
            Numero = reader.GetString("end_numero"),
            Complemento = reader.IsDBNull(reader.GetOrdinal("end_complemento")) ? null : reader.GetString("end_complemento"),
            Bairro = reader.GetString("end_bairro"),
            Cidade = reader.GetString("end_cidade"),
            Uf = reader.GetString("end_uf")
        };
    }

    public Endereco? GetById(int id)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        string sql = $@"
            SELECT {ColunasJoin}
            FROM enderecos e
            WHERE e.id_endereco = @Id";

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? LerDoJoin(reader) : null;
    }

    public void Add(Endereco e)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        string sql = @"INSERT INTO enderecos
                (cep, logradouro, numero, complemento, bairro, cidade, uf)
            VALUES
                (@Cep, @Logradouro, @Numero, @Complemento, @Bairro, @Cidade, @Uf);
            SELECT LAST_INSERT_ID();";

        using var cmd = new MySqlCommand(sql, conn);
        AdicionarParametros(cmd, e);

        e.Id = Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Update(Endereco e)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        string sql = @"UPDATE enderecos
            SET cep = @Cep, logradouro = @Logradouro, numero = @Numero,
                complemento = @Complemento, bairro = @Bairro, cidade = @Cidade, uf = @Uf
            WHERE id_endereco = @Id";

        using var cmd = new MySqlCommand(sql, conn);
        AdicionarParametros(cmd, e);
        cmd.Parameters.AddWithValue("@Id", e.Id);
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        using var cmd = new MySqlCommand("DELETE FROM enderecos WHERE id_endereco = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }

    private static void AdicionarParametros(MySqlCommand cmd, Endereco e)
    {
        cmd.Parameters.AddWithValue("@Cep", e.Cep);
        cmd.Parameters.AddWithValue("@Logradouro", e.Logradouro);
        cmd.Parameters.AddWithValue("@Numero", e.Numero);
        cmd.Parameters.AddWithValue("@Complemento", (object?)e.Complemento ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Bairro", e.Bairro);
        cmd.Parameters.AddWithValue("@Cidade", e.Cidade);
        cmd.Parameters.AddWithValue("@Uf", e.Uf);
    }
}
