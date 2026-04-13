import { useEffect, useState, type FormEvent } from 'react';
import toast from 'react-hot-toast';
import type { Pessoa, PessoaCreate } from '../../types';
import { pessoaService } from '../../services/pessoaService';
import { Table } from '../../components/Table';
import { Button } from '../../components/Button';
import { Modal } from '../../components/Modal';
import { Input } from '../../components/Input';
import styles from './PessoasPage.module.css';

type FormErrors = { nome?: string; idade?: string };

const emptyForm: PessoaCreate = { nome: '', idade: 0 };

export function PessoasPage() {
  const [pessoas, setPessoas] = useState<Pessoa[]>([]);
  const [loading, setLoading] = useState(true);
  const [submitting, setSubmitting] = useState(false);
  const [showModal, setShowModal] = useState(false);
  const [editTarget, setEditTarget] = useState<Pessoa | null>(null);
  const [form, setForm] = useState<PessoaCreate>(emptyForm);
  const [errors, setErrors] = useState<FormErrors>({});

  const carregar = async () => {
    setLoading(true);
    try {
      const data = await pessoaService.listar();
      setPessoas(data);
    } catch {
      toast.error('Erro ao carregar pessoas');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { carregar(); }, []);

  const abrirCriar = () => {
    setEditTarget(null);
    setForm(emptyForm);
    setErrors({});
    setShowModal(true);
  };

  const abrirEditar = (p: Pessoa) => {
    setEditTarget(p);
    setForm({ nome: p.nome, idade: p.idade });
    setErrors({});
    setShowModal(true);
  };

  const validate = (): FormErrors => {
    const errs: FormErrors = {};
    if (!form.nome.trim()) errs.nome = 'Nome é obrigatório';
    if (!form.idade || form.idade <= 0) errs.idade = 'Idade deve ser maior que 0';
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
      if (editTarget) {
        await pessoaService.atualizar(editTarget.id, form);
        toast.success('Pessoa atualizada com sucesso');
      } else {
        await pessoaService.criar(form);
        toast.success('Pessoa criada com sucesso');
      }
      setShowModal(false);
      carregar();
    } catch {
      toast.error('Erro ao salvar pessoa');
    } finally {
      setSubmitting(false);
    }
  };

  const handleDeletar = async (id: string) => {
    if (!confirm('Deseja desativar esta pessoa?')) return;
    try {
      await pessoaService.deletar(id);
      toast.success('Pessoa desativada');
      carregar();
    } catch {
      toast.error('Erro ao desativar pessoa');
    }
  };

  const columns = [
    { header: 'Nome', accessor: 'nome' as keyof Pessoa },
    { header: 'Idade', accessor: 'idade' as keyof Pessoa },
    {
      header: 'Ações',
      accessor: (p: Pessoa) => (
        <div className={styles.actions}>
          <Button variant="secondary" onClick={() => abrirEditar(p)}>Editar</Button>
          <Button variant="danger" onClick={() => handleDeletar(p.id)}>Desativar</Button>
        </div>
      ),
    },
  ];

  return (
    <div>
      <div className={styles.header}>
        <h1 className={styles.title}>Pessoas</h1>
        <Button onClick={abrirCriar}>Nova Pessoa</Button>
      </div>

      <Table columns={columns} data={pessoas} loading={loading} />

      {showModal && (
        <Modal title={editTarget ? 'Editar Pessoa' : 'Nova Pessoa'} onClose={() => setShowModal(false)}>
          <form onSubmit={handleSubmit} noValidate>
            <Input
              label="Nome"
              value={form.nome}
              onChange={(e) => setForm({ ...form, nome: e.target.value })}
              error={errors.nome}
              autoFocus
            />
            <Input
              label="Idade"
              type="number"
              min={1}
              value={form.idade || ''}
              onChange={(e) => setForm({ ...form, idade: Number(e.target.value) })}
              error={errors.idade}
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
