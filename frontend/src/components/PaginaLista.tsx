import { useState, type ReactNode } from 'react';
import { useSearchParams } from 'react-router-dom';
import { semAcento } from '../utils/format';
import { Cabecalho, Indicadores, Segmentos, type Indicador } from './ui';

export interface Coluna<T> { titulo: string; render: (item: T) => ReactNode; direita?: boolean }

interface Props<T> {
  titulo: string;
  subtitulo: string;
  novoRotulo: string;
  buscaDica: string;
  indicadores: Indicador[];
  itens: T[];
  carregando: boolean;
  erro: string;
  /** Mensagem de sucesso/informação mostrada acima da tabela. */
  aviso?: string;
  textoBusca: (item: T) => string;
  filtros: Record<string, (item: T) => boolean>;
  extraFiltro?: (filtro: string) => ReactNode;
  /** Botões extras na barra de ferramentas (ex.: exportar), recebem o filtro selecionado. */
  ferramentas?: (filtro: string) => ReactNode;
  /** Ações extras em cada linha, mostradas antes de "Editar". */
  acoesLinha?: (item: T) => ReactNode;
  colunas: Coluna<T>[];
  formulario: (item: T | null, fechar: () => void) => ReactNode;
}

const POR_PAGINA = 8;

/** Estrutura comum das telas: indicadores, busca, filtro, tabela, paginação e cadastro. */
export function PaginaLista<T extends { id: number }>(p: Props<T>) {
  const nomesFiltros = Object.keys(p.filtros);
  const [filtro, setFiltro] = useState(nomesFiltros[0]);
  const [busca, setBusca] = useState('');
  const [pagina, setPagina] = useState(1);
  const [editando, setEditando] = useState<T | null>(null);
  const [parametros, setParametros] = useSearchParams();
  const [criando, setCriando] = useState(false);
  const aberto = criando || editando !== null || parametros.has('novo');

  const termo = semAcento(busca.trim());
  const filtrados = p.itens.filter((i) => p.filtros[filtro](i) && semAcento(p.textoBusca(i)).includes(termo));
  const paginas = Math.max(1, Math.ceil(filtrados.length / POR_PAGINA));
  const atual = Math.min(pagina, paginas);
  const visiveis = filtrados.slice((atual - 1) * POR_PAGINA, atual * POR_PAGINA);

  const fechar = () => {
    setCriando(false);
    setEditando(null);
    if (parametros.has('novo')) setParametros({}, { replace: true });
  };

  return (
    <>
      <Cabecalho titulo={p.titulo} subtitulo={p.subtitulo}>
        <button className="botao botao-novo" onClick={() => setCriando(true)}>+ {p.novoRotulo}</button>
      </Cabecalho>

      <Indicadores itens={p.indicadores} />

      <div className="ferramentas">
        <input
          type="search"
          className="busca"
          placeholder={p.buscaDica}
          aria-label={p.buscaDica}
          value={busca}
          onChange={(e) => { setBusca(e.target.value); setPagina(1); }}
        />
        <Segmentos opcoes={nomesFiltros} valor={filtro} onChange={(f) => { setFiltro(f); setPagina(1); }} />
        {p.ferramentas?.(filtro)}
      </div>
      {p.extraFiltro?.(filtro)}

      {p.erro && <div className="alerta" role="alert">{p.erro}</div>}
      {p.aviso && <div className="aviso" role="status">{p.aviso}</div>}

      <div className="cartao tabela">
        <table>
          <thead>
            <tr>
              {p.colunas.map((c) => <th key={c.titulo} className={c.direita ? 'direita' : ''}>{c.titulo}</th>)}
              <th className="direita">Ações</th>
            </tr>
          </thead>
          <tbody>
            {visiveis.map((item) => (
              <tr key={item.id}>
                {p.colunas.map((c) => (
                  <td key={c.titulo} data-titulo={c.titulo} className={c.direita ? 'direita' : ''}>{c.render(item)}</td>
                ))}
                <td className="direita acoes">
                  {p.acoesLinha?.(item)}
                  <button className="link" onClick={() => setEditando(item)}>Editar</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
        {!visiveis.length && <p className="vazio">{p.carregando ? 'Carregando...' : 'Nenhum registro encontrado.'}</p>}
        <footer className="paginacao">
          <span>Mostrando {visiveis.length} de {filtrados.length}</span>
          <div>
            <button disabled={atual === 1} onClick={() => setPagina(atual - 1)} aria-label="Página anterior">‹</button>
            <span>{atual} / {paginas}</span>
            <button disabled={atual === paginas} onClick={() => setPagina(atual + 1)} aria-label="Próxima página">›</button>
          </div>
        </footer>
      </div>

      {aberto && p.formulario(editando, fechar)}
    </>
  );
}

/** Filtros e indicadores usados pelos cadastros que têm o campo "ativo". */
export const filtrosStatus = <T extends { ativo: boolean }>(): Record<string, (i: T) => boolean> => ({
  Todos: () => true,
  Ativos: (i) => i.ativo,
  Inativos: (i) => !i.ativo,
});

export const indicadoresStatus = (rotulo: string, itens: { ativo: boolean }[]): Indicador[] => [
  { rotulo, valor: itens.length },
  { rotulo: 'Ativos', valor: itens.filter((i) => i.ativo).length, cor: 'verde' },
  { rotulo: 'Inativos', valor: itens.filter((i) => !i.ativo).length, cor: 'coral' },
];
