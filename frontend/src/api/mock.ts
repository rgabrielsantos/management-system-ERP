// Dados de demonstração, usados só em desenvolvimento com VITE_USE_MOCK=true.
// Não fazem parte do sistema real: apague este arquivo quando a API estiver pronta.
import type { AxiosAdapter, InternalAxiosRequestConfig } from 'axios';
import { api } from './client';

type Linha = Record<string, unknown> & { id: number };

function dia(atras: number, hora = 9, minuto = 0) {
  const d = new Date();
  d.setDate(d.getDate() - atras);
  d.setHours(hora, minuto, 0, 0);
  // se a hora ainda não chegou hoje, usa o momento atual
  return (d > new Date() ? new Date() : d).toISOString();
}

const nomes = ['Ana Souza', 'Beatriz Rocha', 'Carlos Lima', 'João Pereira', 'Lucas Dias', 'Mariana Alves'];
const produtos: [string, number, number][] = [
  ['Cabo HDMI 2 m', 29.9, 2], ['Mouse sem fio', 69.9, 3], ['Teclado USB', 89.9, 5],
  ['Fone de ouvido', 119.9, 6], ['Webcam HD', 159.9, 9], ['Monitor 24 pol.', 799, 14],
];
const fornecedores = ['Alfa Informática', 'Beta Distribuidora', 'Delta Eletrônicos'];
const funcionarios = ['André Silva', 'Camila Reis', 'Diego Santos', 'Fernanda Melo'];

const banco: Record<string, Linha[]> = {
  clientes: nomes.map((nome, i) => ({
    id: i + 1, nome, cpf: String(10020030000 + i * 111), email: `cliente${i + 1}@exemplo.com`, ativo: i !== 4,
  })),
  fornecedores: fornecedores.map((nome, i) => ({
    id: i + 1, nome, cnpj: String(i + 1).repeat(14), telefone: `(71) 90000-000${i + 1}`,
    email: `fornecedor${i + 1}@exemplo.com`, ativo: true,
  })),
  produtos: produtos.map(([nome, preco, estoque], i) => ({
    id: i + 1, nome, preco, estoque, ativo: true, fornecedorId: (i % 3) + 1, fotoUrl: null,
  })),
  funcionarios: funcionarios.map((nome, i) => ({ id: i + 1, nome, dataInicio: `2024-0${i + 2}-10`, ativo: true, fotoUrl: null })),
  departamentos: ['Vendas', 'Estoque', 'Compras'].map((nome, i) => ({
    id: i + 1, nome, descricao: `Setor de ${nome.toLowerCase()}`, funcionarioId: i + 1, ativo: true,
  })),
  vendas: Array.from({ length: 190 }, (_, i) => {
    const p = i % produtos.length;
    const quantidade = (i % 3) + 1;
    const atras = i < 150 ? Math.floor(i / 5) : 30 + (i - 150) * 8; // 5 por dia no último mês
    return {
      id: i + 1, clienteId: (i % nomes.length) + 1, produtoId: p + 1, quantidade,
      valorFinal: Number((produtos[p][1] * quantidade).toFixed(2)), dataVenda: dia(atras, 7 + (i % 3), (i * 7) % 60),
    };
  }),
};

function corpo(config: InternalAxiosRequestConfig): Record<string, unknown> {
  if (!(config.data instanceof FormData)) return JSON.parse((config.data as string) || '{}');
  const objeto: Record<string, unknown> = {};
  config.data.forEach((valor, chave) => {
    if (valor instanceof File) objeto.fotoUrl = URL.createObjectURL(valor);
    else if (valor === 'true' || valor === 'false') objeto[chave] = valor === 'true';
    else if (['preco', 'estoque', 'fornecedorId'].includes(chave)) objeto[chave] = Number(valor);
    else objeto[chave] = valor;
  });
  return objeto;
}

const adaptador: AxiosAdapter = async (config) => {
  const responder = (data: unknown) => ({ data, status: 200, statusText: 'OK', headers: {}, config });
  const [, recurso, id] = (config.url ?? '').split('/');
  if (recurso === 'auth') return responder({ token: 'demonstracao', nome: 'Gabriel' });

  const tabela = banco[recurso];
  if (config.method === 'get') return responder(structuredClone(tabela));

  const dados = corpo(config);
  if (config.method === 'put') {
    const i = tabela.findIndex((l) => l.id === Number(id));
    tabela[i] = { ...tabela[i], ...dados };
    return responder(tabela[i]);
  }
  const novo: Linha = { fotoUrl: null, ...dados, id: Math.max(0, ...tabela.map((l) => l.id)) + 1 };
  if (recurso === 'vendas') {
    novo.dataVenda = new Date().toISOString();
    const produto = banco.produtos.find((p) => p.id === novo.produtoId)!;
    produto.estoque = (produto.estoque as number) - (novo.quantidade as number);
  }
  tabela.push(novo);
  return responder(novo);
};

export function ativarMock() {
  api.defaults.adapter = adaptador;
}
