import type { Endereco } from '../types';

/** Estado do formulário: tudo texto, para os inputs controlados. */
export interface EnderecoForm {
  cep: string; logradouro: string; numero: string; complemento: string; bairro: string; cidade: string; uf: string;
}

export const enderecoForm = (e: Endereco | null | undefined): EnderecoForm => ({
  cep: e?.cep ?? '',
  logradouro: e?.logradouro ?? '',
  numero: e?.numero ?? '',
  complemento: e?.complemento ?? '',
  bairro: e?.bairro ?? '',
  cidade: e?.cidade ?? '',
  uf: e?.uf ?? '',
});

/**
 * Converte o formulário no que a API espera. O endereço é opcional:
 * tudo em branco vira null; preenchido pela metade gera erro.
 */
export function enderecoParaSalvar(f: EnderecoForm): Endereco | null {
  const v = Object.fromEntries(Object.entries(f).map(([k, x]) => [k, x.trim()])) as unknown as EnderecoForm;
  if (Object.values(v).every((x) => x === '')) return null;

  if (v.cep.length !== 8) throw new Error('O CEP precisa ter 8 números.');
  const faltando = (
    [['logradouro', 'logradouro'], ['numero', 'número'], ['bairro', 'bairro'], ['cidade', 'cidade'], ['uf', 'UF']] as const
  ).filter(([k]) => !v[k]).map(([, nome]) => nome);
  if (faltando.length) throw new Error(`Complete o endereço: falta ${faltando.join(', ')}. Ou deixe todos os campos em branco.`);

  return { ...v, complemento: v.complemento || null };
}
