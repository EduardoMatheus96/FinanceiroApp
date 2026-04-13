# 📘 Plano de Implementação - Frontend React (Sistema Financeiro)

## 🎯 Objetivo
Criar uma aplicação frontend em React para consumir a Web API e permitir o gerenciamento de:
- Pessoas
- Categorias
- Transações
- Relatórios

Com foco em:
- Simplicidade
- Organização
- Boas práticas

---

# 🧰 Stack obrigatória

- React
- TypeScript
- Vite
- Axios
- React Router DOM

---

# 🏗️ Estrutura do Projeto

```
📦 src
 ┣ 📂 components
 ┣ 📂 pages
 ┣ 📂 services
 ┣ 📂 hooks
 ┣ 📂 types
 ┣ 📂 routes
 ┣ App.tsx
 ┗ main.tsx
```

---

# 🔐 Autenticação

## Requisitos

- Tela de login
- Armazenar token JWT no localStorage
- Enviar token em todas requisições via Axios

## Regras

- Criar um Axios interceptor para adicionar Authorization Bearer
- Proteger rotas privadas

---

# 📡 Comunicação com API

## Service Layer

Criar serviços separados:

- pessoaService
- categoriaService
- transacaoService
- authService

## Regras

- Todas requisições devem passar pelos services
- Não fazer chamadas diretas nos componentes

---

# 📄 Páginas

## 🔹 Login
- Campo usuário
- Campo senha
- Botão login

---

## 🔹 Pessoas
- Listagem
- Criar
- Editar
- Deletar (soft delete)

---

## 🔹 Categorias
- Listagem
- Criar

---

## 🔹 Transações
- Listagem
- Criar

---

## 🔹 Relatórios

### Por Pessoa
- Nome
- Total receitas
- Total despesas
- Saldo

### Total Geral
- Total receitas
- Total despesas
- Saldo geral

---

# 🧩 Componentes

Criar componentes reutilizáveis:

- Input
- Button
- Table
- Modal
- Select

---

# 🧠 Regras de Interface

## Transações

- Bloquear criação de receita para menores de idade
- Validar valor positivo
- Filtrar categorias conforme tipo (receita/despesa)

---

# 🧭 Rotas

Utilizar React Router:

- /login
- /pessoas
- /categorias
- /transacoes
- /relatorios

## Proteção

- Criar PrivateRoute
- Redirecionar para login se não autenticado

---

# 📦 Tipagem

Criar types para:

- Pessoa
- Categoria
- Transacao
- Auth

---

# 🎣 Hooks (opcional)

Criar hooks customizados:

- useAuth
- useFetch

---

# 🎨 UI/UX

- Layout simples
- Navegação lateral ou topo
- Feedback de loading
- Mensagens de erro

---

# 🚀 Extras (Diferenciais)

- Toast para feedback
- Loading spinner
- Validação de formulários
- Organização por feature (opcional)

---

# 🧠 Decisões de Arquitetura

## ❌ Não usar
- Redux (overkill para esse projeto)

## ✅ Usar
- Context API para autenticação
- Services para API

---

# 🏁 Conclusão

Frontend simples, organizado e funcional, focado em:

- Boa integração com API
- Código limpo
- Separação de responsabilidades

---

# 📌 Instrução para uso com Copilot

Utilize este arquivo como base para gerar o frontend completo em React.

Requisitos:
- Criar todas as páginas
- Implementar autenticação JWT
- Consumir API via Axios
- Utilizar TypeScript
- Organizar código conforme estrutura definida

Objetivo: aplicação funcional, limpa e bem estruturada sem uso de arquitetura complexa.

