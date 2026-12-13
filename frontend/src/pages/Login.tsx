import { useState, type FormEvent } from 'react';
import { Navigate, useNavigate } from 'react-router-dom';
import { login, verificarCodigo } from '../api/auth';
import { lerSessao, salvarSessao } from '../api/sessao';
import loja from '../assets/loja.svg';

export default function Login() {
  const navigate = useNavigate();
  const [email, setEmail] = useState('');
  const [senha, setSenha] = useState('');
  const [codigo, setCodigo] = useState('');
  const [etapaCodigo, setEtapaCodigo] = useState(false);
  const [mostrar, setMostrar] = useState(false);
  const [lembrar, setLembrar] = useState(false);
  const [erro, setErro] = useState('');
  const [carregando, setCarregando] = useState(false);

  if (lerSessao()) return <Navigate to="/" replace />;

  function entrarNoSistema(sessao: { token: string; nome: string }) {
    salvarSessao(sessao, lembrar);
    navigate('/', { replace: true });
  }

  async function entrar(e: FormEvent) {
    e.preventDefault();
    setErro('');
    setCarregando(true);
    try {
      if (etapaCodigo) {
        entrarNoSistema(await verificarCodigo(email.trim(), codigo.trim()));
        return;
      }
      const resultado = await login(email.trim(), senha);
      if (resultado.exigeCodigo) {
        // o backend mandou um código de 6 dígitos para o e-mail
        setEtapaCodigo(true);
        setCarregando(false);
      } else {
        entrarNoSistema(resultado.sessao);
      }
    } catch (falha) {
      setErro(falha instanceof Error ? falha.message : 'Erro inesperado.');
      setCarregando(false);
    }
  }

  function voltar() {
    setEtapaCodigo(false);
    setCodigo('');
    setErro('');
  }

  return (
    <main className="login">
      <section className="login-painel">
        <strong className="marca-sistema">Sistema de Gestão</strong>
        <img src={loja} alt="" />
        <div className="login-chamada">
          <h2>Clientes, produtos e vendas em um só lugar.</h2>
          <p>Estoque e vendas sempre à mão.</p>
        </div>
      </section>
      <section className="login-lado">
        <form onSubmit={entrar}>
          <h1>{etapaCodigo ? 'Verificação' : 'Entrar'}</h1>
          <p>{etapaCodigo ? `Digite o código de 6 dígitos enviado para ${email.trim()}` : 'Acesse sua conta'}</p>

          {etapaCodigo ? (
            <label className="campo">
              <span>Código</span>
              <input type="text" inputMode="numeric" autoComplete="one-time-code" maxLength={6} placeholder="000000"
                required autoFocus value={codigo} onChange={(e) => setCodigo(e.target.value.replace(/\D/g, ''))} />
            </label>
          ) : (
            <>
              <label className="campo">
                <span>E-mail</span>
                <input type="email" autoComplete="username" placeholder="seu@email.com" required value={email}
                  onChange={(e) => setEmail(e.target.value)} />
              </label>
              <div className="campo">
                <label htmlFor="senha">Senha</label>
                <div className="senha">
                  <input id="senha" type={mostrar ? 'text' : 'password'} autoComplete="current-password" placeholder="••••••••"
                    required value={senha} onChange={(e) => setSenha(e.target.value)} />
                  <button type="button" className="link" onClick={() => setMostrar(!mostrar)}>
                    {mostrar ? 'Ocultar' : 'Mostrar'}
                  </button>
                </div>
              </div>
              <label className="lembrar">
                <input type="checkbox" checked={lembrar} onChange={(e) => setLembrar(e.target.checked)} />
                Manter conectado
              </label>
            </>
          )}

          {erro && <div className="alerta" role="alert">{erro}</div>}
          <button className="botao" disabled={carregando}>
            {carregando ? 'Aguarde...' : etapaCodigo ? 'Confirmar código' : 'Entrar'}
          </button>
          {etapaCodigo && (
            <button type="button" className="link" onClick={voltar}>Voltar</button>
          )}
        </form>
      </section>
    </main>
  );
}
