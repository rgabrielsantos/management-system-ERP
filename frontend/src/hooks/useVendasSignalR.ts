import { useEffect, useState } from 'react';
import * as signalR from '@microsoft/signalr';

export function useVendasSignalR(onNovaVenda: (venda: any) => void) {
    const [connected, setConnected] = useState(false);

    useEffect(() => {
        // Ajuste 'token' conforme o nome que você usa no localStorage/sessionStorage
        const token = localStorage.getItem('token'); 
        if (!token) return;

        const apiUrl = import.meta.env.VITE_API_URL || 'http://localhost:5077';
        
        const connection = new signalR.HubConnectionBuilder()
            // O token deve ser passado na query string para o [Authorize] funcionar
            .withUrl(`${apiUrl}/hubs/vendas?access_token=${encodeURIComponent(token)}`)
            .withAutomaticReconnect()
            .build();

        connection.on('NovaVendaRegistrada', (venda) => {
            console.log('🔔 Nova venda recebida via SignalR:', venda);
            onNovaVenda(venda);
        });

        connection.start()
            .then(() => {
                console.log('✅ Conectado ao SignalR Hub (Vendas)');
                setConnected(true);
            })
            .catch((err) => {
                console.error('❌ Erro ao conectar ao SignalR Hub:', err);
                setConnected(false);
            });

        // Limpeza ao desmontar o componente
        return () => {
            connection.stop();
        };
    }, [onNovaVenda]);

    return connected;
}