import axios from 'axios';
import { api } from './client';

/** Lê o nome do arquivo do cabeçalho Content-Disposition (o .NET manda filename e filename*). */
function nomeDoArquivo(cabecalho: string | undefined, padrao: string): string {
  if (!cabecalho) return padrao;
  const utf8 = /filename\*=UTF-8''([^;]+)/i.exec(cabecalho);
  if (utf8) return decodeURIComponent(utf8[1].trim());
  const simples = /filename="?([^";]+)"?/i.exec(cabecalho);
  return simples ? simples[1].trim() : padrao;
}

/**
 * Baixa um arquivo gerado pela API (Excel, PDF...). Usa o axios para levar o
 * token de login, que um link comum não enviaria.
 */
export async function baixarArquivo(caminho: string, params: Record<string, string | undefined>, nomePadrao: string) {
  try {
    const resposta = await api.get<Blob>(caminho, { params, responseType: 'blob', timeout: 60000 });
    const url = URL.createObjectURL(resposta.data);
    const link = document.createElement('a');
    link.href = url;
    link.download = nomeDoArquivo(resposta.headers['content-disposition'] as string | undefined, nomePadrao);
    document.body.appendChild(link);
    link.click();
    link.remove();
    // dá tempo do navegador começar o download antes de liberar a memória
    setTimeout(() => URL.revokeObjectURL(url), 10000);
  } catch (erro) {
    // Com responseType 'blob' a mensagem de erro da API também chega como Blob: converte para JSON.
    if (axios.isAxiosError(erro) && erro.response?.data instanceof Blob) {
      try {
        erro.response.data = JSON.parse(await erro.response.data.text());
      } catch {
        // corpo não era JSON: mensagemDeErro usa o status
      }
    }
    throw erro;
  }
}
