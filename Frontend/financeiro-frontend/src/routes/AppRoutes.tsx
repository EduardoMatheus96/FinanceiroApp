import { Routes, Route, Navigate } from 'react-router-dom';
import { Layout } from '../components/Layout';
import { PrivateRoute } from './PrivateRoute';
import { LoginPage } from '../pages/Login/LoginPage';
import { PessoasPage } from '../pages/Pessoas/PessoasPage';
import { CategoriasPage } from '../pages/Categorias/CategoriasPage';
import { TransacoesPage } from '../pages/Transacoes/TransacoesPage';
import { RelatoriosPage } from '../pages/Relatorios/RelatoriosPage';

export function AppRoutes() {
  return (
    <Routes>
      <Route path="/login" element={<LoginPage />} />
      <Route
        path="/"
        element={
          <PrivateRoute>
            <Layout />
          </PrivateRoute>
        }
      >
        <Route index element={<Navigate to="/pessoas" replace />} />
        <Route path="pessoas" element={<PessoasPage />} />
        <Route path="categorias" element={<CategoriasPage />} />
        <Route path="transacoes" element={<TransacoesPage />} />
        <Route path="relatorios" element={<RelatoriosPage />} />
      </Route>
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  );
}
