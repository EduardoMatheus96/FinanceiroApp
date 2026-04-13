import { useEffect, useState, type FormEvent } from 'react';
import toast from 'react-hot-toast';
import type { Categoria, CategoriaCreate } from '../../types';
import { FinalidadeLabel } from '../../types';
import { categoriaService } from '../../services/categoriaService';
import { Table } from '../../components/Table';
import { Button } from '../../components/Button';
import { Modal } from '../../components/Modal';
import { Input } from '../../components/Input';
import { Select } from '../../components/Select';
import styles from './CategoriasPage.module.css';

type FormErrors = { descricao?: string; finalidade?: string };

const emptyForm: CategoriaCreate = { descricao: '', finalidade: 0 };

const finalidadeOptions = [
  { value: 0, label: 'Receita' },
  { value: 1, label: 'Despesa' },
  { value: 2, label: 'Ambas' },
];

export function CategoriasPage() {
  const [categorias, setCategorias] = useState<Categoria[]>([]);
  const [loading, setLoading] = useState(true);
  const [submitting, setSubmitting] = useState(false);
  const [showModal, setShowModal] = useState(false);
  const [form, setForm] = useState<CategoriaCreate>(emptyForm);
  const [errors, setErrors] = useState<FormErrors>({});

  const carregar = async () => {
    setLoading(true);
    try {
      const data = await categoriaService.listar();
      setCategorias(data);
    } catch {
      toast.error('Erro ao carregar categorias');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { carregar(); }, []);

  const abrirCriar = () => {
    setForm(emptyForm);
    setErrors({});
    setShowModal(true);
  };

  const validate = (): FormErrors => {
    const errs: FormErrors = {};
    if (!form.descricao.trim()) errs.descricao = 'Descrição é obrigatória';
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
      await categoriaService.criar(form);
      toast.success('Categoria criada com sucesso');
      setShowModal(false);
      carregar();
    } catch {
      toast.error('Erro ao criar categoria');
    } finally {
      setSubmitting(false);
    }
  };

  const columns = [
    { header: 'Descrição', accessor: 'descricao' as keyof Categoria },
    {
      header: 'Finalidade',
      accessor: (c: Categoria) => FinalidadeLabel[c.finalidade],
    },
  ];

  return (
    <div>
      <div className={styles.header}>
        <h1 className={styles.title}>Categorias</h1>
        <Button onClick={abrirCriar}>Nova Categoria</Button>
      </div>

      <Table columns={columns} data={categorias} loading={loading} />

      {showModal && (
        <Modal title="Nova Categoria" onClose={() => setShowModal(false)}>
          <form onSubmit={handleSubmit} noValidate>
            <Input
              label="Descrição"
              value={form.descricao}
              onChange={(e) => setForm({ ...form, descricao: e.target.value })}
              error={errors.descricao}
              autoFocus
            />
            <Select
              label="Finalidade"
              options={finalidadeOptions}
              value={form.finalidade}
              onChange={(e) => setForm({ ...form, finalidade: Number(e.target.value) as 0 | 1 | 2 })}
              error={errors.finalidade}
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
