// Campos conforme o banco_diagrama.sql (em camelCase, como o .NET devolve em JSON).
export interface Endereco {
  id?: number; cep: string; logradouro: string; numero: string; complemento: string | null;
  bairro: string; cidade: string; uf: string;
}

export interface Cliente {
  id: number; nome: string; cpf: string; email: string | null; ativo: boolean; endereco: Endereco | null;
}

export interface Produto {
  id: number; nome: string; preco: number; estoque: number; ativo: boolean;
  fornecedorId: number | null; fotoUrl: string | null;
}

export interface Fornecedor {
  id: number; nome: string; cnpj: string; telefone: string | null; email: string | null;
  ativo: boolean; dataCadastro?: string; endereco: Endereco | null;
}

export interface Funcionario {
  id: number; nome: string; dataInicio: string; ativo: boolean; fotoUrl: string | null; endereco: Endereco | null;
}

export interface Departamento { id: number; nome: string; descricao: string | null; funcionarioId: number; ativo: boolean }

/** Resposta ao registrar uma venda: diz o que aconteceu com o comprovante por e-mail. */
export interface VendaRegistrada {
  id: number;
  emailComprovante: 'enviando' | 'sem-email' | 'desativado' | 'fila-cheia' | null;
  emailDestino: string | null;
}

export interface Venda {
  id: number; clienteId: number; produtoId: number; quantidade: number; valorFinal: number; dataVenda: string;
}
