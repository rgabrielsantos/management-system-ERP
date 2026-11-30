import { useEffect, useRef, useState } from 'react';
import { moeda } from '../utils/format';

export interface Ponto { rotulo: string; valor: number }

const ALTURA = 220;
const M = { esquerda: 48, direita: 16, topo: 28, base: 28 };

export function GraficoLinha({ pontos }: { pontos: Ponto[] }) {
  const caixa = useRef<HTMLDivElement>(null);
  const [largura, setLargura] = useState(600);
  const [foco, setFoco] = useState<number | null>(null);

  useEffect(() => {
    const observador = new ResizeObserver(([e]) => setLargura(e.contentRect.width));
    observador.observe(caixa.current!);
    return () => observador.disconnect();
  }, []);

  const maior = Math.max(...pontos.map((p) => p.valor), 1);
  const base = 10 ** Math.floor(Math.log10(maior));
  const teto = Math.ceil(maior / base) * base;
  const util = largura - M.esquerda - M.direita;
  const x = (i: number) => M.esquerda + (pontos.length > 1 ? (i * util) / (pontos.length - 1) : util / 2);
  const y = (v: number) => ALTURA - M.base - (v / teto) * (ALTURA - M.base - M.topo);
  const passo = Math.max(1, Math.ceil((pontos.length * 56) / util));
  const linha = pontos.map((p, i) => `${i ? 'L' : 'M'}${x(i)} ${y(p.valor)}`).join(' ');
  const ativo = foco !== null && foco < pontos.length ? foco : null;

  return (
    <div ref={caixa} className="grafico">
      <svg
        width={largura}
        height={ALTURA}
        role="img"
        aria-label="Gráfico de linhas das vendas no período"
        onPointerLeave={() => setFoco(null)}
        onPointerMove={(e) => {
          const px = e.clientX - e.currentTarget.getBoundingClientRect().left;
          const i = Math.round(((px - M.esquerda) / util) * (pontos.length - 1));
          setFoco(Math.min(pontos.length - 1, Math.max(0, i)));
        }}
      >
        {[0, 0.5, 1].map((f) => (
          <g key={f}>
            <line x1={M.esquerda} x2={largura - M.direita} y1={y(teto * f)} y2={y(teto * f)} className="grade" />
            <text x={M.esquerda - 8} y={y(teto * f) + 4} textAnchor="end">{(teto * f).toLocaleString('pt-BR')}</text>
          </g>
        ))}
        <path d={`${linha} L${x(pontos.length - 1)} ${y(0)} L${x(0)} ${y(0)} Z`} className="area" />
        <path d={linha} className="linha" />
        {pontos.map((p, i) => (
          <g key={p.rotulo}>
            {pontos.length <= 12 && <circle cx={x(i)} cy={y(p.valor)} r={4.5} className="ponto" />}
            {(pontos.length - 1 - i) % passo === 0 && <text x={x(i)} y={ALTURA - 8} textAnchor="middle">{p.rotulo}</text>}
          </g>
        ))}
        {ativo !== null && (
          <>
            <line x1={x(ativo)} x2={x(ativo)} y1={M.topo} y2={y(0)} className="mira" />
            <circle cx={x(ativo)} cy={y(pontos[ativo].valor)} r={5.5} className="ponto destaque" />
          </>
        )}
      </svg>
      {ativo !== null && (
        <div className="dica" style={{ left: Math.min(Math.max(x(ativo), 70), largura - 70) }}>
          {pontos[ativo].rotulo}: <b>{moeda(pontos[ativo].valor)}</b>
        </div>
      )}
    </div>
  );
}
