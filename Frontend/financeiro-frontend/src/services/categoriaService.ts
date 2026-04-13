import api from './api';
import type { Categoria, CategoriaCreate } from '../types';

export const categoriaService = {
  listar: async (): Promise<Categoria[]> => {
    const response = await api.get<Categoria[]>('/categorias');
    return response.data;
  },

  criar: async (data: CategoriaCreate): Promise<Categoria> => {
    const response = await api.post<Categoria>('/categorias', data);
    return response.data;
  },
};
