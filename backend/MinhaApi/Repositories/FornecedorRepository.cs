using MinhaApi.Models;
using MySqlConnector;
namespace MinhaApi.Repositories;

public class FornecedorRepository
 : IFornecedorRepository
{
    private readonly string _connectionString;

    // Fornecedor + endereço (LEFT JOIN: o endereço é opcional).
    private static readonly string SelectBase = $@"
        SELECT f.id_fornecedor, f.id_produto, f.nome, f.cnpj, f.data_cadastro, f.email,
               f.telefone, f.ativo, f.id_endereco,
               {EnderecoRepository.ColunasJoin}
        FROM fornecedores f
        LEFT JOIN enderecos e ON e.id_endereco = f.id_endereco";

    public FornecedorRepository(IConfiguration config) => _connectionString = config.GetConnectionString("DefaultConnection")!;


    public IEnumerable<Fornecedores> GetAll()
    {
        var lista = new List<Fornecedores>();

        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        string sql = SelectBase;

        using var cmd = new MySqlCommand(sql, conn);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(Ler(reader));
        }
        return lista;
    }

    public Fornecedores? GetById(int id)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        string sql = SelectBase + " WHERE f.id_fornecedor = @id";

        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();

        return reader.Read() ? Ler(reader) : null;
    }

    public void Add(Fornecedores f)
    {
        using var conn = new MySqlConnection(_connectionString);

        conn.Open();

        string sql = @"INSERT INTO fornecedores
                (id_produto, nome, cnpj, email, telefone, ativo, id_endereco)
                        VALUES
                (@Id_produto, @Nome, @Cnpj, @Email, @Telefone, @Ativo, @Id_endereco);
                SELECT LAST_INSERT_ID();";
        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@Id_produto", (object?)f.Id_produto ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Nome", f.Nome);
        cmd.Parameters.AddWithValue("@Cnpj", f.Cnpj);
        cmd.Parameters.AddWithValue("@Email", f.Email);
        cmd.Parameters.AddWithValue("@Telefone", f.Telefone);
        cmd.Parameters.AddWithValue("@Ativo", f.Ativo);
        cmd.Parameters.AddWithValue("@Id_endereco", (object?)f.Id_endereco ?? DBNull.Value);

        var idGerado = cmd.ExecuteScalar();
        f.Id_fornecedor = Convert.ToInt32(idGerado);
    }
    public void Update(Fornecedores f)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        string sql = @"UPDATE fornecedores
               SET nome = @Nome, email = @Email, telefone = @Telefone, cnpj = @Cnpj, ativo = @Ativo,
                   id_endereco = @Id_endereco
                   WHERE id_fornecedor = @Id_fornecedor";
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Nome", f.Nome);
        cmd.Parameters.AddWithValue("@Cnpj", f.Cnpj);
        cmd.Parameters.AddWithValue("@Email", f.Email);
        cmd.Parameters.AddWithValue("@Telefone", f.Telefone);
        cmd.Parameters.AddWithValue("@Ativo", f.Ativo);
        cmd.Parameters.AddWithValue("@Id_endereco", (object?)f.Id_endereco ?? DBNull.Value);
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

    private static Fornecedores Ler(MySqlDataReader reader) => new()
    {
        Id_fornecedor = reader.GetInt32("id_fornecedor"),
        Id_produto = reader.IsDBNull(reader.GetOrdinal("id_produto")) ? null : reader.GetInt32("id_produto"),
        Nome = reader.GetString("nome"),
        Data_cadastro = DateOnly.FromDateTime(reader.GetDateTime("data_cadastro")),
        Cnpj = reader.GetString("cnpj"),
        Email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString("email"),
        Telefone = reader.IsDBNull(reader.GetOrdinal("telefone")) ? null : reader.GetString("telefone"),
        Ativo = reader.GetBoolean("ativo"),
        Id_endereco = reader.IsDBNull(reader.GetOrdinal("id_endereco")) ? null : reader.GetInt32("id_endereco"),
        Endereco = EnderecoRepository.LerDoJoin(reader)
    };
}
