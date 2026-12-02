using MinhaApi.Models;
using MySqlConnector;
namespace MinhaApi.Repositories;

public class FornecedorRepository
 : IFornecedorRepository
{
    private readonly string _connectionString;

    public FornecedorRepository(IConfiguration config) => _connectionString = config.GetConnectionString("DefaultConnection")!;


    public IEnumerable<Fornecedores> GetAll()
    {
        var lista = new List<Fornecedores>();

        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        string sql = @"
            SELECT id_fornecedor,id_produto, nome, cnpj, data_cadastro, email, telefone, ativo
            FROM fornecedores;
            ";

        using var cmd = new MySqlCommand(sql, conn);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new Fornecedores
            {
                Id_fornecedor = reader.GetInt32("id_fornecedor"),
                Id_produto = reader.IsDBNull(reader.GetOrdinal("id_produto")) ? null : reader.GetInt32("id_produto"),
                Nome = reader.GetString("nome"),
                Data_cadastro = DateOnly.FromDateTime(reader.GetDateTime("data_cadastro")),
                Cnpj = reader.GetString("cnpj"),
                Email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString("email"),
                Telefone = reader.IsDBNull(reader.GetOrdinal("telefone")) ? null : reader.GetString("telefone"),
                Ativo = reader.GetBoolean("ativo")
            });
        }
        return lista;
    }

    public Fornecedores? GetById(int id)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        string sql = @"
            SELECT id_fornecedor, id_produto, nome, cnpj, data_cadastro, email, telefone, ativo
            FROM fornecedores
            WHERE id_fornecedor = @id";

        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            return new Fornecedores
            {
                Id_fornecedor = reader.GetInt32("id_fornecedor"),
                Id_produto = reader.IsDBNull(reader.GetOrdinal("id_produto")) ? null : reader.GetInt32("id_produto"),
                Nome = reader.GetString("nome"),
                Data_cadastro = DateOnly.FromDateTime(reader.GetDateTime("data_cadastro")),
                Cnpj = reader.GetString("cnpj"),
                Email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString("email"),
                Telefone = reader.IsDBNull(reader.GetOrdinal("telefone")) ? null : reader.GetString("telefone"),
                Ativo = reader.GetBoolean("ativo")
            };
        }

        return null;
    }

    public void Add(Fornecedores f)
    {
        using var conn = new MySqlConnection(_connectionString);

        conn.Open();

        string sql = @"INSERT INTO fornecedores
                (id_produto, nome, cnpj, email, telefone, ativo)
                        VALUES
                (@Id_produto, @Nome, @Cnpj, @Email, @Telefone, @Ativo);
                SELECT LAST_INSERT_ID();";
        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@Id_produto", (object?)f.Id_produto ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Nome", f.Nome);
        cmd.Parameters.AddWithValue("@Cnpj", f.Cnpj);
        cmd.Parameters.AddWithValue("@Email", f.Email);
        cmd.Parameters.AddWithValue("@Telefone", f.Telefone);
        cmd.Parameters.AddWithValue("@Ativo", f.Ativo);

        var idGerado = cmd.ExecuteScalar();
        f.Id_fornecedor = Convert.ToInt32(idGerado);
    }
    public void Update(Fornecedores f)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        string sql = @"UPDATE fornecedores
               SET nome = @Nome, email = @Email, telefone = @Telefone, cnpj = @Cnpj, ativo = @Ativo
                   WHERE id_fornecedor = @Id_fornecedor";
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Nome", f.Nome);
        cmd.Parameters.AddWithValue("@Cnpj", f.Cnpj);
        cmd.Parameters.AddWithValue("@Email", f.Email);
        cmd.Parameters.AddWithValue("@Telefone", f.Telefone);
        cmd.Parameters.AddWithValue("@Ativo", f.Ativo);
        cmd.Parameters.AddWithValue("@Id_fornecedor", f.Id_fornecedor);
        cmd.ExecuteNonQuery();
    }
    public void Delete(int id)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        string sql = @"Update fornecedores
            set ativo = false
            WHERE id_fornecedor = @Id_fornecedor";

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id_fornecedor", id);
        cmd.ExecuteNonQuery();
    }
}
