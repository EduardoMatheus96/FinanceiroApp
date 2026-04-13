# Sistema Financeiro — Desafio Full Stack

Aplicação full stack para gerenciamento financeiro pessoal. Permite cadastrar pessoas, categorias e transações (receitas/despesas), além de visualizar relatórios consolidados com gráficos.

---

## Tecnologias

### Backend
| Tecnologia | Versão |
|---|---|
| .NET | 8.0 |
| ASP.NET Core Web API | 8.0 |
| Entity Framework Core | 8.0 |
| SQLite | — |
| JWT Bearer Authentication | 8.0 |
| Swagger / OpenAPI | 6.9 |
| xUnit (testes) | 2.9 |

### Frontend
| Tecnologia | Versão |
|---|---|
| React | 19 |
| TypeScript | 5 |
| Vite | 6 |
| Axios | — |
| React Router DOM | 7 |
| Recharts | — |
| React Hot Toast | — |

---

## Arquitetura

### Backend

```
FinanceiroApi/
├── Controllers/          # Recebe requisições HTTP, delega para Services
│   ├── AuthController    →  POST /auth/login
│   ├── PessoaController  →  GET/POST/PUT/DELETE /pessoas
│   ├── CategoriaController → GET/POST /categorias
│   ├── TransacaoController → GET/POST /transacoes
│   └── RelatorioController → GET /relatorios/por-pessoa
│                                GET /relatorios/por-categoria
│
├── Services/             # Regras de negócio
│   ├── PessoaService     →  CRUD + soft delete
│   ├── CategoriaService  →  CRUD
│   ├── TransacaoService  →  Criação com validações + filtro de período
│   ├── RelatorioService  →  Cálculo de totais por pessoa e categoria
│   └── JwtService        →  Geração de token JWT
│
├── Data/
│   └── AppDbContext      →  EF Core + global query filters (soft delete)
│
├── Models/               # Entidades do banco
│   ├── BaseEntity        →  Id, CreatedAt, UpdatedAt, DeletedAt
│   ├── Pessoa
│   ├── Categoria         →  Finalidade: Receita | Despesa | Ambas
│   └── Transacao         →  Tipo: Receita | Despesa
│
├── DTOs/                 # Contratos de entrada e saída da API
├── Auth/
│   └── JwtService        →  Gera token HS256 com claims de role
│
└── FinanceiroApi.Tests/  # Projeto xUnit
    ├── PessoaServiceTests     →  8 testes
    ├── CategoriaServiceTests  →  5 testes
    ├── TransacaoServiceTests  →  9 testes
    └── RelatorioServiceTests  →  4 testes
```

**Fluxo de uma requisição autenticada:**

```
Cliente (HTTP)
    │
    ▼
[JWT Middleware]  →  valida Bearer token
    │
    ▼
[Controller]  →  valida DTO / rota
    │
    ▼
[Service]  →  aplica regras de negócio
    │
    ▼
[AppDbContext]  →  EF Core + SQLite
    │
    ▼
[Resposta DTO]  →  serializada em JSON
```

---

### Frontend

```
financeiro-frontend/src/
│
├── main.tsx              # Ponto de entrada — monta App + Toaster
├── App.tsx               # BrowserRouter → AuthProvider → SaldoProvider → AppRoutes
│
├── routes/
│   ├── AppRoutes.tsx     # Declaração de todas as rotas
│   └── PrivateRoute.tsx  # Redireciona para /login se não autenticado
│
├── contexts/
│   ├── AuthContext.tsx   # login(), logout(), isAuthenticated — Context API
│   └── SaldoContext.tsx  # saldoGeral em tempo real para o sidebar
│
├── services/             # Toda comunicação com a API passa aqui
│   ├── api.ts            # Axios + interceptor JWT + redirect no 401
│   ├── authService.ts
│   ├── pessoaService.ts
│   ├── categoriaService.ts
│   ├── transacaoService.ts  →  suporta filtro ?dataInicio&dataFim
│   └── relatorioService.ts
│
├── types/
│   └── index.ts          # Interfaces: Pessoa, Categoria, Transacao, Auth, Relatorio
│
├── components/           # Componentes reutilizáveis (CSS Modules)
│   ├── Layout.tsx        # Sidebar com navegação e badge de saldo
│   ├── Input.tsx
│   ├── Button.tsx
│   ├── Select.tsx
│   ├── Modal.tsx
│   └── Table.tsx
│
└── pages/
    ├── Login/            # Autenticação com validação de formulário
    ├── Pessoas/          # Listar, criar, editar, soft delete
    ├── Categorias/       # Listar, criar
    ├── Transacoes/       # Listar com filtro de período, criar
    └── Relatorios/       # Cards de resumo + gráfico de barras + tabela
```

**Fluxo de autenticação:**

```
/login  →  authService.login()
              │
              ▼
         API retorna token JWT
              │
              ▼
    localStorage.setItem('token')
              │
              ▼
    AuthContext.isAuthenticated = true
              │
              ▼
    Redirect → /pessoas

Toda requisição subsequente:
    api.ts interceptor → Authorization: Bearer <token>

Se API retornar 401:
    interceptor → limpa token → redirect /login
```

---

## Regras de Negócio

| Regra | Onde é aplicada |
|---|---|
| Menor de 18 anos não pode ter receitas | Backend (`TransacaoService`) + Frontend (validação no formulário) |
| Valor da transação deve ser > 0 | Backend + Frontend |
| Categoria deve ser compatível com o tipo da transação | Backend + Frontend (filtra o select) |
| Soft delete em cascata (Pessoa → Transações) | Backend (`PessoaService`) |
| Global Query Filter — registros deletados são invisíveis | Backend (`AppDbContext`) |

---

## Como rodar

### Pré-requisitos
- .NET 8 SDK
- Node.js 18+

### Backend

```bash
cd Backend/FinanceiroApi

# Configurar o segredo JWT (necessário apenas na primeira vez)
dotnet user-secrets set "Jwt:Key" "suaChaveSecretaAqui"

# Rodar (migrations são aplicadas automaticamente)
dotnet run
```

API disponível em: `http://localhost:5232`  
Swagger UI: `http://localhost:5232/swagger`

### Frontend

```bash
cd Frontend/financeiro-frontend
npm install
npm run dev
```

App disponível em: `http://localhost:5173`

### Testes

```bash
cd Backend/FinanceiroApi.Tests
dotnet test
```

---

## Usuários padrão

| Usuário | Senha | Perfil |
|---|---|---|
| `admin` | `admin123` | Admin |
| `user` | `user123` | User |

---

## Endpoints da API

| Método | Rota | Auth | Descrição |
|---|---|---|---|
| POST | `/auth/login` | ❌ | Obter token JWT |
| GET | `/pessoas` | ✅ | Listar pessoas |
| POST | `/pessoas` | ✅ | Criar pessoa |
| PUT | `/pessoas/{id}` | ✅ | Atualizar pessoa |
| DELETE | `/pessoas/{id}` | ✅ | Soft delete |
| GET | `/categorias` | ✅ | Listar categorias |
| POST | `/categorias` | ✅ | Criar categoria |
| GET | `/transacoes` | ✅ | Listar (aceita `?dataInicio&dataFim`) |
| POST | `/transacoes` | ✅ | Criar transação |
| GET | `/relatorios/por-pessoa` | ✅ | Totais por pessoa |
| GET | `/relatorios/por-categoria` | ✅ | Totais por categoria |

---

## Segurança

- **JWT HS256** com expiração de 1 hora
- **Chave JWT** armazenada via `dotnet user-secrets` (fora do código-fonte)
- **CORS** configurado para aceitar apenas origens do frontend (`localhost:5173–5175`)
- **Soft delete** — dados nunca são removidos fisicamente do banco
- **Global Query Filters** — registros deletados são automaticamente excluídos de todas as queries
