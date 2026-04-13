import api from './api';
import type { RelatorioGeral } from '../types';

export const relatorioService = {
  geral: async (): Promise<RelatorioGeral> => {
    const response = await api.get<RelatorioGeral>('/relatorios/por-pessoa');
    return response.data;
  },
};
