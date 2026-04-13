import api from './api';
import type { Pessoa, PessoaCreate } from '../types';

export const pessoaService = {
  listar: async (): Promise<Pessoa[]> => {
    const response = await api.get<Pessoa[]>('/pessoas');
    return response.data;
  },

  criar: async (data: PessoaCreate): Promise<Pessoa> => {
    const response = await api.post<Pessoa>('/pessoas', data);
    return response.data;
  },

  atualizar: async (id: string, data: PessoaCreate): Promise<Pessoa> => {
    const response = await api.put<Pessoa>(`/pessoas/${id}`, data);
    return response.data;
  },

  deletar: async (id: string): Promise<void> => {
    await api.delete(`/pessoas/${id}`);
  },
};
