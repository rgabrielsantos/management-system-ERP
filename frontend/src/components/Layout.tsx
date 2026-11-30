import { NavLink, Navigate, Outlet, useLocation, useNavigate } from 'react-router-dom';
import { lerSessao, limparSessao } from '../api/sessao';
import { SECOES } from './secoes';

/** Área logada: menu lateral no computador, barra inferior no celular. */
export function Layout() {
  const sessao = lerSessao();
  const navigate = useNavigate();
  const { pathname } = useLocation();
  if (!sessao) return <Navigate to="/login" replace />;

  const sair = () => {
    limparSessao();
    navigate('/login', { replace: true });
  };

  return (
    <div className="app">
      <aside className="menu-lateral">
        <strong className="marca-sistema">Sistema de Gestão</strong>
        <nav>
          {SECOES.map((s) => (
            <NavLink key={s.rota} to={s.rota} end>
              <span aria-hidden>{s.emoji}</span> {s.nome}
            </NavLink>
          ))}
        </nav>
        <div className="usuario">
          <span className="avatar">{sessao.nome[0]}</span>
          <div>
            <b>{sessao.nome}</b>
            <button onClick={sair}>Sair</button>
          </div>
        </div>
      </aside>

      <main className="conteudo">
        <Outlet key={pathname} />
      </main>

      <nav className="barra-inferior">
        {SECOES.slice(0, 4).map((s) => (
          <NavLink key={s.rota} to={s.rota} end>
            <span aria-hidden>{s.emoji}</span> {s.nome}
          </NavLink>
        ))}
        <NavLink to="/menu">
          <span aria-hidden>☰</span> Mais
        </NavLink>
      </nav>
    </div>
  );
}
