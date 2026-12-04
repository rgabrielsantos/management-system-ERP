import { useState } from 'react';
import { comFoto, salvar } from '../api/recursos';
import { CamposEndereco } from '../components/CamposEndereco';
import { Campo, FotoUpload, Formulario, Interruptor } from '../components/Formulario';
import { PaginaLista, filtrosStatus, indicadoresStatus } from '../components/PaginaLista';
import { Status } from '../components/ui';
import { useRecurso } from '../hooks/useRecurso';
import type { Departamento, Funcionario } from '../types';
import { enderecoForm, enderecoParaSalvar } from '../utils/endereco';
import { cidadeUf, dataCurta } from '../utils/format';

const iniciais = (nome: string) => nome.split(' ').slice(0, 2).map((p) => p[0]).join('');

export default function Funcionarios() {
  const { itens, carregando, erro, recarregar } = useRecurso<Funcionario>('funcionarios');
  const departamentos = useRecurso<Departamento>('departamentos');
  return (
    <PaginaLista<Funcionario>
      titulo="Funcionários"
      subtitulo="Equipe e responsáveis por departamento"
      novoRotulo="Novo funcionário"
      buscaDica="Buscar por nome ou cidade"
      indicadores={indicadoresStatus('Total de funcionários', itens)}
      itens={itens}
      carregando={carregando}
      erro={erro || departamentos.erro}
      textoBusca={(f) => `${f.nome} ${cidadeUf(f.endereco)}`}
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
        { titulo: 'Cidade', render: (f) => cidadeUf(f.endereco) },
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
  const [endereco, setEndereco] = useState(() => enderecoForm(item?.endereco));

  return (
    <Formulario
      titulo={item ? 'Editar funcionário' : 'Novo funcionário'}
      onFechar={onFechar}
      onSalvar={async () => {
        const dadosEndereco = enderecoParaSalvar(endereco);
        await salvar('funcionarios', comFoto({ nome: nome.trim(), dataInicio, ativo, endereco: dadosEndereco }, foto), item?.id);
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
      <CamposEndereco valor={endereco} onChange={setEndereco} />
      <Interruptor marcado={ativo} onChange={setAtivo} />
    </Formulario>
  );
}
