import axios from 'axios';
import { useEffect, useRef, useState, type Dispatch, type SetStateAction } from 'react';
import { mensagemDeErro } from '../api/client';
import { buscarCep } from '../api/enderecos';
import { enderecoForm, type EnderecoForm } from '../utils/endereco';
import { cep as formatarCep, soDigitos } from '../utils/format';
import { Campo } from './Formulario';

const UFS = [
  'AC', 'AL', 'AP', 'AM', 'BA', 'CE', 'DF', 'ES', 'GO', 'MA', 'MT', 'MS', 'MG', 'PA',
  'PB', 'PR', 'PE', 'PI', 'RJ', 'RN', 'RS', 'RO', 'RR', 'SC', 'SP', 'SE', 'TO',
];

type Situacao = { tipo: 'ocioso' | 'buscando' | 'ok' | 'erro'; texto: string };

/**
 * Campos de endereço com busca de CEP: ao digitar os 8 números, preenche
 * logradouro, bairro, cidade e UF e leva o cursor para o número.
 * Deve ficar dentro de <Formulario> (os campos entram na grade dele).
 */
export function CamposEndereco({ valor, onChange }: { valor: EnderecoForm; onChange: Dispatch<SetStateAction<EnderecoForm>> }) {
  const [situacao, setSituacao] = useState<Situacao>({ tipo: 'ocioso', texto: 'Digite o CEP para preencher o endereço.' });
  const pedido = useRef<AbortController | null>(null);
  const numeroRef = useRef<HTMLInputElement>(null);
  const logradouroRef = useRef<HTMLInputElement>(null);

  useEffect(() => () => pedido.current?.abort(), []);

  const alterar = (campo: keyof EnderecoForm, texto: string) => onChange((atual) => ({ ...atual, [campo]: texto }));

  async function consultar(cep: string) {
    pedido.current?.abort();
    const controle = new AbortController();
    pedido.current = controle;
    setSituacao({ tipo: 'buscando', texto: 'Buscando CEP...' });

    try {
      const r = await buscarCep(cep, controle.signal);
      // Atualização funcional: não perde o que foi digitado durante a busca.
      onChange((atual) => ({
        ...atual,
        logradouro: r.logradouro || atual.logradouro,
        bairro: r.bairro || atual.bairro,
        cidade: r.cidade,
        uf: r.uf,
        complemento: atual.complemento || r.complemento,
      }));
      setSituacao({ tipo: 'ok', texto: `${r.cidade}/${r.uf}` });
      // CEP geral de cidade pequena não traz rua: o cursor vai para o logradouro.
      (r.logradouro ? numeroRef : logradouroRef).current?.focus();
    } catch (e) {
      if (axios.isCancel(e)) return;
      setSituacao({ tipo: 'erro', texto: mensagemDeErro(e) });
    }
  }

  function digitarCep(texto: string) {
    const digitos = soDigitos(texto).slice(0, 8);
    alterar('cep', digitos);
    if (digitos.length === 8 && digitos !== valor.cep) void consultar(digitos);
    else if (digitos.length < 8) {
      pedido.current?.abort();
      setSituacao({ tipo: 'ocioso', texto: 'Digite o CEP para preencher o endereço.' });
    }
  }

  const preenchido = Object.values(valor).some((x) => x.trim() !== '');

  return (
    <>
      <div className="secao-form">
        <span>Endereço <small>(opcional)</small></span>
        {preenchido && (
          <button type="button" className="link" onClick={() => { pedido.current?.abort(); onChange(enderecoForm(null)); }}>
            Remover endereço
          </button>
        )}
      </div>
      <Campo rotulo="CEP" metade>
        <input inputMode="numeric" autoComplete="postal-code" placeholder="00000-000" value={formatarCep(valor.cep)}
          onChange={(e) => digitarCep(e.target.value)} aria-describedby="cep-situacao" />
        <small id="cep-situacao" className={situacao.tipo === 'erro' ? 'texto-erro' : ''} aria-live="polite">
          {situacao.texto}
          {situacao.tipo === 'erro' && valor.cep.length === 8 && (
            <> <button type="button" className="link" onClick={() => void consultar(valor.cep)}>Tentar de novo</button></>
          )}
        </small>
      </Campo>
      <Campo rotulo="UF" metade>
        <select value={valor.uf} onChange={(e) => alterar('uf', e.target.value)}>
          <option value="">Selecione</option>
          {UFS.map((uf) => <option key={uf}>{uf}</option>)}
        </select>
      </Campo>
      <Campo rotulo="Logradouro">
        <input ref={logradouroRef} maxLength={150} autoComplete="address-line1" placeholder="Rua, avenida..."
          value={valor.logradouro} onChange={(e) => alterar('logradouro', e.target.value)} />
      </Campo>
      <Campo rotulo="Número" metade>
        <input ref={numeroRef} maxLength={10} placeholder="Ex.: 120 ou S/N" value={valor.numero}
          onChange={(e) => alterar('numero', e.target.value)} />
      </Campo>
      <Campo rotulo="Complemento" metade>
        <input maxLength={100} autoComplete="address-line2" placeholder="Apto, bloco, sala..." value={valor.complemento}
          onChange={(e) => alterar('complemento', e.target.value)} />
      </Campo>
      <Campo rotulo="Bairro" metade>
        <input maxLength={100} value={valor.bairro} onChange={(e) => alterar('bairro', e.target.value)} />
      </Campo>
      <Campo rotulo="Cidade" metade>
        <input maxLength={100} autoComplete="address-level2" value={valor.cidade} onChange={(e) => alterar('cidade', e.target.value)} />
      </Campo>
    </>
  );
}
