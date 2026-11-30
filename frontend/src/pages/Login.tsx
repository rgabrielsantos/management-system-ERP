import { useState, type FormEvent } from 'react';
import { Navigate, useNavigate } from 'react-router-dom';
import { login } from '../api/auth';
import { lerSessao, salvarSessao } from '../api/sessao';
import loja from '../assets/loja.svg';

export default function Login() {
  const navigate = useNavigate();
  const [email, setEmail] = useState('');
  const [senha, setSenha] = useState('');
  const [mostrar, setMostrar] = useState(false);
  const [lembrar, setLembrar] = useState(false);
  const [erro, setErro] = useState('');
  const [carregando, setCarregando] = useState(false);

  if (lerSessao()) return <Navigate to="/" replace />;

  async function entrar(e: FormEvent) {
    e.preventDefault();
    setErro('');
    setCarregando(true);
    try {
      salvarSessao(await login(email.trim(), senha), lembrar);
      navigate('/', { replace: true });
    } catch (falha) {
      setErro(falha instanceof Error ? falha.message : 'Erro inesperado.');
      setCarregando(false);
    }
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
          <h1>Entrar</h1>
          <p>Acesse sua conta</p>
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
          {erro && <div className="alerta" role="alert">{erro}</div>}
          <button className="botao" disabled={carregando}>{carregando ? 'Entrando...' : 'Entrar'}</button>
        </form>
      </section>
    </main>
  );
}
