// Auth
export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  token: string;
}

// Pessoa
export interface Pessoa {
  id: string;
  nome: string;
  idade: number;
  createdAt: string;
}

export interface PessoaCreate {
  nome: string;
  idade: number;
}

// Categoria
export type Finalidade = 0 | 1 | 2; // 0=Receita, 1=Despesa, 2=Ambas

export const FinalidadeLabel: Record<Finalidade, string> = {
  0: 'Receita',
  1: 'Despesa',
  2: 'Ambas',
};

export interface Categoria {
  id: string;
  descricao: string;
  finalidade: Finalidade;
  createdAt: string;
}

export interface CategoriaCreate {
  descricao: string;
  finalidade: Finalidade;
}

// Transacao
export type TipoTransacao = 0 | 1; // 0=Receita, 1=Despesa

export const TipoTransacaoLabel: Record<TipoTransacao, string> = {
  0: 'Receita',
  1: 'Despesa',
};

export interface Transacao {
  id: string;
  descricao: string;
  valor: number;
  tipo: TipoTransacao;
  pessoaId: string;
  pessoaNome: string;
  categoriaId: string;
  categoriaDescricao: string;
  createdAt: string;
}

export interface TransacaoCreate {
  descricao: string;
  valor: number;
  tipo: TipoTransacao;
  pessoaId: string;
  categoriaId: string;
}

// Relatorio
export interface RelatorioPessoa {
  pessoaId: string;
  nome: string;
  totalReceitas: number;
  totalDespesas: number;
  saldo: number;
}

export interface RelatorioGeral {
  pessoas: RelatorioPessoa[];
  totalGeralReceitas: number;
  totalGeralDespesas: number;
  saldoGeral: number;
}
