import { NavLink, Outlet } from 'react-router-dom';
import { useEffect } from 'react';
import { useAuth } from '../contexts/AuthContext';
import { useSaldo } from '../contexts/SaldoContext';
import styles from './Layout.module.css';

const navItems = [
  { to: '/pessoas', label: 'Pessoas' },
  { to: '/categorias', label: 'Categorias' },
  { to: '/transacoes', label: 'Transações' },
  { to: '/relatorios', label: 'Relatórios' },
];

export function Layout() {
  const { logout } = useAuth();
  const { saldoGeral, recarregarSaldo } = useSaldo();

  useEffect(() => {
    recarregarSaldo();
  }, [recarregarSaldo]);

  const fmt = (v: number) =>
    new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' }).format(v);

  return (
    <div className={styles.container}>
      <aside className={styles.sidebar}>
        <div className={styles.brand}>Financeiro</div>
        {saldoGeral !== null && (
          <div className={`${styles.saldoBadge} ${saldoGeral >= 0 ? styles.saldoPos : styles.saldoNeg}`}>
            <span className={styles.saldoLabel}>Saldo</span>
            <span className={styles.saldoValue}>{fmt(saldoGeral)}</span>
          </div>
        )}
        <nav className={styles.nav}>
          {navItems.map((item) => (
            <NavLink
              key={item.to}
              to={item.to}
              className={({ isActive }) =>
                `${styles.navLink} ${isActive ? styles.active : ''}`
              }
            >
              {item.label}
            </NavLink>
          ))}
        </nav>
        <button className={styles.logout} onClick={logout}>
          Sair
        </button>
      </aside>
      <main className={styles.main}>
        <Outlet />
      </main>
    </div>
  );
}
