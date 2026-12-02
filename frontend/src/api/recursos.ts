import { api } from './client';

export type Recurso = 'clientes' | 'produtos' | 'fornecedores' | 'funcionarios' | 'departamentos' | 'vendas';
export const VENDAS_ATUALIZADAS = 'vendas-atualizadas';

export async function listar<T>(recurso: Recurso): Promise<T[]> {
  const { data } = await api.get<T[]>(`/${recurso}`);
  return data;
}

/** Cria (sem id) ou atualiza (com id). */
export async function salvar(recurso: Recurso, dados: object | FormData, id?: number) {
  if (id) await api.put(`/${recurso}/${id}`, dados);
  else await api.post(`/${recurso}`, dados);

  if (recurso === 'vendas') {
    window.dispatchEvent(new Event(VENDAS_ATUALIZADAS));
    try {
      localStorage.setItem(VENDAS_ATUALIZADAS, String(Date.now()));
    } catch {
      // O evento local continua funcionando quando o armazenamento estiver indisponível.
    }
  }
}

/** Monta o multipart/form-data usado por produtos e funcionários (foto opcional). */
export function comFoto(dados: object, foto: File | null): FormData {
  const form = new FormData();
  Object.entries(dados).forEach(([chave, valor]) => {
    if (valor !== null && valor !== undefined) form.append(chave, String(valor));
  });
  if (foto) form.append('foto', foto);
  return form;
}
