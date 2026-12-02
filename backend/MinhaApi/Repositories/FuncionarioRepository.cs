using MinhaApi.Models;
using MySqlConnector;
namespace MinhaApi.Repositories;

public class FuncionarioRepository
: IFuncionarioRepository
{

    private readonly string _connectionString;

    public FuncionarioRepository(IConfiguration config) => _connectionString = config.GetConnectionString("DefaultConnection")!;

    public IEnumerable<Funcionario> GetAll()
    {
        var lista = new List<Funcionario>();

        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        string sql = @"
            SELECT id_funcionario, nome, data_inicio, ativo, foto_url
            FROM funcionario;
            ";

        using var cmd = new MySqlCommand(sql, conn);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new Funcionario
            {
                Id_funcionario = reader.GetInt32("id_funcionario"),
                Nome = reader.GetString("nome"),
                Data_inicio = reader.GetDateOnly("data_inicio"),
                Ativo = reader.GetBoolean("ativo"),
                FotoUrl = reader.IsDBNull(reader.GetOrdinal("foto_url")) ? null : reader.GetString("foto_url")

            });
        }
        return lista;
    }
    public Funcionario? GetById(int id)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        string sql = @"
            SELECT id_funcionario, nome, data_inicio, ativo, foto_url
            FROM funcionario
            WHERE id_funcionario = @Id;
            ";
        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("Id", id);

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new Funcionario
            {
                Id_funcionario = reader.GetInt32("id_funcionario"),
                Nome = reader.GetString("nome"),
                Data_inicio = reader.GetDateOnly("data_inicio"),
                Ativo = reader.GetBoolean("ativo"),
                FotoUrl = reader.IsDBNull(reader.GetOrdinal("foto_url")) ? null : reader.GetString("foto_url")
            };
        }
        return null;
    }

    public void Add(Funcionario f)
    {
        using var conn = new MySqlConnection(_connectionString);

        conn.Open();

        string sql = @"INSERT INTO
                        funcionario(nome,data_inicio,ativo,foto_url)
                        VALUES
                        (@Nome,@Data_inicio,@Ativo,@FotoUrl);
                        SELECT LAST_INSERT_ID();";
        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@Nome", f.Nome);
        cmd.Parameters.AddWithValue("@Data_inicio", f.Data_inicio);
        cmd.Parameters.AddWithValue("@Ativo", f.Ativo);
        cmd.Parameters.AddWithValue("@FotoUrl", (object?)f.FotoUrl ?? DBNull.Value);

        var idGerado = cmd.ExecuteScalar();
        f.Id_funcionario = Convert.ToInt32(idGerado);
    }
    public void Update(Funcionario f)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        string sql = @"UPDATE funcionario
                   SET nome = @Nome,data_inicio = @Data_inicio, ativo = @Ativo, foto_url = @FotoUrl
                   WHERE id_funcionario = @Id";

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", f.Id_funcionario);
        cmd.Parameters.AddWithValue("@Nome", f.Nome);
        cmd.Parameters.AddWithValue("@Data_inicio", f.Data_inicio);
        cmd.Parameters.AddWithValue("@Ativo", f.Ativo);
        cmd.Parameters.AddWithValue("@FotoUrl", (object?)f.FotoUrl ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }
    public void Delete(int id)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        string sql = @"Update funcionario
            set ativo = false
            WHERE id_funcionario = @Id";

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }
}
