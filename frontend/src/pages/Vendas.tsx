import { useEffect, useState } from 'react';
import { baixarArquivo } from '../api/arquivos';
import { mensagemDeErro } from '../api/client';
import { salvar } from '../api/recursos';
import { Campo, Formulario } from '../components/Formulario';
import { PaginaLista } from '../components/PaginaLista';
import { useRecurso } from '../hooks/useRecurso';
import type { Cliente, Produto, Venda, VendaRegistrada } from '../types';
import { chaveDia, dataCurta, dataHora, diasAtras, moeda } from '../utils/format';

export default function Vendas() {
  const vendas = useRecurso<Venda>('vendas');
  const clientes = useRecurso<Cliente>('clientes');
  const produtos = useRecurso<Produto>('produtos');
  const [de, setDe] = useState(diasAtras(14));
  const [ate, setAte] = useState(diasAtras(0));
  const [baixando, setBaixando] = useState<string | null>(null);
  const [erroArquivo, setErroArquivo] = useState('');
  const [aviso, setAviso] = useState('');

  // o aviso de venda registrada some sozinho depois de alguns segundos
  useEffect(() => {
    if (!aviso) return;
    const t = setTimeout(() => setAviso(''), 10000);
    return () => clearTimeout(t);
  }, [aviso]);

  /** Período do filtro selecionado, no formato que a API espera (AAAA-MM-DD, fim inclusivo). */
  const periodo = (filtro: string): { inicio: string; fim: string } => {
    if (filtro === 'Personalizado') return { inicio: de, fim: ate };
    const dias = filtro === '7 dias' ? 6 : filtro === '30 dias' ? 29 : 0;
    return { inicio: diasAtras(dias), fim: diasAtras(0) };
  };

  async function baixar(chave: string, caminho: string, params: Record<string, string>, nomePadrao: string) {
    setErroArquivo('');
    setBaixando(chave);
    try {
      await baixarArquivo(caminho, params, nomePadrao);
    } catch (e) {
      setErroArquivo(mensagemDeErro(e));
    } finally {
      setBaixando(null);
    }
  }

  const exportar = (filtro: string, formato: 'xlsx' | 'pdf') => {
    const { inicio, fim } = periodo(filtro);
    if (inicio > fim) return setErroArquivo('A data inicial não pode ser depois da data final.');
    void baixar(formato, '/vendas/exportar', { formato, inicio, fim }, `vendas-${inicio}_a_${fim}.${formato}`);
  };

  const nomeCliente = (id: number) => clientes.itens.find((c) => c.id === id)?.nome ?? '—';
  const nomeProduto = (id: number) => produtos.itens.find((p) => p.id === id)?.nome ?? '—';
  const dia = (v: Venda) => chaveDia(new Date(v.dataVenda));
  const deHoje = vendas.itens.filter((v) => dia(v) === diasAtras(0));
  const totalHoje = deHoje.reduce((s, v) => s + v.valorFinal, 0);

  return (
    <PaginaLista<Venda>
      titulo="Vendas"
      subtitulo="Acompanhe as vendas registradas"
      novoRotulo="Nova venda"
      buscaDica="Buscar por cliente ou produto"
      indicadores={[
        { rotulo: 'Total de hoje', valor: moeda(totalHoje) },
        { rotulo: 'Pedidos hoje', valor: deHoje.length, cor: 'verde' },
        { rotulo: 'Ticket médio', valor: moeda(deHoje.length ? totalHoje / deHoje.length : 0), cor: 'laranja' },
      ]}
      itens={[...vendas.itens].sort((a, b) => b.dataVenda.localeCompare(a.dataVenda))}
      carregando={vendas.carregando}
      erro={erroArquivo || vendas.erro || clientes.erro || produtos.erro}
      aviso={aviso}
      textoBusca={(v) => `${nomeCliente(v.clienteId)} ${nomeProduto(v.produtoId)}`}
      filtros={{
        Hoje: (v) => dia(v) === diasAtras(0),
        '7 dias': (v) => dia(v) >= diasAtras(6),
        '30 dias': (v) => dia(v) >= diasAtras(29),
        Personalizado: (v) => dia(v) >= de && dia(v) <= ate,
      }}
      extraFiltro={(filtro) => filtro === 'Personalizado' && (
        <div className="intervalo">
          <label>De <input type="date" value={de} max={ate} onChange={(e) => setDe(e.target.value)} /></label>
          <label>Até <input type="date" value={ate} min={de} onChange={(e) => setAte(e.target.value)} /></label>
        </div>
      )}
      ferramentas={(filtro) => {
        const { inicio, fim } = periodo(filtro);
        const dica = `Exporta as vendas de ${dataCurta(inicio)} a ${dataCurta(fim)}`;
        return (
          <div className="exportar" role="group" aria-label="Exportar vendas do período">
            <button type="button" className="botao secundario pequeno" title={dica} disabled={baixando !== null}
              onClick={() => exportar(filtro, 'xlsx')}>
              {baixando === 'xlsx' ? 'Gerando...' : 'Exportar Excel'}
            </button>
            <button type="button" className="botao secundario pequeno" title={dica} disabled={baixando !== null}
              onClick={() => exportar(filtro, 'pdf')}>
              {baixando === 'pdf' ? 'Gerando...' : 'Exportar PDF'}
            </button>
          </div>
        );
      }}
      acoesLinha={(v) => (
        <button type="button" className="link" disabled={baixando !== null}
          onClick={() => void baixar(`comprovante-${v.id}`, `/vendas/${v.id}/comprovante`, {}, `comprovante-venda-${v.id}.pdf`)}>
          {baixando === `comprovante-${v.id}` ? 'Gerando...' : 'Comprovante'}
        </button>
      )}
      colunas={[
        { titulo: 'Cliente', render: (v) => <b>{nomeCliente(v.clienteId)}</b> },
        { titulo: 'Produto', render: (v) => nomeProduto(v.produtoId) },
        { titulo: 'Quantidade', render: (v) => v.quantidade, direita: true },
        { titulo: 'Valor final', render: (v) => moeda(v.valorFinal), direita: true },
        { titulo: 'Data', render: (v) => dataHora(v.dataVenda), direita: true },
      ]}
      formulario={(item, fechar) => (
        <FormVenda item={item} clientes={clientes.itens} produtos={produtos.itens} onFechar={fechar}
          onSalvo={async (registrada) => {
            if (registrada) setAviso(avisoComprovante(registrada));
            await Promise.all([vendas.recarregar(), produtos.recarregar()]);
          }} />
      )}
    />
  );
}

/** Texto mostrado depois de registrar a venda, conforme o envio do comprovante por e-mail. */
function avisoComprovante(v: VendaRegistrada): string {
  const base = `Venda nº ${v.id} registrada.`;
  switch (v.emailComprovante) {
    case 'enviando': return `${base} O comprovante está sendo enviado para ${v.emailDestino}.`;
    case 'sem-email': return `${base} O cliente não tem e-mail cadastrado, então o comprovante não foi enviado.`;
    case 'fila-cheia': return `${base} Não foi possível enviar o comprovante por e-mail agora; use o botão Comprovante para baixá-lo.`;
    default: return base;
  }
}

function FormVenda({ item, clientes, produtos, onFechar, onSalvo }: {
  item: Venda | null; clientes: Cliente[]; produtos: Produto[]; onFechar: () => void;
  onSalvo: (registrada: VendaRegistrada | null) => Promise<void>;
}) {
  const [clienteId, setClienteId] = useState(item?.clienteId ?? 0);
  const [produtoId, setProdutoId] = useState(item?.produtoId ?? 0);
  const [quantidade, setQuantidade] = useState(String(item?.quantidade ?? 1));

  const produto = produtos.find((p) => p.id === produtoId);
  // ao editar, a quantidade desta venda volta a contar como disponível
  const disponivel = (produto?.estoque ?? 0) + (item && item.produtoId === produtoId ? item.quantidade : 0);
  // venda antiga sem troca de produto ou quantidade mantém o valor cobrado na época
  const inalterada = item && item.produtoId === produtoId && item.quantidade === Number(quantidade);
  const valorFinal = inalterada ? item.valorFinal : Number(((produto?.preco ?? 0) * Number(quantidade)).toFixed(2));

  return (
    <Formulario
      titulo={item ? 'Editar venda' : 'Nova venda'}
      acao={item ? 'Salvar' : 'Registrar venda'}
      onFechar={onFechar}
      onSalvar={async () => {
        const resposta = await salvar<VendaRegistrada>('vendas', { clienteId, produtoId, quantidade: Number(quantidade), valorFinal }, item?.id);
        // só a criação envia o comprovante; na edição não há aviso de e-mail
        await onSalvo(item ? null : resposta);
      }}
    >
      <Campo rotulo="Cliente *">
        <select required value={clienteId || ''} onChange={(e) => setClienteId(Number(e.target.value))}>
          <option value="" disabled>Selecione o cliente</option>
          {clientes.filter((c) => c.ativo || c.id === item?.clienteId).map((c) => <option key={c.id} value={c.id}>{c.nome}</option>)}
        </select>
      </Campo>
      <Campo rotulo="Produto *">
        <select required value={produtoId || ''} onChange={(e) => setProdutoId(Number(e.target.value))}>
          <option value="" disabled>Selecione o produto</option>
          {produtos.filter((p) => p.ativo || p.id === item?.produtoId).map((p) => (
            <option key={p.id} value={p.id}>{p.nome} · {moeda(p.preco)} · {p.estoque} em estoque</option>
          ))}
        </select>
      </Campo>
      <Campo rotulo="Quantidade *" metade>
        <input type="number" min={1} max={produto ? disponivel : undefined} step={1} required value={quantidade}
          onChange={(e) => setQuantidade(e.target.value)} />
      </Campo>
      <Campo rotulo="Data" metade>
        <input readOnly value={item ? dataHora(item.dataVenda) : 'Automática'} />
      </Campo>
      <Campo rotulo="Valor final">
        <input readOnly className="total" value={moeda(valorFinal)} />
      </Campo>
    </Formulario>
  );
}
