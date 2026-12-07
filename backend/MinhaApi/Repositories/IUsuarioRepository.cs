public interface IUsuarioRepository
{
    Usuario? BuscarPorEmail(string email);

    void SalvarCodigo(int id, string hash, DateTime expira);

    void AddTentativa(int id);

    void LimparCodigo(int id);
}