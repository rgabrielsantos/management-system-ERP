import axios from 'axios';
import { api, mensagemDeErro } from './client';
import type { Sessao } from './sessao';

export async function login(email: string, senha: string): Promise<Sessao> {
  try {
    const { data } = await api.post<Sessao>('/auth/login', { email, senha });
    return data;
  } catch (erro) {
    if (axios.isAxiosError(erro) && erro.response?.status === 401) throw new Error('E-mail ou senha inválidos.');
    throw new Error(mensagemDeErro(erro));
  }
}
