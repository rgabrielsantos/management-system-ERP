import { useEffect, useState, useCallback } from 'react';
import { Link } from 'react-router-dom';
import { VENDAS_ATUALIZADAS } from '../api/recursos';
import { lerSessao } from '../api/sessao';
import loja from '../assets/loja.svg';
import { GraficoLinha, type Ponto } from '../components/GraficoLinha';
import { Cabecalho, Indicadores, Segmentos } from '../components/ui';
import { useRecurso } from '../hooks/useRecurso';
import { useVendasSignalR } from '../hooks/useVendasSignalR';
import type { Cliente, Produto, Venda } from '../types';
import { chaveDia, dataCurta, dataHora, diasAtras, moeda } from '../utils/format';

const PERIODOS = ['7 dias', '30 dias', '12 meses', 'Personalizado'] as const;

/** Soma as vendas por dia (ou por mês, em períodos longos). */
function agrupar(vendas: Venda[], inicio: string, fim: string): Ponto[] {
  const d = new Date(`${inicio}T12:00:00`);
  const limite = new Date(`${fim}T12:00:00`);
  const porMes = limite.getTime() - d.getTime() > 62 * 86400000;
  const chave = (data: Date) => chaveDia(data).slice(0, porMes ? 7 : 10);
  const somas = new Map<string, number>();
  while (d <= limite) {
    somas.set(chave(d), 0);
    if (porMes) d.setMonth(d.getMonth() + 1, 1);
    else d.setDate(d.getDate() + 1);
  }
  somas.set(chave(limite), 0);
  vendas.forEach((v) => {
    const dia = v.dataVenda.slice(0, 10);
    const k = dia.slice(0, porMes ? 7 : 10);
    if (dia >= inicio && dia <= fim) somas.set(k, (somas.get(k) ?? 0) + v.valorFinal);
  });
  return [...somas].map(([k, valor]) => ({
    rotulo: porMes ? `${k.slice(5, 7)}/${k.slice(2, 4)}` : dataCurta(k).slice(0, 5),
    valor: Math.round(valor * 100) / 100,
  }));
}

export default function Inicio() {
  const { itens: vendasItens, erro: erroVendas, recarregar: recarregarVendas } = useRecurso<Venda>('vendas');
  const clientes = useRecurso<Cliente>('clientes');
  const produtos = useRecurso<Produto>('produtos');
  const [periodo, setPeriodo] = useState<(typeof PERIODOS)[number]>('7 dias');
  const hoje = diasAtras(0);
  const [de, setDe] = useState(diasAtras(14));
  const [ate, setAte] = useState(hoje);

  const [aviso, setAviso] = useState<string | null>(null);

  // Quando o SignalR avisa de uma nova venda: atualiza os números e mostra um aviso na tela
  const handleNovaVenda = useCallback((venda: unknown) => {
    void recarregarVendas();
    const v = venda as { id?: number; valorTotal?: number } | null;
    setAviso(`Nova venda registrada${v?.id ? ` (nº ${v.id})` : ''}${v?.valorTotal != null ? ` • ${moeda(v.valorTotal)}` : ''}`);
  }, [recarregarVendas]);

  // O aviso some sozinho depois de 6 segundos
  useEffect(() => {
    if (!aviso) return;
    const t = setTimeout(() => setAviso(null), 6000);
    return () => clearTimeout(t);
  }, [aviso]);

  // Conecta ao SignalR Hub
  const isConnected = useVendasSignalR(handleNovaVenda);

  useEffect(() => {
    const atualizar = () => { void recarregarVendas(); };
    const atualizarOutraAba = (evento: StorageEvent) => {
      if (evento.key === VENDAS_ATUALIZADAS) atualizar();
    };
    window.addEventListener(VENDAS_ATUALIZADAS, atualizar);
    window.addEventListener('storage', atualizarOutraAba);
    window.addEventListener('focus', atualizar);
    return () => {
      window.removeEventListener(VENDAS_ATUALIZADAS, atualizar);
      window.removeEventListener('storage', atualizarOutraAba);
      window.removeEventListener('focus', atualizar);
    };
  }, [recarregarVendas]);

  const inicio = periodo === '7 dias' ? diasAtras(6) : periodo === '30 dias' ? diasAtras(29)
    : periodo === '12 meses' ? diasAtras(364) : de;
  const fim = periodo === 'Personalizado' ? ate : hoje;
  const pontos = inicio && fim && inicio <= fim ? agrupar(vendasItens, inicio, fim) : [];
  const total = pontos.reduce((s, p) => s + p.valor, 0);

  const deHoje = vendasItens.filter((v) => chaveDia(new Date(v.dataVenda)) === hoje);
  const ultimas = [...vendasItens].sort((a, b) => b.dataVenda.localeCompare(a.dataVenda)).slice(0, 5);
  const nomeCliente = (id: number) => clientes.itens.find((c) => c.id === id)?.nome ?? '—';
  const nomeProduto = (id: number) => produtos.itens.find((p) => p.id === id)?.nome ?? '—';

  const hora = new Date().getHours();
  const saudacao = hora < 12 ? 'Bom dia' : hora < 18 ? 'Boa tarde' : 'Boa noite';
  const erro = erroVendas || clientes.erro || produtos.erro;

  return (
    <>
      <Cabecalho
        titulo={<><span className="so-computador">Início</span><span className="so-celular">{saudacao}, {lerSessao()?.nome}!</span></>}
        subtitulo={new Date().toLocaleDateString('pt-BR', { weekday: 'long', day: 'numeric', month: 'long' })}>
        <Link className="botao botao-novo" to="/vendas?novo=1">Nova venda</Link>
      </Cabecalho>

      <section className="boas-vindas">
        <div>
          <h2>{saudacao}, {lerSessao()?.nome}!</h2>
          <p>Confira o movimento de vendas da loja.</p>
        </div>
        <img src={loja} alt="" />
      </section>

      {erro && <div className="alerta" role="alert">{erro}</div>}

      {aviso && (
        <div role="status" onClick={() => setAviso(null)} style={{
          position: 'fixed', top: '20px', right: '20px', maxWidth: '320px',
          padding: '14px 18px', borderRadius: '10px', cursor: 'pointer',
          background: '#172554', color: '#fff', fontWeight: 600, fontSize: '14px',
          zIndex: 1100, boxShadow: '0 6px 20px rgba(0,0,0,0.25)',
        }}>
          🔔 {aviso}
        </div>
      )}

      {/* Indicador visual opcional do status do SignalR */}
      <div style={{ 
        position: 'fixed', 
        bottom: '20px', 
        right: '20px', 
        padding: '8px 12px', 
        borderRadius: '4px',
        fontSize: '12px',
        backgroundColor: isConnected ? '#10b981' : '#ef4444',
        color: 'white',
        zIndex: 1000,
        boxShadow: '0 2px 4px rgba(0,0,0,0.1)'
      }}>
        {isConnected ? '🟢 Tempo Real Ativo' : '🔴 Desconectado'}
      </div>

      <Indicadores itens={[
        { rotulo: 'Vendas hoje', valor: moeda(deHoje.reduce((s, v) => s + v.valorFinal, 0)), detalhe: 'valor total do dia' },
        { rotulo: 'Pedidos hoje', valor: deHoje.length, detalhe: 'vendas registradas', cor: 'verde' },
        { rotulo: 'Clientes ativos', valor: clientes.itens.filter((c) => c.ativo).length, detalhe: 'cadastrados', cor: 'laranja' },
        { rotulo: 'Produtos ativos', valor: produtos.itens.filter((p) => p.ativo).length, detalhe: 'no catálogo', cor: 'coral' },
      ]} />

      <section className="cartao bloco">
        <header>
          <div>
            <h3>Vendas no período</h3>
            <small>Total: {moeda(total)}</small>
          </div>
          <Segmentos opcoes={PERIODOS} valor={periodo} onChange={setPeriodo} />
        </header>
        {periodo === 'Personalizado' && (
          <div className="intervalo">
            <label>De <input type="date" value={de} max={ate} onChange={(e) => setDe(e.target.value)} /></label>
            <label>Até <input type="date" value={ate} min={de} max={hoje} onChange={(e) => setAte(e.target.value)} /></label>
          </div>
        )}
        <GraficoLinha key={`${periodo}-${inicio}-${fim}`} pontos={pontos.length ? pontos : [{ rotulo: '—', valor: 0 }]} />
      </section>

      <section className="cartao bloco tabela">
        <header>
          <h3>Últimas vendas</h3>
          <Link className="link" to="/vendas">Ver todas</Link>
        </header>
        <table>
          <thead>
            <tr><th>Cliente</th><th>Produto</th><th className="direita">Quantidade</th><th className="direita">Valor final</th><th className="direita">Data</th></tr>
          </thead>
          <tbody>
            {ultimas.map((v) => (
              <tr key={v.id}>
                <td data-titulo="Cliente">{nomeCliente(v.clienteId)}</td>
                <td data-titulo="Produto">{nomeProduto(v.produtoId)}</td>
                <td data-titulo="Quantidade" className="direita">{v.quantidade}</td>
                <td data-titulo="Valor final" className="direita">{moeda(v.valorFinal)}</td>
                <td data-titulo="Data" className="direita">{dataHora(v.dataVenda)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </section>
    </>
  );
}