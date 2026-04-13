import { createContext, useContext, useState, useCallback, type ReactNode } from 'react';
import { relatorioService } from '../services/relatorioService';

interface SaldoContextData {
  saldoGeral: number | null;
  recarregarSaldo: () => void;
}

const SaldoContext = createContext<SaldoContextData>({} as SaldoContextData);

export function SaldoProvider({ children }: { children: ReactNode }) {
  const [saldoGeral, setSaldoGeral] = useState<number | null>(null);

  const recarregarSaldo = useCallback(async () => {
    try {
      const data = await relatorioService.geral();
      setSaldoGeral(data.saldoGeral);
    } catch {
      // silencioso — não interrompe a navegação
    }
  }, []);

  return (
    <SaldoContext.Provider value={{ saldoGeral, recarregarSaldo }}>
      {children}
    </SaldoContext.Provider>
  );
}

export function useSaldo(): SaldoContextData {
  return useContext(SaldoContext);
}
