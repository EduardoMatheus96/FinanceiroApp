import { useEffect, useState, type FormEvent } from 'react';
import toast from 'react-hot-toast';
import type { Transacao, TransacaoCreate, Pessoa, Categoria, TipoTransacao } from '../../types';
import { TipoTransacaoLabel, FinalidadeLabel } from '../../types';
import { transacaoService } from '../../services/transacaoService';
import { pessoaService } from '../../services/pessoaService';
import { categoriaService } from '../../services/categoriaService';
import { Table } from '../../components/Table';
import { Button } from '../../components/Button';
import { Modal } from '../../components/Modal';
import { Input } from '../../components/Input';
import { Select } from '../../components/Select';
import styles from './TransacoesPage.module.css';

type FormErrors = {
  descricao?: string;
  valor?: string;
  tipo?: string;
  pessoaId?: string;
  categoriaId?: string;
};

const emptyForm: TransacaoCreate = {
  descricao: '',
  valor: 0,
  tipo: 0,
  pessoaId: '',
  categoriaId: '',
};

const tipoOptions = [
  { value: 0, label: 'Receita' },
  { value: 1, label: 'Despesa' },
];

export function TransacoesPage() {
  const [transacoes, setTransacoes] = useState<Transacao[]>([]);
  const [pessoas, setPessoas] = useState<Pessoa[]>([]);
  const [categorias, setCategorias] = useState<Categoria[]>([]);
  const [loading, setLoading] = useState(true);
  const [submitting, setSubmitting] = useState(false);
  const [showModal, setShowModal] = useState(false);
  const [form, setForm] = useState<TransacaoCreate>(emptyForm);
  const [errors, setErrors] = useState<FormErrors>({});
  const [dataInicio, setDataInicio] = useState('');
  const [dataFim, setDataFim] = useState('');

  const carregar = async (inicio?: string, fim?: string) => {
    setLoading(true);
    try {
      const [t, p, c] = await Promise.all([
        transacaoService.listar(inicio, fim),
        pessoaService.listar(),
        categoriaService.listar(),
      ]);
      setTransacoes(t);
      setPessoas(p);
      setCategorias(c);
    } catch {
      toast.error('Erro ao carregar dados');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { carregar(); }, []);

  const handleFiltrar = () => {
    carregar(dataInicio || undefined, dataFim || undefined);
  };

  const handleLimparFiltro = () => {
    setDataInicio('');
    setDataFim('');
    carregar();
  };

  // Filtra categorias compatíveis com o tipo da transação
  const categoriasFiltradas = categorias.filter((c) => {
    if (form.tipo === 0) return c.finalidade === 0 || c.finalidade === 2; // Receita ou Ambas
    if (form.tipo === 1) return c.finalidade === 1 || c.finalidade === 2; // Despesa ou Ambas
    return true;
  });

  const pessoaOptions = pessoas.map((p) => ({ value: p.id, label: p.nome }));
  const categoriaOptions = categoriasFiltradas.map((c) => ({
    value: c.id,
    label: `${c.descricao} (${FinalidadeLabel[c.finalidade]})`,
  }));

  const abrirCriar = () => {
    setForm(emptyForm);
    setErrors({});
    setShowModal(true);
  };

  const validate = (): FormErrors => {
    const errs: FormErrors = {};
    if (!form.descricao.trim()) errs.descricao = 'Descrição é obrigatória';
    if (!form.valor || form.valor <= 0) errs.valor = 'Valor deve ser maior que 0';
    if (!form.pessoaId) errs.pessoaId = 'Selecione uma pessoa';
    if (!form.categoriaId) errs.categoriaId = 'Selecione uma categoria';

    // Bloquear receita para menores de idade
    if (form.tipo === 0 && form.pessoaId) {
      const pessoa = pessoas.find((p) => p.id === form.pessoaId);
      if (pessoa && pessoa.idade < 18) {
        errs.pessoaId = 'Menores de idade não podem ter receitas';
      }
    }

    return errs;
  };

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    const errs = validate();
    if (Object.keys(errs).length > 0) {
      setErrors(errs);
      return;
    }
    setSubmitting(true);
    try {
      await transacaoService.criar(form);
      toast.success('Transação criada com sucesso');
      setShowModal(false);
      carregar(dataInicio || undefined, dataFim || undefined);
    } catch {
      toast.error('Erro ao criar transação');
    } finally {
      setSubmitting(false);
    }
  };

  const formatCurrency = (value: number) =>
    new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' }).format(value);

  const columns = [
    { header: 'Descrição', accessor: 'descricao' as keyof Transacao },
    { header: 'Pessoa', accessor: 'pessoaNome' as keyof Transacao },
    { header: 'Categoria', accessor: 'categoriaDescricao' as keyof Transacao },
    {
      header: 'Tipo',
      accessor: (t: Transacao) => (
        <span className={t.tipo === 0 ? styles.receita : styles.despesa}>
          {TipoTransacaoLabel[t.tipo]}
        </span>
      ),
    },
    {
      header: 'Valor',
      accessor: (t: Transacao) => formatCurrency(t.valor),
    },
  ];

  return (
    <div>
      <div className={styles.header}>
        <h1 className={styles.title}>Transações</h1>
        <Button onClick={abrirCriar}>Nova Transação</Button>
      </div>

      <div className={styles.filtros}>
        <input
          type="date"
          className={styles.dateInput}
          value={dataInicio}
          onChange={(e) => setDataInicio(e.target.value)}
          title="Data início"
        />
        <span className={styles.filtroSep}>até</span>
        <input
          type="date"
          className={styles.dateInput}
          value={dataFim}
          onChange={(e) => setDataFim(e.target.value)}
          title="Data fim"
        />
        <Button onClick={handleFiltrar}>Filtrar</Button>
        {(dataInicio || dataFim) && (
          <Button variant="secondary" onClick={handleLimparFiltro}>Limpar</Button>
        )}
      </div>

      <Table columns={columns} data={transacoes} loading={loading} />

      {showModal && (
        <Modal title="Nova Transação" onClose={() => setShowModal(false)}>
          <form onSubmit={handleSubmit} noValidate>
            <Input
              label="Descrição"
              value={form.descricao}
              onChange={(e) => setForm({ ...form, descricao: e.target.value })}
              error={errors.descricao}
              autoFocus
            />
            <Input
              label="Valor (R$)"
              type="number"
              min={0.01}
              step={0.01}
              value={form.valor || ''}
              onChange={(e) => setForm({ ...form, valor: Number(e.target.value) })}
              error={errors.valor}
            />
            <Select
              label="Tipo"
              options={tipoOptions}
              value={form.tipo}
              onChange={(e) => setForm({ ...form, tipo: Number(e.target.value) as TipoTransacao, categoriaId: '' })}
              error={errors.tipo}
            />
            <Select
              label="Pessoa"
              options={pessoaOptions}
              value={form.pessoaId}
              onChange={(e) => setForm({ ...form, pessoaId: e.target.value })}
              error={errors.pessoaId}
            />
            <Select
              label="Categoria"
              options={categoriaOptions}
              value={form.categoriaId}
              onChange={(e) => setForm({ ...form, categoriaId: e.target.value })}
              error={errors.categoriaId}
            />
            <div className={styles.modalActions}>
              <Button type="button" variant="secondary" onClick={() => setShowModal(false)}>Cancelar</Button>
              <Button type="submit" loading={submitting}>Salvar</Button>
            </div>
          </form>
        </Modal>
      )}
    </div>
  );
}
