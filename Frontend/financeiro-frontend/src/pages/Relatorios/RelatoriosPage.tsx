import { useEffect, useState } from 'react';
import toast from 'react-hot-toast';
import {
  BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, Legend, ResponsiveContainer
} from 'recharts';
import type { RelatorioGeral } from '../../types';
import { relatorioService } from '../../services/relatorioService';
import styles from './RelatoriosPage.module.css';

export function RelatoriosPage() {
  const [relatorio, setRelatorio] = useState<RelatorioGeral | null>(null);
  const [loading, setLoading] = useState(true);

  const carregar = async () => {
    setLoading(true);
    try {
      const data = await relatorioService.geral();
      setRelatorio(data);
    } catch {
      toast.error('Erro ao carregar relatório');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { carregar(); }, []);

  const fmt = (value: number) =>
    new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' }).format(value);

  if (loading) {
    return (
      <div>
        <h1 className={styles.title}>Relatórios</h1>
        <p className={styles.loading}>Carregando...</p>
      </div>
    );
  }

  if (!relatorio) return null;

  return (
    <div>
      <h1 className={styles.title}>Relatórios</h1>

      {/* Resumo geral */}
      <div className={styles.summaryGrid}>
        <div className={`${styles.summaryCard} ${styles.receita}`}>
          <span className={styles.summaryLabel}>Total Receitas</span>
          <span className={styles.summaryValue}>{fmt(relatorio.totalGeralReceitas)}</span>
        </div>
        <div className={`${styles.summaryCard} ${styles.despesa}`}>
          <span className={styles.summaryLabel}>Total Despesas</span>
          <span className={styles.summaryValue}>{fmt(relatorio.totalGeralDespesas)}</span>
        </div>
        <div className={`${styles.summaryCard} ${relatorio.saldoGeral >= 0 ? styles.saldoPositivo : styles.saldoNegativo}`}>
          <span className={styles.summaryLabel}>Saldo Geral</span>
          <span className={styles.summaryValue}>{fmt(relatorio.saldoGeral)}</span>
        </div>
      </div>

      {/* Gráfico por pessoa */}
      <h2 className={styles.sectionTitle}>Receitas x Despesas por Pessoa</h2>
      <div className={styles.chartWrapper}>
        <ResponsiveContainer width="100%" height={280}>
          <BarChart
            data={relatorio.pessoas.map((p) => ({
              nome: p.nome,
              Receitas: p.totalReceitas,
              Despesas: p.totalDespesas,
            }))}
            margin={{ top: 8, right: 24, left: 16, bottom: 8 }}
          >
            <CartesianGrid strokeDasharray="3 3" stroke="#e5e7eb" />
            <XAxis dataKey="nome" tick={{ fontSize: 13, fill: '#6b7280' }} />
            <YAxis tick={{ fontSize: 12, fill: '#6b7280' }} tickFormatter={(v) => `R$${v}`} />
            <Tooltip
              formatter={(value: number) =>
                new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' }).format(value)
              }
            />
            <Legend />
            <Bar dataKey="Receitas" fill="#16a34a" radius={[4, 4, 0, 0]} />
            <Bar dataKey="Despesas" fill="#dc2626" radius={[4, 4, 0, 0]} />
          </BarChart>
        </ResponsiveContainer>
      </div>

      {/* Por pessoa */}
      <h2 className={styles.sectionTitle}>Detalhamento por Pessoa</h2>
      {relatorio.pessoas.length === 0 ? (
        <p className={styles.empty}>Nenhum dado disponível.</p>
      ) : (
        <div className={styles.tableWrapper}>
          <table className={styles.table}>
            <thead>
              <tr>
                <th>Pessoa</th>
                <th>Receitas</th>
                <th>Despesas</th>
                <th>Saldo</th>
              </tr>
            </thead>
            <tbody>
              {relatorio.pessoas.map((p) => (
                <tr key={p.pessoaId}>
                  <td>{p.nome}</td>
                  <td className={styles.receitaText}>{fmt(p.totalReceitas)}</td>
                  <td className={styles.despesaText}>{fmt(p.totalDespesas)}</td>
                  <td className={p.saldo >= 0 ? styles.receitaText : styles.despesaText}>
                    {fmt(p.saldo)}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}
