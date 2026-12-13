import { useEffect, useState } from 'react';
import * as signalR from '@microsoft/signalr';
import { lerSessao } from '../api/sessao';

// VITE_API_URL termina em /api; o hub fica na raiz do servidor (/hubs/vendas)
const URL_BASE = (import.meta.env.VITE_API_URL ?? 'http://localhost:5077/api').replace(/\/api\/?$/, '');

export function useVendasSignalR(onNovaVenda: (venda: unknown) => void) {
  const [connected, setConnected] = useState(false);

  useEffect(() => {
    const token = lerSessao()?.token;
    if (!token) return;

    let ativo = true;
    const connection = new signalR.HubConnectionBuilder()
      .withUrl(`${URL_BASE}/hubs/vendas`, { accessTokenFactory: () => token })
      .withAutomaticReconnect()
      .configureLogging(signalR.LogLevel.Warning)
      .build();

    connection.on('NovaVendaRegistrada', (venda) => onNovaVenda(venda));
    connection.onclose(() => ativo && setConnected(false));
    connection.onreconnected(() => ativo && setConnected(true));

    // O timeout evita a conexão "fantasma" do StrictMode: se a tela desmontar
    // antes de 0 ms, o cleanup cancela e a conexão nem chega a começar.
    const inicio = setTimeout(() => {
      connection.start()
        .then(() => { if (ativo) setConnected(true); })
        .catch(() => { if (ativo) setConnected(false); });
    }, 0);

    return () => {
      ativo = false;
      clearTimeout(inicio);
      void connection.stop();
    };
  }, [onNovaVenda]);

  return connected;
}