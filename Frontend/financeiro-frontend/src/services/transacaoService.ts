import api from './api';
import type { Transacao, TransacaoCreate } from '../types';

export const transacaoService = {
  listar: async (dataInicio?: string, dataFim?: string): Promise<Transacao[]> => {
    const params: Record<string, string> = {};
    if (dataInicio) params.dataInicio = dataInicio;
    if (dataFim) params.dataFim = dataFim;
    const response = await api.get<Transacao[]>('/transacoes', { params });
    return response.data;
  },

  criar: async (data: TransacaoCreate): Promise<Transacao> => {
    const response = await api.post<Transacao>('/transacoes', data);
    return response.data;
  },
};
