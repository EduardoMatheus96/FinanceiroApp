# 📘 Plano de Implementação - Web API .NET (Sistema Financeiro)

## 🧰 Stack obrigatória

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQLlite

## 🔑 Padrão de Identificadores

- Todas as entidades devem usar Guid como chave primária
- O valor deve ser gerado automaticamente

## 🔄 Soft Delete

- Nenhuma entidade deve ser removida fisicamente do banco
- Ao deletar:
  - Preencher o campo DeletedAt com DateTime.UtcNow
- Aplicar QueryFilter global no DbContext para ignorar registros deletados:
  - entity.DeletedAt == null

  ## ⚙️ Mapeamento (OBRIGATÓRIO)

- NÃO usar Data Annotations
- TODO mapeamento deve ser feito via Fluent API
- Criar uma classe de configuração por entidade
- Registrar automaticamente no DbContext usando ApplyConfigurationsFromAssembly

## 🧠 Regras obrigatórias de Transação

- Se Pessoa.Idade < 18:
  - Só permitir Tipo = Despesa

- Valor:
  - Deve ser maior que zero

- Categoria:
  - Se Tipo = Receita → Categoria.Finalidade deve ser Receita ou Ambas
  - Se Tipo = Despesa → Categoria.Finalidade deve ser Despesa ou Ambas

  ## 🔗 Regras de exclusão

- Ao deletar uma Pessoa:
  - Todas as Transações relacionadas devem ser removidas (cascade delete lógico ou físico)

  ## 📡 Padrão de resposta

- Utilizar ActionResult<T>
- Retornar:
  - 200 OK
  - 201 Created
  - 400 BadRequest
  - 404 NotFound

  ## 🔐 Autenticação

- Implementar autenticação JWT
- Criar endpoint:
  - POST /auth/login

- Usuário pode ser fixo (hardcoded)

- Proteger endpoints com [Authorize]

- Roles (opcional):
  - Admin
  - User

  ## 📦 DTOs

- NÃO expor entidades diretamente nos controllers
- Criar DTOs para:
  - Create
  - Response


## 🎯 Objetivo
Criar uma Web API em .NET com operações de CRUD e regras de negócio para gerenciamento de:
- Pessoas
- Categorias
- Transações
- Relatórios

Com diferenciais como:
- Fluent API
- Soft Delete
- JWT Authentication
- Estrutura organizada (sem overengineering)

---

# 🏗️ Estrutura do Projeto

```
📦 Projeto
 ┣ 📂 Controllers
 ┣ 📂 Data
 ┃ ┣ AppDbContext.cs
 ┃ ┗ 📂 Configurations
 ┣ 📂 Models
 ┣ 📂 DTOs
 ┣ 📂 Services
 ┣ 📂 Auth
 ┗ Program.cs
```

---

# 🧱 Entidades

## 🔹 BaseEntity
Campos comuns a todas entidades:
- Id (Guid)
- CreatedAt
- UpdatedAt
- DeletedAt (Soft Delete)

---

## 🔹 Pessoa
- Id
- Nome (máx 200)
- Idade
- Relacionamento com Transações

---

## 🔹 Categoria
- Id
- Descrição (máx 400)
- Finalidade:
  - Receita
  - Despesa
  - Ambas

---

## 🔹 Transação
- Id
- Descrição (máx 400)
- Valor (positivo)
- Tipo:
  - Receita
  - Despesa
- PessoaId
- CategoriaId

---

# ⚙️ Fluent API (Configurations)

Criar uma pasta:

```
Data/Configurations
```

Criar uma classe por entidade:

- PessoaConfiguration
- CategoriaConfiguration
- TransacaoConfiguration

### Benefícios:
- Organização
- Separação de responsabilidade
- Código mais limpo no DbContext

### Exemplo de responsabilidades:
- Definir tamanho de campos
- Relacionamentos
- Cascade delete

---

# 🔄 Soft Delete

## Implementação
- Campo: `DeletedAt`
- Quando deletar: apenas preencher a data

## Query Filter Global
Aplicar no DbContext:

- Ignorar registros com DeletedAt != null

---

# 🧠 Regras de Negócio

Implementar na camada de Services.

## 📌 Transações

### Regras:

1. Menor de idade (< 18)
   - Só pode ter DESPESAS

2. Valor
   - Deve ser positivo

3. Categoria vs Tipo
   - Receita → não pode usar categoria Despesa
   - Despesa → não pode usar categoria Receita

---

# 🔐 Autenticação (JWT)

## Objetivo
Proteger endpoints

## Implementação simples:
- Endpoint de login
- Geração de token JWT

## Opcional (melhoria):
- Roles (Admin, User)
- Autorização por endpoint

---

# 📊 Relatórios

## 🔹 Totais por Pessoa

Para cada pessoa:
- Total de Receitas
- Total de Despesas
- Saldo (Receita - Despesa)

### Total Geral:
- Soma de todas receitas
- Soma de todas despesas
- Saldo geral

---

## 🔹 Totais por Categoria (Opcional)

Mesmo conceito aplicado às categorias.

---

# 🎮 Controllers

Criar os seguintes controllers:

## PessoaController
- POST (criar)
- PUT (editar)
- DELETE (soft delete)
- GET (listar)

## CategoriaController
- POST
- GET

## TransacaoController
- POST
- GET

## RelatorioController
- GET totais por pessoa
- GET totais por categoria (opcional)

## AuthController
- POST login

---

# 📦 DTOs

Separar entrada/saída das entidades:

Exemplo:
- PessoaCreateDto
- PessoaResponseDto
- TransacaoCreateDto

### Benefícios:
- Segurança
- Flexibilidade
- Evita exposição da entidade

---

# 🧩 Services

Centralizar regras de negócio:

- TransacaoService
- PessoaService (opcional)

---

# 🚀 Extras (Diferenciais)

- Swagger com JWT
- Seed de dados
- Validação (FluentValidation - opcional)
- AutoMapper (opcional)

---

# 🧠 Decisões de Arquitetura

## ❌ Não usar
- Arquitetura em camadas complexa
- Clean Architecture completa

## ✅ Usar
- Separação leve por responsabilidade
- Services para regras
- Fluent API

---

# 🏁 Conclusão

Este projeto busca equilíbrio entre:

- Simplicidade
- Organização
- Boas práticas

Sem overengineering, mas demonstrando conhecimento sólido em:

- .NET Web API
- Entity Framework
- Regras de negócio
- Segurança básica (JWT)

---

