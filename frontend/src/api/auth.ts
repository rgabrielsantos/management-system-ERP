import axios from 'axios';
import { api, mensagemDeErro } from './client';
import type { Sessao } from './sessao';

/** Login em duas etapas só quando o backend exige o código por e-mail (Auth:Exigir2FA). */
export type ResultadoLogin =
  | { exigeCodigo: true; email: string }
  | { exigeCodigo: false; sessao: Sessao };

interface RespostaAuth {
  token?: string;
  nome?: string;
  email?: string;
  exigeCodigo?: boolean;
}

function sessaoDe(dados: RespostaAuth, emailPadrao: string): Sessao {
  if (!dados.token) throw new Error('Resposta de login inválida: o servidor não devolveu o token.');
  return { token: dados.token, nome: dados.nome || emailPadrao };
}

export async function login(email: string, senha: string): Promise<ResultadoLogin> {
  try {
    const { data } = await api.post<RespostaAuth>('/auth/login', { email, senha });
    if (data.exigeCodigo) return { exigeCodigo: true, email: data.email ?? email };
    return { exigeCodigo: false, sessao: sessaoDe(data, email) };
  } catch (erro) {
    if (!axios.isAxiosError(erro)) throw erro;
    if (erro.response?.status === 401) throw new Error('E-mail ou senha inválidos.');
    throw new Error(mensagemDeErro(erro));
  }
}

export async function verificarCodigo(email: string, codigo: string): Promise<Sessao> {
  try {
    const { data } = await api.post<RespostaAuth>('/auth/verificar-codigo', { email, codigo });
    return sessaoDe(data, email);
  } catch (erro) {
    if (!axios.isAxiosError(erro)) throw erro;
    if (erro.response?.status === 401) throw new Error('Código inválido ou expirado.');
    throw new Error(mensagemDeErro(erro));
  }
}
