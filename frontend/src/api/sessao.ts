export interface Sessao { token: string; nome: string }

const CHAVE = 'sessao';

export function lerSessao(): Sessao | null {
  const texto = localStorage.getItem(CHAVE) ?? sessionStorage.getItem(CHAVE);
  if (!texto) return null;
  try {
    return JSON.parse(texto) as Sessao;
  } catch {
    return null;
  }
}

export function limparSessao() {
  localStorage.removeItem(CHAVE);
  sessionStorage.removeItem(CHAVE);
}

export function salvarSessao(sessao: Sessao, lembrar: boolean) {
  limparSessao();
  (lembrar ? localStorage : sessionStorage).setItem(CHAVE, JSON.stringify(sessao));
}
