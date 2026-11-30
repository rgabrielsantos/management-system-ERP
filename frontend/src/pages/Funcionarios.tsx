import { useState } from 'react';
import { comFoto, salvar } from '../api/recursos';
import { Campo, FotoUpload, Formulario, Interruptor } from '../components/Formulario';
import { PaginaLista, filtrosStatus, indicadoresStatus } from '../components/PaginaLista';
import { Status } from '../components/ui';
import { useRecurso } from '../hooks/useRecurso';
import type { Departamento, Funcionario } from '../types';
import { dataCurta } from '../utils/format';

const iniciais = (nome: string) => nome.split(' ').slice(0, 2).map((p) => p[0]).join('');

export default function Funcionarios() {
  const { itens, carregando, erro, recarregar } = useRecurso<Funcionario>('funcionarios');
  const departamentos = useRecurso<Departamento>('departamentos');
  return (
    <PaginaLista<Funcionario>
      titulo="Funcionários"
      subtitulo="Equipe e responsáveis por departamento"
      novoRotulo="Novo funcionário"
      buscaDica="Buscar por nome"
      indicadores={indicadoresStatus('Total de funcionários', itens)}
      itens={itens}
      carregando={carregando}
      erro={erro || departamentos.erro}
      textoBusca={(f) => f.nome}
      filtros={filtrosStatus<Funcionario>()}
      colunas={[
        {
          titulo: 'Nome',
          render: (f) => (
            <span className="com-foto">
              {f.fotoUrl ? <img className="redonda" src={f.fotoUrl} alt="" /> : <span className="miniatura redonda">{iniciais(f.nome)}</span>}
              <b>{f.nome}</b>
            </span>
          ),
        },
        { titulo: 'Data de início', render: (f) => dataCurta(f.dataInicio) },
        {
          titulo: 'Responsável por',
          render: (f) => departamentos.itens.filter((d) => d.funcionarioId === f.id).map((d) => d.nome).join(', ') || '—',
        },
        { titulo: 'Status', render: (f) => <Status ativo={f.ativo} /> },
      ]}
      formulario={(item, fechar) => <FormFuncionario item={item} onFechar={fechar} onSalvo={recarregar} />}
    />
  );
}

function FormFuncionario({ item, onFechar, onSalvo }: { item: Funcionario | null; onFechar: () => void; onSalvo: () => Promise<void> }) {
  const [nome, setNome] = useState(item?.nome ?? '');
  const [dataInicio, setDataInicio] = useState(item?.dataInicio.slice(0, 10) ?? '');
  const [ativo, setAtivo] = useState(item?.ativo ?? true);
  const [foto, setFoto] = useState<File | null>(null);

  return (
    <Formulario
      titulo={item ? 'Editar funcionário' : 'Novo funcionário'}
      onFechar={onFechar}
      onSalvar={async () => {
        await salvar('funcionarios', comFoto({ nome: nome.trim(), dataInicio, ativo }, foto), item?.id);
        await onSalvo();
      }}
    >
      <FotoUpload rotulo="Foto do funcionário" arquivo={foto} atual={item?.fotoUrl ?? null} onChange={setFoto} />
      <Campo rotulo="Nome *">
        <input required maxLength={150} placeholder="Nome completo" value={nome} onChange={(e) => setNome(e.target.value)} />
      </Campo>
      <Campo rotulo="Data de início *">
        <input type="date" required value={dataInicio} onChange={(e) => setDataInicio(e.target.value)} />
      </Campo>
      <Interruptor marcado={ativo} onChange={setAtivo} />
    </Formulario>
  );
}
