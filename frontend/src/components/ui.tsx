import type { ReactNode } from 'react';
import { lerSessao } from '../api/sessao';

export function Cabecalho({ titulo, subtitulo, children }: { titulo: ReactNode; subtitulo: string; children?: ReactNode }) {
  return (
    <header className="cabecalho">
      <div>
        <h1>{titulo}</h1>
        <p>{subtitulo}</p>
      </div>
      {children}
      <span className="avatar avatar-topo" aria-hidden>{lerSessao()?.nome[0]}</span>
    </header>
  );
}

export interface Indicador { rotulo: string; valor: string | number; detalhe?: string; cor?: 'azul' | 'verde' | 'laranja' | 'coral' }

export function Indicadores({ itens }: { itens: Indicador[] }) {
  return (
    <section className={`indicadores colunas-${itens.length}`}>
      {itens.map((i) => (
        <div className="cartao indicador" key={i.rotulo}>
          <span className={`marca ${i.cor ?? 'azul'}`} />
          <span className="rotulo">{i.rotulo}</span>
          <strong>{i.valor}</strong>
          {i.detalhe && <small>{i.detalhe}</small>}
        </div>
      ))}
    </section>
  );
}

export function Segmentos<T extends string>({ opcoes, valor, onChange }: { opcoes: readonly T[]; valor: T; onChange: (v: T) => void }) {
  return (
    <div className="segmentos" role="group">
      {opcoes.map((o) => (
        <button type="button" key={o} aria-pressed={o === valor} onClick={() => onChange(o)}>
          {o}
        </button>
      ))}
    </div>
  );
}

export const Status = ({ ativo }: { ativo: boolean }) => (
  <span className={`selo ${ativo ? 'ok' : 'neutro'}`}>{ativo ? 'Ativo' : 'Inativo'}</span>
);
