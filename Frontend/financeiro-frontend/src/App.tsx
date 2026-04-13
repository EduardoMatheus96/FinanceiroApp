import { BrowserRouter } from 'react-router-dom';
import { AuthProvider } from './contexts/AuthContext';
import { SaldoProvider } from './contexts/SaldoContext';
import { AppRoutes } from './routes/AppRoutes';

function App() {
  return (
    <BrowserRouter>
      <AuthProvider>
        <SaldoProvider>
          <AppRoutes />
        </SaldoProvider>
      </AuthProvider>
    </BrowserRouter>
  );
}

export default App;
