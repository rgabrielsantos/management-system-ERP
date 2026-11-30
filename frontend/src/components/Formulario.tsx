import { useEffect, useMemo, useState, type FormEvent, type ReactNode } from 'react';
import { mensagemDeErro } from '../api/client';

interface Props {
  titulo: string;
  acao?: string;
  onFechar: () => void;
  onSalvar: () => Promise<void>;
  children: ReactNode;
}

/** Janela de cadastro/edição. No celular ocupa a tela inteira. */
export function Formulario({ titulo, acao = 'Salvar', onFechar, onSalvar, children }: Props) {
  const [erro, setErro] = useState('');
  const [salvando, setSalvando] = useState(false);

  useEffect(() => {
    const tecla = (e: KeyboardEvent) => e.key === 'Escape' && onFechar();
    window.addEventListener('keydown', tecla);
    return () => window.removeEventListener('keydown', tecla);
  }, [onFechar]);

  async function enviar(e: FormEvent) {
    e.preventDefault();
    setErro('');
    setSalvando(true);
    try {
      await onSalvar();
      onFechar();
    } catch (falha) {
      setErro(mensagemDeErro(falha));
      setSalvando(false);
    }
  }

  return (
    <div className="fundo-janela">
      <form className="janela" onSubmit={enviar} role="dialog" aria-modal="true" aria-label={titulo}>
        <header>
          <div>
            <h2>{titulo}</h2>
            <p className="so-celular">Preencha os dados</p>
          </div>
          <button type="button" className="fechar" onClick={onFechar} aria-label="Fechar">
            <span className="so-computador">✕</span><span className="so-celular">‹</span>
          </button>
        </header>
        <div className="campos">{children}</div>
        {erro && <div className="alerta" role="alert">{erro}</div>}
        <footer>
          <button type="button" className="botao secundario" onClick={onFechar}>Cancelar</button>
          <button type="submit" className="botao" disabled={salvando}>{salvando ? 'Salvando...' : acao}</button>
        </footer>
      </form>
    </div>
  );
}

export function Campo({ rotulo, metade, children }: { rotulo: string; metade?: boolean; children: ReactNode }) {
  return (
    <label className={`campo ${metade ? 'metade' : ''}`}>
      <span>{rotulo}</span>
      {children}
    </label>
  );
}

export function Interruptor({ marcado, onChange }: { marcado: boolean; onChange: (v: boolean) => void }) {
  return (
    <label className="interruptor">
      <input type="checkbox" role="switch" checked={marcado} onChange={(e) => onChange(e.target.checked)} />
      Ativo
    </label>
  );
}

const TIPOS = ['image/jpeg', 'image/png'];
const LIMITE = 2 * 1024 * 1024;

export function FotoUpload({ rotulo, arquivo, atual, onChange }: {
  rotulo: string; arquivo: File | null; atual: string | null; onChange: (f: File | null) => void;
}) {
  const [erro, setErro] = useState('');
  const previa = useMemo(() => (arquivo ? URL.createObjectURL(arquivo) : null), [arquivo]);
  useEffect(() => () => { if (previa) URL.revokeObjectURL(previa); }, [previa]);

  function escolher(f: File | undefined) {
    if (!f) return;
    if (!TIPOS.includes(f.type)) return setErro('Use uma imagem JPG ou PNG.');
    if (f.size > LIMITE) return setErro('A imagem passa de 2 MB.');
    setErro('');
    onChange(f);
  }

  const imagem = previa ?? atual;
  return (
    <div className="upload">
      <span className="upload-rotulo">{rotulo}</span>
      <div
        className="upload-area"
        onDragOver={(e) => e.preventDefault()}
        onDrop={(e) => { e.preventDefault(); escolher(e.dataTransfer.files[0]); }}
      >
        {imagem ? <img src={imagem} alt="Pré-visualização" /> : <><span className="upload-icone">📷</span><b className="so-computador">Arraste a foto aqui</b></>}
        <label className="botao so-celular">
          Tirar foto
          <input type="file" accept="image/jpeg,image/png" capture="environment" onChange={(e) => escolher(e.target.files?.[0])} />
        </label>
        <label className="botao secundario">
          <span className="so-computador">Escolher arquivo</span>
          <span className="so-celular">Escolher da galeria</span>
          <input type="file" accept="image/jpeg,image/png" onChange={(e) => escolher(e.target.files?.[0])} />
        </label>
      </div>
      <small className={erro ? 'texto-erro' : ''}>{erro || 'JPG ou PNG, até 2 MB'}</small>
    </div>
  );
}
