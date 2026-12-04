import { api } from './client';

export interface ResultadoCep {
  cep: string; logradouro: string; complemento: string; bairro: string; cidade: string; uf: string;
}

/** Consulta o CEP pela API (que usa ViaCEP/BrasilAPI). Rejeita com 404 se o CEP não existir. */
export async function buscarCep(cep: string, signal?: AbortSignal): Promise<ResultadoCep> {
  const { data } = await api.get<ResultadoCep>(`/enderecos/cep/${cep}`, { signal });
  return data;
}
