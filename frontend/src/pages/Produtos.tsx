import { useState } from 'react';
import { comFoto, salvar } from '../api/recursos';
import { Campo, FotoUpload, Formulario, Interruptor } from '../components/Formulario';
import { PaginaLista } from '../components/PaginaLista';
import { Status } from '../components/ui';
import { useRecurso } from '../hooks/useRecurso';
import type { Fornecedor, Produto } from '../types';
import { moeda } from '../utils/format';

const ESTOQUE_BAIXO = 5;

export default function Produtos() {
  const produtos = useRecurso<Produto>('produtos');
  const fornecedores = useRecurso<Fornecedor>('fornecedores');
  const nomeFornecedor = (id: number | null) => fornecedores.itens.find((f) => f.id === id)?.nome ?? '—';
  const ativos = produtos.itens.filter((p) => p.ativo);

  return (
    <PaginaLista<Produto>
      titulo="Produtos"
      subtitulo="Preços e estoque, do menor para o maior"
      novoRotulo="Novo produto"
      buscaDica="Buscar produto"
      indicadores={[
        { rotulo: 'Produtos ativos', valor: ativos.length },
        { rotulo: `Estoque baixo (até ${ESTOQUE_BAIXO} un.)`, valor: ativos.filter((p) => p.estoque > 0 && p.estoque <= ESTOQUE_BAIXO).length, cor: 'laranja' },
        { rotulo: 'Sem estoque', valor: ativos.filter((p) => p.estoque === 0).length, cor: 'coral' },
      ]}
      itens={[...produtos.itens].sort((a, b) => a.estoque - b.estoque)}
      carregando={produtos.carregando}
      erro={produtos.erro || fornecedores.erro}
      textoBusca={(p) => `${p.nome} ${nomeFornecedor(p.fornecedorId)}`}
      filtros={{
        Todos: () => true,
        'Estoque baixo': (p) => p.ativo && p.estoque <= ESTOQUE_BAIXO,
        Inativos: (p) => !p.ativo,
      }}
      colunas={[
        {
          titulo: 'Produto',
          render: (p) => (
            <span className="com-foto">
              {p.fotoUrl ? <img src={p.fotoUrl} alt="" /> : <span className="miniatura">🖼️</span>}
              <b>{p.nome}</b>
            </span>
          ),
        },
        { titulo: 'Fornecedor', render: (p) => nomeFornecedor(p.fornecedorId) },
        { titulo: 'Preço', render: (p) => moeda(p.preco), direita: true },
        {
          titulo: 'Estoque',
          render: (p) => <span className={`selo ${p.estoque <= 3 ? 'critico' : p.estoque <= ESTOQUE_BAIXO ? 'atencao' : 'neutro'}`}>{p.estoque} un.</span>,
        },
        { titulo: 'Status', render: (p) => <Status ativo={p.ativo} /> },
      ]}
      formulario={(item, fechar) => (
        <FormProduto item={item} fornecedores={fornecedores.itens} onFechar={fechar} onSalvo={produtos.recarregar} />
      )}
    />
  );
}

function FormProduto({ item, fornecedores, onFechar, onSalvo }: {
  item: Produto | null; fornecedores: Fornecedor[]; onFechar: () => void; onSalvo: () => Promise<void>;
}) {
  const [nome, setNome] = useState(item?.nome ?? '');
  const [fornecedorId, setFornecedorId] = useState(item?.fornecedorId ?? 0);
  const [preco, setPreco] = useState(item ? String(item.preco) : '');
  const [estoque, setEstoque] = useState(item ? String(item.estoque) : '0');
  const [ativo, setAtivo] = useState(item?.ativo ?? true);
  const [foto, setFoto] = useState<File | null>(null);

  return (
    <Formulario
      titulo={item ? 'Editar produto' : 'Novo produto'}
      onFechar={onFechar}
      onSalvar={async () => {
        const dados = { nome: nome.trim(), fornecedorId, preco: Number(preco), estoque: Number(estoque), ativo };
        await salvar('produtos', comFoto(dados, foto), item?.id);
        await onSalvo();
      }}
    >
      <FotoUpload rotulo="Foto do produto" arquivo={foto} atual={item?.fotoUrl ?? null} onChange={setFoto} />
      <Campo rotulo="Nome *">
        <input required maxLength={150} placeholder="Ex.: Teclado USB" value={nome} onChange={(e) => setNome(e.target.value)} />
      </Campo>
      <Campo rotulo="Fornecedor *">
        <select required value={fornecedorId || ''} onChange={(e) => setFornecedorId(Number(e.target.value))}>
          <option value="" disabled>{fornecedores.length ? 'Selecione o fornecedor' : 'Cadastre um fornecedor primeiro'}</option>
          {fornecedores.filter((f) => f.ativo || f.id === item?.fornecedorId).map((f) => <option key={f.id} value={f.id}>{f.nome}</option>)}
        </select>
      </Campo>
      <Campo rotulo="Preço (R$) *" metade>
        <input type="number" required min={0} step="0.01" placeholder="0,00" value={preco} onChange={(e) => setPreco(e.target.value)} />
      </Campo>
      <Campo rotulo="Estoque *" metade>
        <input type="number" required min={0} step={1} value={estoque} onChange={(e) => setEstoque(e.target.value)} />
      </Campo>
      <Interruptor marcado={ativo} onChange={setAtivo} />
    </Formulario>
  );
}
