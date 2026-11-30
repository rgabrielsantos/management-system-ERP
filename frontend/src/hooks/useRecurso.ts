import { useCallback, useEffect, useState } from 'react';
import { mensagemDeErro } from '../api/client';
import { listar, type Recurso } from '../api/recursos';

export function useRecurso<T>(recurso: Recurso) {
  const [itens, setItens] = useState<T[]>([]);
  const [carregando, setCarregando] = useState(true);
  const [erro, setErro] = useState('');

  const recarregar = useCallback(async () => {
    try {
      setItens(await listar<T>(recurso));
      setErro('');
    } catch (e) {
      setErro(mensagemDeErro(e));
    } finally {
      setCarregando(false);
    }
  }, [recurso]);

  useEffect(() => {
    void recarregar();
  }, [recarregar]);

  return { itens, carregando, erro, recarregar };
}
