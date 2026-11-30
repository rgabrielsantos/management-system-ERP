import { useState } from 'react';
import { salvar } from '../api/recursos';
import { Campo, Formulario, Interruptor } from '../components/Formulario';
import { PaginaLista, filtrosStatus, indicadoresStatus } from '../components/PaginaLista';
import { Status } from '../components/ui';
import { useRecurso } from '../hooks/useRecurso';
import type { Departamento, Funcionario } from '../types';

export default function Departamentos() {
  const { itens, carregando, erro, recarregar } = useRecurso<Departamento>('departamentos');
  const funcionarios = useRecurso<Funcionario>('funcionarios');
  const responsavel = (id: number) => funcionarios.itens.find((f) => f.id === id)?.nome ?? '—';
  return (
    <PaginaLista<Departamento>
      titulo="Departamentos"
      subtitulo="Áreas da empresa e seus responsáveis"
      novoRotulo="Novo departamento"
      buscaDica="Buscar departamento"
      indicadores={indicadoresStatus('Total de departamentos', itens)}
      itens={itens}
      carregando={carregando}
      erro={erro || funcionarios.erro}
      textoBusca={(d) => `${d.nome} ${responsavel(d.funcionarioId)}`}
      filtros={filtrosStatus<Departamento>()}
      colunas={[
        { titulo: 'Departamento', render: (d) => <b>{d.nome}</b> },
        { titulo: 'Descrição', render: (d) => d.descricao || '—' },
        { titulo: 'Responsável', render: (d) => responsavel(d.funcionarioId) },
        { titulo: 'Status', render: (d) => <Status ativo={d.ativo} /> },
      ]}
      formulario={(item, fechar) => (
        <FormDepartamento item={item} funcionarios={funcionarios.itens} onFechar={fechar} onSalvo={recarregar} />
      )}
    />
  );
}

function FormDepartamento({ item, funcionarios, onFechar, onSalvo }: {
  item: Departamento | null; funcionarios: Funcionario[]; onFechar: () => void; onSalvo: () => Promise<void>;
}) {
  const [nome, setNome] = useState(item?.nome ?? '');
  const [descricao, setDescricao] = useState(item?.descricao ?? '');
  const [funcionarioId, setFuncionarioId] = useState(item?.funcionarioId ?? 0);
  const [ativo, setAtivo] = useState(item?.ativo ?? true);

  return (
    <Formulario
      titulo={item ? 'Editar departamento' : 'Novo departamento'}
      onFechar={onFechar}
      onSalvar={async () => {
        await salvar('departamentos', { nome: nome.trim(), descricao: descricao.trim() || null, funcionarioId, ativo }, item?.id);
        await onSalvo();
      }}
    >
      <Campo rotulo="Nome *">
        <input required maxLength={100} placeholder="Ex.: Logística" value={nome} onChange={(e) => setNome(e.target.value)} />
      </Campo>
      <Campo rotulo="Descrição">
        <input maxLength={255} placeholder="O que o departamento faz" value={descricao} onChange={(e) => setDescricao(e.target.value)} />
      </Campo>
      <Campo rotulo="Responsável *">
        <select required value={funcionarioId || ''} onChange={(e) => setFuncionarioId(Number(e.target.value))}>
          <option value="" disabled>Selecione o funcionário</option>
          {funcionarios.filter((f) => f.ativo || f.id === item?.funcionarioId).map((f) => <option key={f.id} value={f.id}>{f.nome}</option>)}
        </select>
      </Campo>
      <Interruptor marcado={ativo} onChange={setAtivo} />
    </Formulario>
  );
}
