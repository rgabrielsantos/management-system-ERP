import { Link, useNavigate } from 'react-router-dom';
import { limparSessao } from '../api/sessao';
import { SECOES } from '../components/secoes';
import { Cabecalho } from '../components/ui';

/** Tela "Mais" da versão para celular. */
export default function Menu() {
  const navigate = useNavigate();
  return (
    <>
      <Cabecalho titulo="Menu" subtitulo="Todas as seções" />
      <nav className="menu-lista">
        {SECOES.map((s) => (
          <Link key={s.rota} to={s.rota} className="cartao">
            <span aria-hidden>{s.emoji}</span> {s.nome} <span className="seta" aria-hidden>›</span>
          </Link>
        ))}
        <button className="botao perigo" onClick={() => { limparSessao(); navigate('/login', { replace: true }); }}>
          Sair
        </button>
      </nav>
    </>
  );
}
