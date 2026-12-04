import { useState } from 'react';
import { salvar } from '../api/recursos';
import { CamposEndereco } from '../components/CamposEndereco';
import { Campo, Formulario, Interruptor } from '../components/Formulario';
import { PaginaLista, filtrosStatus, indicadoresStatus } from '../components/PaginaLista';
import { Status } from '../components/ui';
import { useRecurso } from '../hooks/useRecurso';
import type { Fornecedor, Produto } from '../types';
import { enderecoForm, enderecoParaSalvar } from '../utils/endereco';
import { cidadeUf, cnpj as formatarCnpj } from '../utils/format';

export default function Fornecedores() {
  const { itens, carregando, erro, recarregar } = useRecurso<Fornecedor>('fornecedores');
  const produtos = useRecurso<Produto>('produtos');
  return (
    <PaginaLista<Fornecedor>
      titulo="Fornecedores"
      subtitulo="Contato e situação de cada fornecedor"
      novoRotulo="Novo fornecedor"
      buscaDica="Buscar por nome, CNPJ ou cidade"
      indicadores={indicadoresStatus('Total de fornecedores', itens)}
      itens={itens}
      carregando={carregando}
      erro={erro || produtos.erro}
      textoBusca={(f) => `${f.nome} ${f.cnpj} ${formatarCnpj(f.cnpj)} ${cidadeUf(f.endereco)}`}
      filtros={filtrosStatus<Fornecedor>()}
      colunas={[
        { titulo: 'Nome', render: (f) => <b>{f.nome}</b> },
        { titulo: 'CNPJ', render: (f) => formatarCnpj(f.cnpj) },
        { titulo: 'Produtos', render: (f) => produtos.itens.filter((p) => p.fornecedorId === f.id).length, direita: true },
        { titulo: 'Cidade', render: (f) => cidadeUf(f.endereco) },
        { titulo: 'Telefone', render: (f) => f.telefone || '—' },
        { titulo: 'E-mail', render: (f) => f.email || '—' },
        { titulo: 'Status', render: (f) => <Status ativo={f.ativo} /> },
      ]}
      formulario={(item, fechar) => <FormFornecedor item={item} onFechar={fechar} onSalvo={recarregar} />}
    />
  );
}

function FormFornecedor({ item, onFechar, onSalvo }: { item: Fornecedor | null; onFechar: () => void; onSalvo: () => Promise<void> }) {
  const [nome, setNome] = useState(item?.nome ?? '');
  const [cnpj, setCnpj] = useState(item?.cnpj ?? '');
  const [telefone, setTelefone] = useState(item?.telefone ?? '');
  const [email, setEmail] = useState(item?.email ?? '');
  const [ativo, setAtivo] = useState(item?.ativo ?? true);
  const [endereco, setEndereco] = useState(() => enderecoForm(item?.endereco));

  return (
    <Formulario
      titulo={item ? 'Editar fornecedor' : 'Novo fornecedor'}
      onFechar={onFechar}
      onSalvar={async () => {
        if (cnpj.length !== 14) throw new Error('O CNPJ precisa ter 14 caracteres.');
        const dadosEndereco = enderecoParaSalvar(endereco);
        await salvar('fornecedores', {
          nome: nome.trim(), cnpj, telefone: telefone.trim() || null, email: email.trim() || null, ativo, endereco: dadosEndereco,
        }, item?.id);
        await onSalvo();
      }}
    >
      <Campo rotulo="Nome *">
        <input required maxLength={150} placeholder="Nome da empresa" value={nome} onChange={(e) => setNome(e.target.value)} />
      </Campo>
      <Campo rotulo="CNPJ *" metade>
        {/* aceita letras por causa do CNPJ alfanumérico */}
        <input required placeholder="Sem pontuação" value={cnpj}
          onChange={(e) => setCnpj(e.target.value.toUpperCase().replace(/[^0-9A-Z]/g, '').slice(0, 14))} />
      </Campo>
      <Campo rotulo="Telefone" metade>
        <input type="tel" maxLength={20} placeholder="(00) 00000-0000" value={telefone} onChange={(e) => setTelefone(e.target.value)} />
      </Campo>
      <Campo rotulo="E-mail">
        <input type="email" maxLength={150} placeholder="contato@exemplo.com" value={email} onChange={(e) => setEmail(e.target.value)} />
      </Campo>
      <CamposEndereco valor={endereco} onChange={setEndereco} />
      <Interruptor marcado={ativo} onChange={setAtivo} />
    </Formulario>
  );
}
