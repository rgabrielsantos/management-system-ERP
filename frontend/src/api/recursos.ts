import { api } from './client';

export type Recurso = 'clientes' | 'produtos' | 'fornecedores' | 'funcionarios' | 'departamentos' | 'vendas';
export const VENDAS_ATUALIZADAS = 'vendas-atualizadas';

export async function listar<T>(recurso: Recurso): Promise<T[]> {
  const { data } = await api.get<T[]>(`/${recurso}`);
  return data;
}

/** Cria (sem id) ou atualiza (com id). Devolve o que a API respondeu. */
export async function salvar<T = unknown>(recurso: Recurso, dados: object | FormData, id?: number): Promise<T> {
  const { data } = id ? await api.put<T>(`/${recurso}/${id}`, dados) : await api.post<T>(`/${recurso}`, dados);

  if (recurso === 'vendas') {
    window.dispatchEvent(new Event(VENDAS_ATUALIZADAS));
    try {
      localStorage.setItem(VENDAS_ATUALIZADAS, String(Date.now()));
    } catch {
      // O evento local continua funcionando quando o armazenamento estiver indisponível.
    }
  }
  return data;
}

/**
 * Monta o multipart/form-data usado por produtos e funcionários (foto opcional).
 * Objetos aninhados viram "objeto.campo" (ex.: endereco.cep), como o ASP.NET espera.
 */
export function comFoto(dados: object, foto: File | null): FormData {
  const form = new FormData();
  const adicionar = (prefixo: string, valor: unknown) => {
    if (valor === null || valor === undefined) return;
    if (typeof valor === 'object') {
      Object.entries(valor).forEach(([chave, v]) => adicionar(`${prefixo}.${chave}`, v));
    } else {
      form.append(prefixo, String(valor));
    }
  };
  Object.entries(dados).forEach(([chave, valor]) => adicionar(chave, valor));
  if (foto) form.append('foto', foto);
  return form;
}
