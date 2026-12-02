using MySqlConnector;
using MinhaApi.Models;
namespace MinhaApi.Repositories;

public class VendaRepository : IVendaRepository
{
    private readonly string _connectionString;

    public VendaRepository(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("DefaultConnection")!;


    }

    public void Add(Vendas vendas)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        string sql = @"INSERT INTO
        vendas(id_cliente, id_produto,valor_final,data_venda,quantidade)
        VALUES
        (@Id_cliente, @Id_produto, @Valor_final, @Data_venda, @Quantidade);
        SELECT LAST_INSERT_ID();
        ";

        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@Id_cliente", vendas.Id_cliente);
        cmd.Parameters.AddWithValue("@Id_produto", vendas.Id_produto);
        cmd.Parameters.AddWithValue("@Valor_final", vendas.Valor_final);
        cmd.Parameters.AddWithValue("@Data_venda", vendas.Data_venda);
        cmd.Parameters.AddWithValue("@Quantidade", vendas.Quantidade);
        var idGerado = cmd.ExecuteScalar();
        vendas.Id_venda = Convert.ToInt32(idGerado);
    }

    public bool AddComBaixaEstoque(Vendas venda)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();
        using var transacao = conn.BeginTransaction();

        using (var estoque = new MySqlCommand(
            "UPDATE produtos SET estoque = estoque - @Quantidade WHERE id = @IdProduto AND estoque >= @Quantidade",
            conn, transacao))
        {
            estoque.Parameters.AddWithValue("@Quantidade", venda.Quantidade);
            estoque.Parameters.AddWithValue("@IdProduto", venda.Id_produto);
            if (estoque.ExecuteNonQuery() != 1)
            {
                transacao.Rollback();
                return false;
            }
        }

        using (var comando = new MySqlCommand(@"
            INSERT INTO vendas(id_cliente, id_produto, valor_final, data_venda, quantidade)
            VALUES (@IdCliente, @IdProduto, @ValorFinal, @DataVenda, @Quantidade);
            SELECT LAST_INSERT_ID();", conn, transacao))
        {
            comando.Parameters.AddWithValue("@IdCliente", venda.Id_cliente);
            comando.Parameters.AddWithValue("@IdProduto", venda.Id_produto);
            comando.Parameters.AddWithValue("@ValorFinal", venda.Valor_final);
            comando.Parameters.AddWithValue("@DataVenda", venda.Data_venda);
            comando.Parameters.AddWithValue("@Quantidade", venda.Quantidade);
            venda.Id_venda = Convert.ToInt32(comando.ExecuteScalar());
        }

        transacao.Commit();
        return true;
    }

    public bool UpdateComAjusteEstoque(Vendas venda)
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();
        using var transacao = conn.BeginTransaction();

        int produtoAnterior;
        int quantidadeAnterior;
        using (var buscar = new MySqlCommand(
            "SELECT id_produto, quantidade FROM vendas WHERE id_venda = @Id FOR UPDATE",
            conn, transacao))
        {
            buscar.Parameters.AddWithValue("@Id", venda.Id_venda);
            using var reader = buscar.ExecuteReader();
            if (!reader.Read())
            {
                transacao.Rollback();
                return false;
            }
            produtoAnterior = reader.GetInt32("id_produto");
            quantidadeAnterior = reader.GetInt32("quantidade");
        }

        using (var repor = new MySqlCommand(
            "UPDATE produtos SET estoque = estoque + @Quantidade WHERE id = @IdProduto",
            conn, transacao))
        {
            repor.Parameters.AddWithValue("@Quantidade", quantidadeAnterior);
            repor.Parameters.AddWithValue("@IdProduto", produtoAnterior);
            repor.ExecuteNonQuery();
        }

        using (var baixar = new MySqlCommand(
            "UPDATE produtos SET estoque = estoque - @Quantidade WHERE id = @IdProduto AND estoque >= @Quantidade",
            conn, transacao))
        {
            baixar.Parameters.AddWithValue("@Quantidade", venda.Quantidade);
            baixar.Parameters.AddWithValue("@IdProduto", venda.Id_produto);
            if (baixar.ExecuteNonQuery() != 1)
            {
                transacao.Rollback();
                return false;
            }
        }

        using (var atualizar = new MySqlCommand(@"
            UPDATE vendas
            SET id_cliente = @IdCliente, id_produto = @IdProduto,
                quantidade = @Quantidade, valor_final = @ValorFinal
            WHERE id_venda = @Id", conn, transacao))
        {
            atualizar.Parameters.AddWithValue("@IdCliente", venda.Id_cliente);
            atualizar.Parameters.AddWithValue("@IdProduto", venda.Id_produto);
            atualizar.Parameters.AddWithValue("@Quantidade", venda.Quantidade);
            atualizar.Parameters.AddWithValue("@ValorFinal", venda.Valor_final);
            atualizar.Parameters.AddWithValue("@Id", venda.Id_venda);
            atualizar.ExecuteNonQuery();
        }

        transacao.Commit();
        return true;
    }


    public IEnumerable<Vendas> GetAll()
    {
        var lista = new List<Vendas>();

        using var conn = new MySqlConnection(_connectionString);

        conn.Open();

        string sql = @"
        SELECT id_venda, data_venda, quantidade, valor_final ,
        v.id_cliente, c.nome as cliente, id_produto, p.nome as produto
        FROM vendas v
        left JOIN cliente as c on v.id_cliente = c.Id
        left JOIN produtos as p on v.id_produto = p.id
        ;";

        using var cmd = new MySqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            lista.Add(new Vendas
            {

                Id_venda = reader.GetInt32("id_venda"),
                Data_venda = reader.GetDateTime("data_venda"),
                Quantidade = reader.GetInt32("quantidade"),
                Valor_final = reader.GetDecimal("valor_final"),
                Id_cliente = reader.GetInt32("id_cliente"),
                nomeCliente = reader.GetString("cliente"),
                Id_produto = reader.GetInt32("id_produto"),
                nomeProduto = reader.GetString("produto")
            });
        }

        return lista;
    }

    public Vendas? GetById(int id)
    {

        using var conn = new MySqlConnection(_connectionString);

        conn.Open();

        string sql = @"
        SELECT id_venda, data_venda, quantidade, valor_final ,
        v.id_cliente, c.nome as cliente, id_produto, p.nome as produto
        FROM vendas v
        left JOIN cliente as c on v.id_cliente = c.Id
        left JOIN produtos as p on v.id_produto = p.id
        WHERE id_venda = @Id_venda;
        ";

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id_venda", id);
        using var reader = cmd.ExecuteReader();


        if (reader.Read())
        {
            return new Vendas
            {
                Id_venda = reader.GetInt32("id_venda"),
                Data_venda = reader.GetDateTime("data_venda"),
                Quantidade = reader.GetInt32("quantidade"),
                Valor_final = reader.GetDecimal("valor_final"),
                Id_cliente = reader.GetInt32("id_cliente"),
                nomeCliente = reader.GetString("cliente"),
                Id_produto = reader.GetInt32("id_produto"),
                nomeProduto = reader.GetString("produto")
            };

        }
        return null;
    }
}
