import { useState } from 'react';
import { salvar } from '../api/recursos';
import { CamposEndereco } from '../components/CamposEndereco';
import { Campo, Formulario, Interruptor } from '../components/Formulario';
import { PaginaLista, filtrosStatus, indicadoresStatus } from '../components/PaginaLista';
import { Status } from '../components/ui';
import { useRecurso } from '../hooks/useRecurso';
import type { Cliente } from '../types';
import { enderecoForm, enderecoParaSalvar } from '../utils/endereco';
import { cidadeUf, cpfOculto, soDigitos } from '../utils/format';

export default function Clientes() {
  const { itens, carregando, erro, recarregar } = useRecurso<Cliente>('clientes');
  return (
    <PaginaLista<Cliente>
      titulo="Clientes"
      subtitulo="Cadastro e situação dos clientes"
      novoRotulo="Novo cliente"
      buscaDica="Buscar por nome, CPF, e-mail ou cidade"
      indicadores={indicadoresStatus('Total de clientes', itens)}
      itens={itens}
      carregando={carregando}
      erro={erro}
      textoBusca={(c) => `${c.nome} ${c.cpf} ${c.email ?? ''} ${cidadeUf(c.endereco)}`}
      filtros={filtrosStatus<Cliente>()}
      colunas={[
        { titulo: 'Nome', render: (c) => <b>{c.nome}</b> },
        { titulo: 'CPF', render: (c) => cpfOculto(c.cpf) },
        { titulo: 'E-mail', render: (c) => c.email || '—' },
        { titulo: 'Cidade', render: (c) => cidadeUf(c.endereco) },
        { titulo: 'Status', render: (c) => <Status ativo={c.ativo} /> },
      ]}
      formulario={(item, fechar) => <FormCliente item={item} onFechar={fechar} onSalvo={recarregar} />}
    />
  );
}

function FormCliente({ item, onFechar, onSalvo }: { item: Cliente | null; onFechar: () => void; onSalvo: () => Promise<void> }) {
  const [nome, setNome] = useState(item?.nome ?? '');
  const [cpf, setCpf] = useState(item?.cpf ?? '');
  const [email, setEmail] = useState(item?.email ?? '');
  const [ativo, setAtivo] = useState(item?.ativo ?? true);
  const [endereco, setEndereco] = useState(() => enderecoForm(item?.endereco));

  return (
    <Formulario
      titulo={item ? 'Editar cliente' : 'Novo cliente'}
      onFechar={onFechar}
      onSalvar={async () => {
        if (cpf.length !== 11) throw new Error('O CPF precisa ter 11 números.');
        const dadosEndereco = enderecoParaSalvar(endereco);
        await salvar('clientes', { nome: nome.trim(), cpf, email: email.trim() || null, ativo, endereco: dadosEndereco }, item?.id);
        await onSalvo();
      }}
    >
      <Campo rotulo="Nome *">
        <input required maxLength={150} placeholder="Nome completo" value={nome} onChange={(e) => setNome(e.target.value)} />
      </Campo>
      <Campo rotulo="CPF *">
        <input required inputMode="numeric" placeholder="Somente números" value={cpf}
          onChange={(e) => setCpf(soDigitos(e.target.value).slice(0, 11))} />
      </Campo>
      <Campo rotulo="E-mail">
        <input type="email" maxLength={150} placeholder="nome@exemplo.com" value={email} onChange={(e) => setEmail(e.target.value)} />
      </Campo>
      <CamposEndereco valor={endereco} onChange={setEndereco} />
      <Interruptor marcado={ativo} onChange={setAtivo} />
    </Formulario>
  );
}
