using MinhaApi.Models;
using MinhaApi.Repositories;
using MySqlConnector;

public class ProdutoRepository : IProdutoRepository
{
    private readonly string _connectionString;

    public ProdutoRepository(IConfiguration config)
    {
        _connectionString =
            config.GetConnectionString("DefaultConnection")!;
    }

    public IEnumerable<Produto> GetAll()
    {
        var lista = new List<Produto>();

        using var conn = new MySqlConnection(_connectionString);

        conn.Open();

        string sql = @"
            SELECT id, id_fornecedor, nome, preco, estoque, ativo, foto_url
            FROM produtos
            ;";

        using var cmd = new MySqlCommand(sql, conn);

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            lista.Add(new Produto
            {
                Id = reader.GetInt32("id"),
                FornecedorId = reader.IsDBNull(reader.GetOrdinal("id_fornecedor")) ? null : reader.GetInt32("id_fornecedor"),
                Nome = reader.GetString("nome"),
                Preco = reader.GetDecimal("preco"),
                Estoque = reader.GetInt32("estoque"),
                Ativo = reader.GetBoolean("ativo"),
                FotoUrl = reader.IsDBNull(reader.GetOrdinal("foto_url")) ? null : reader.GetString("foto_url")
            });
        }

        return lista;
    }
    public void Add(Produto p)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        string sql = @"INSERT INTO produtos (id_fornecedor, nome, preco, estoque, ativo, foto_url)
               VALUES (@FornecedorId, @Nome, @Preco, @Estoque, @Ativo, @FotoUrl);
                   SELECT LAST_INSERT_ID();";

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@FornecedorId", (object?)p.FornecedorId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Nome", p.Nome);
        cmd.Parameters.AddWithValue("@Preco", p.Preco);
        cmd.Parameters.AddWithValue("@Estoque", p.Estoque);
        cmd.Parameters.AddWithValue("@Ativo", p.Ativo);
        cmd.Parameters.AddWithValue("@FotoUrl", (object?)p.FotoUrl ?? DBNull.Value);

        // Executa a inserção e recupera o ID gerado pelo MySQL
        var idGerado = cmd.ExecuteScalar();
        p.Id = Convert.ToInt32(idGerado);
    }
    public Produto? GetById(int id)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        string sql = @"
        SELECT id, id_fornecedor, nome, preco, estoque, ativo, foto_url
        FROM produtos
        WHERE id = @Id";

        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@Id", id);

        using var reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            return new Produto
            {
                Id = reader.GetInt32("id"),
                FornecedorId = reader.IsDBNull(reader.GetOrdinal("id_fornecedor")) ? null : reader.GetInt32("id_fornecedor"),
                Nome = reader.GetString("nome"),
                Preco = reader.GetDecimal("preco"),
                Estoque = reader.GetInt32("estoque"),
                Ativo = reader.GetBoolean("ativo"),
                FotoUrl = reader.IsDBNull(reader.GetOrdinal("foto_url")) ? null : reader.GetString("foto_url")
            };
        }

        return null;
    }
    public void Update(Produto p)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();
        string sql = @"UPDATE produtos
                   SET id_fornecedor = @FornecedorId, nome = @Nome, preco = @Preco,
                       estoque = @Estoque, ativo = @Ativo, foto_url = @FotoUrl
                   WHERE id = @Id";
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", p.Id);
        cmd.Parameters.AddWithValue("@FornecedorId", (object?)p.FornecedorId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Nome", p.Nome);
        cmd.Parameters.AddWithValue("@Preco", p.Preco);
        cmd.Parameters.AddWithValue("@Estoque", p.Estoque);
        cmd.Parameters.AddWithValue("@Ativo", p.Ativo);
        cmd.Parameters.AddWithValue("@FotoUrl", (object?)p.FotoUrl ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();
        string sql = @"UPDATE produtos
        set ativo = false
        WHERE id = @Id;";
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }
    public void UpdateEstoque(int quantidade, int id_produto)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();
        string sql = @"UPDATE produtos
                    SET estoque = estoque - @Quantidade
                    WHERE id = @Id_produto AND estoque >= @Quantidade;
                    ";
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Quantidade", quantidade);
        cmd.Parameters.AddWithValue("@Id_produto", id_produto);
        if (cmd.ExecuteNonQuery() != 1)
            throw new InvalidOperationException("O estoque mudou antes de registrar a venda. Atualize os dados e tente novamente.");

    }
}
