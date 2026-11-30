import { api } from './client';

export type Recurso = 'clientes' | 'produtos' | 'fornecedores' | 'funcionarios' | 'departamentos' | 'vendas';

export async function listar<T>(recurso: Recurso): Promise<T[]> {
  const { data } = await api.get<T[]>(`/${recurso}`);
  return data;
}

/** Cria (sem id) ou atualiza (com id). */
export async function salvar(recurso: Recurso, dados: object | FormData, id?: number) {
  if (id) await api.put(`/${recurso}/${id}`, dados);
  else await api.post(`/${recurso}`, dados);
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
