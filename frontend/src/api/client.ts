import axios from 'axios';
import { lerSessao, limparSessao } from './sessao';

export const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL ?? 'http://localhost:5077/api',
  timeout: 15000,
});

api.interceptors.request.use((config) => {
  const token = lerSessao()?.token;
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

api.interceptors.response.use(undefined, (erro) => {
  // token expirado: volta para o login (menos quando o 401 vem do próprio login/verificação de código)
  if (axios.isAxiosError(erro) && erro.response?.status === 401 && !erro.config?.url?.startsWith('/auth/')) {
    limparSessao();
    window.location.assign('/login');
  }
  return Promise.reject(erro);
});

export function mensagemDeErro(erro: unknown): string {
  if (axios.isAxiosError(erro)) {
    if (!erro.response) return 'Não foi possível conectar ao servidor.';
    const dados = erro.response.data as { mensagem?: string; title?: string } | undefined;
    return dados?.mensagem ?? dados?.title ?? `Erro ${erro.response.status} no servidor.`;
  }
  return erro instanceof Error ? erro.message : 'Erro inesperado.';
}
