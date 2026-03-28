# 📚 Livraria API

API RESTful desenvolvida em **ASP.NET Core** para gerenciamento de livros, permitindo criar, listar, buscar, atualizar e excluir livros de uma livraria.

Projeto desenvolvido durante o curso de **C# da [Rocketseat](https://www.rocketseat.com.br/)**.

---

## 🚀 Tecnologias utilizadas

- .NET 8
- ASP.NET Core Web API
- Swagger / OpenAPI

---

## ▶️ Como rodar o projeto

### Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download)

### Passos

1. Clone o repositório:
```bash
git clone https://github.com/seu-usuario/livraria-api.git
```

2. Acesse a pasta do projeto:
```bash
cd livraria-api
```

3. Rode a aplicação:
```bash
dotnet run
```

4. Acesse o Swagger no navegador:
```
https://localhost:7080/swagger
```

---

## 📋 Endpoints

| Método   | Endpoint         | Descrição                         |
|----------|------------------|-----------------------------------|
| POST     | /api/books       | Criar um novo livro               |
| GET      | /api/books       | Listar todos os livros            |
| GET      | /api/books/{id}  | Buscar um livro pelo ID           |
| PUT      | /api/books/{id}  | Atualizar informações de um livro |
| DELETE   | /api/books/{id}  | Excluir um livro                  |

### Filtros disponíveis no GET /api/books

| Parâmetro | Descrição               |
|-----------|-------------------------|
| `?title=` | Filtra por título        |
| `?author=`| Filtra por autor         |
| `?genre=` | Filtra por gênero        |

---

## 📦 Exemplo de requisição

### POST /api/books

```json
{
  "title": "O Senhor dos Anéis",
  "author": "J.R.R. Tolkien",
  "genre": "Fantasia",
  "price": 89.90,
  "stock": 15
}
```

### Resposta — 201 Created

```json
{
  "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "title": "O Senhor dos Anéis"
}
```
## ✅ Regras de negócio
 
- `title` e `author` juntos não podem ser duplicados
- `price` deve ser maior que zero
- `stock` não pode ser negativo
- `genre` deve ser um dos valores válidos:
 
| Gêneros válidos     |
|---------------------|
| Fantasia            |
| Ficção Científica   |
| Terror              |
| Suspense            |
| Romance             |
| Drama               |
| Distopia            |
| Aventura            |
| Biografia           |
| Autoajuda           |
 
---
 
## 📊 Status Codes
 
| Status | Quando usar                        | Descrição                                      |
|--------|------------------------------------|------------------------------------------------|
| 200    | Consultas                          | Requisição bem-sucedida, dados retornados.     |
| 201    | Criação de novo recurso            | Recurso criado com sucesso.                    |
| 204    | Exclusão ou atualização            | Operação concluída sem conteúdo para retornar. |
| 400    | Validações inválidas               | Requisição malformada ou campos inválidos.     |
| 404    | Recurso não encontrado             | ID não corresponde a nenhum recurso.           |
| 409    | Conflito de dados                  | Conflito com dados já existentes.              |
| 500    | Erro inesperado no servidor        | Exceções não tratadas ou falhas internas.      |
 
---

## 📁 Estrutura do projeto

```
Livraria/
├── Communication/
│   ├── Requests/
│   │   ├── RequestCreateBook.cs
│   │   └── RequestUpdateBook.cs
│   └── Responses/
│       └── ResponseCreatedBook.cs
├── Controllers/
│   └── BooksController.cs
├── Models/
│   └── Book.cs
├── Services/
│   └── BookService.cs
└── Program.cs
```