using MinhaApi.Models;
using MySqlConnector;
namespace MinhaApi.Repositories;

public class DepartamentoRepository
: IDepartamentoRepository
{

    private readonly string _connectionString;

    public DepartamentoRepository(IConfiguration config) => _connectionString = config.GetConnectionString("DefaultConnection")!;

    public IEnumerable<Departamento> GetAll()
    {
        var lista = new List<Departamento>();

        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        string sql = @"
            SELECT id_departamento, id_funcionario, nome, descricao, status
            FROM departamento
            ";

        using var cmd = new MySqlCommand(sql, conn);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new Departamento
            {
                Id_departamento = reader.GetInt32("id_departamento"),
                Id_funcionario = reader.GetInt32("id_funcionario"),
                Nome = reader.GetString("nome"),
                Descricao = reader.IsDBNull(reader.GetOrdinal("descricao")) ? null : reader.GetString("descricao"),
                Status = reader.GetBoolean("status")

            });
        }
        return lista;
    }
    public Departamento? GetById(int id)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        string sql = @"
            SELECT id_departamento, id_funcionario, nome, descricao, status
            FROM departamento
            WHERE id_departamento = @Id;
            ";
        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("Id", id);

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new Departamento
            {
                Id_departamento = reader.GetInt32("id_departamento"),
                Id_funcionario = reader.GetInt32("id_funcionario"),
                Nome = reader.GetString("nome"),
                Descricao = reader.IsDBNull(reader.GetOrdinal("descricao")) ? null : reader.GetString("descricao"),
                Status = reader.GetBoolean("status")
            };
        }
        return null;
    }

    public void Add(Departamento d)
    {
        using var conn = new MySqlConnection(_connectionString);

        conn.Open();

        string sql = @"INSERT INTO
                departamento(id_funcionario, nome, descricao, status)
                        VALUES
                (@Id_funcionario, @Nome, @Descricao, @Status);
                SELECT LAST_INSERT_ID();";
        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@Id_funcionario", d.Id_funcionario);
        cmd.Parameters.AddWithValue("@Nome", d.Nome);
        cmd.Parameters.AddWithValue("@Descricao", (object?)d.Descricao ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Status", d.Status);

        var idGerado = cmd.ExecuteScalar();
        d.Id_departamento = Convert.ToInt32(idGerado);
    }
    public void Update(Departamento d)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        string sql = @"UPDATE departamento
                   SET id_funcionario = @Id_funcionario, nome = @Nome, descricao = @Descricao, status = @Status
                   WHERE id_departamento = @Id";

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", d.Id_departamento);
        cmd.Parameters.AddWithValue("@Id_funcionario", d.Id_funcionario);
        cmd.Parameters.AddWithValue("@Nome", d.Nome);
        cmd.Parameters.AddWithValue("@Descricao", (object?)d.Descricao ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Status", d.Status);
        cmd.ExecuteNonQuery();
    }
    public void Delete(int id)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        string sql = @"Update departamento
            set status = false
            WHERE id_departamento = @Id";

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }
}
