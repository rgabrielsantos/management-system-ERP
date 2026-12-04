using MinhaApi.Models;
using MySqlConnector;
using MinhaApi.Repositories;

    public class ClienteRepository : IClienteRepository
    {
        private readonly string _connectionString;

        // Cliente + endereço (LEFT JOIN: o endereço é opcional).
        private static readonly string SelectBase = $@"
            SELECT c.Id, c.Nome, c.Email, c.Cpf, c.Ativo, c.id_endereco,
                   {EnderecoRepository.ColunasJoin}
            FROM cliente c
            LEFT JOIN enderecos e ON e.id_endereco = c.id_endereco";

        public ClienteRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection")!;
        }

        public IEnumerable<Cliente> GetAll()
        {
            var lista = new List<Cliente>();

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var cmd = new MySqlCommand(SelectBase, conn);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(Ler(reader));
            }
            return lista;
        }

        public Cliente? GetById(int id)
        {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

            string sql = SelectBase + " WHERE c.Id = @Id";

            using var cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Id", id);

            using var reader = cmd.ExecuteReader();

            return reader.Read() ? Ler(reader) : null;
        }

        public void Add(Cliente c)
        {
            using var conn = new MySqlConnection(_connectionString);

            conn.Open();

            string sql = @"INSERT INTO
                        cliente(Nome,Email,Cpf,Ativo,id_endereco)
                        VALUES
                        (@Nome,@Email,@Cpf,@Ativo,@IdEndereco);
                        SELECT LAST_INSERT_ID();";
            using var cmd = new MySqlCommand(sql,conn);

            cmd.Parameters.AddWithValue("@Nome", c.Nome);
            cmd.Parameters.AddWithValue("@Email", c.Email);
            cmd.Parameters.AddWithValue("@Cpf", c.Cpf);
            cmd.Parameters.AddWithValue("@Ativo", c.Ativo);
            cmd.Parameters.AddWithValue("@IdEndereco", (object?)c.EnderecoId ?? DBNull.Value);

            var idGerado = cmd.ExecuteScalar();
            c.Id = Convert.ToInt32(idGerado);
        }
        public void Update(Cliente c)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = @"UPDATE cliente
                   SET Nome = @Nome,Email = @Email,Cpf = @Cpf, Ativo = @Ativo, id_endereco = @IdEndereco
                   WHERE id = @Id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", c.Id);
            cmd.Parameters.AddWithValue("@Nome", c.Nome);
            cmd.Parameters.AddWithValue("@Email", c.Email);
            cmd.Parameters.AddWithValue("@Cpf", c.Cpf);
            cmd.Parameters.AddWithValue("@Ativo", c.Ativo);
            cmd.Parameters.AddWithValue("@IdEndereco", (object?)c.EnderecoId ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }
        public void Delete(int id)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

        string sql = @"Update cliente
            set ativo = false
            WHERE id = @Id";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }

        private static Cliente Ler(MySqlDataReader reader) => new()
        {
            Id = reader.GetInt32("Id"),
            Nome = reader.GetString("Nome"),
            Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString("Email"),
            Cpf = reader.GetString("Cpf"),
            Ativo = reader.GetBoolean("Ativo"),
            EnderecoId = reader.IsDBNull(reader.GetOrdinal("id_endereco")) ? null : reader.GetInt32("id_endereco"),
            Endereco = EnderecoRepository.LerDoJoin(reader)
        };
    }
