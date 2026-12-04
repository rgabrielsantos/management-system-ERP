export const moeda = (v: number) => v.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });

export const dataHora = (iso: string) =>
  new Date(iso).toLocaleString('pt-BR', { day: '2-digit', month: '2-digit', hour: '2-digit', minute: '2-digit' });

/** "2024-03-10" -> "10/03/2024", sem deslocar o dia por causa do fuso. */
export const dataCurta = (iso: string) => iso.slice(0, 10).split('-').reverse().join('/');

/** Data local no formato AAAA-MM-DD. */
export const chaveDia = (d: Date) =>
  `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`;

export const diasAtras = (n: number) => {
  const d = new Date();
  d.setDate(d.getDate() - n);
  return chaveDia(d);
};

export const soDigitos = (v: string) => v.replace(/\D/g, '');

export const cpfOculto = (cpf: string) => `***.${cpf.slice(3, 6)}.${cpf.slice(6, 9)}-**`;

export const cnpj = (v: string) => v.replace(/^(\w{2})(\w{3})(\w{3})(\w{4})(\w{2})$/, '$1.$2.$3/$4-$5');

export const cep = (v: string) => v.replace(/^(\d{5})(\d{3})$/, '$1-$2');

/** "Salvador/BA" ou "—" quando não há endereço. */
export const cidadeUf = (e: { cidade: string; uf: string } | null) => (e ? `${e.cidade}/${e.uf}` : '—');

export const semAcento = (v: string) => v.normalize('NFD').replace(/[̀-ͯ]/g, '').toLowerCase();
