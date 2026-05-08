# BlogTestSmn

API RESTful simples para gerenciamento de posts e comentários de blog, desenvolvida como desafio técnico para vaga de Desenvolvedor .NET.
Este projeto foi desenvolvido utilizando ASP.NET Core, PostgreSQL e Docker.

---

# Decisões sobre o desenvolvimento do Teste [IMPORTANTE]
    
Por ser meu primeiro contato com ASP.NET Core e Entity Framework Core, optei por manter uma estrutura mais simples e direta.
    
A ideia principal foi:
- Compreender o funcionamento da stack;
- Construir os endpoints solicitados;
- Organizar corretamente a comunicação com o banco;
- Manter o código legível e fácil de entender.
    
---

# Tecnologias utilizadas

- ASP.NET Core
- Entity Framework Core
- PostgreSQL
- Docker
- Docker Compose
- Swagger

---

# Funcionalidades

A API possui os seguintes endpoints:

## GET /api/posts

Retorna todos os posts cadastrados, incluindo:
- ID
- Título
- Quantidade de comentários associados

Exemplo:

```json
[
  {
    "id": 1,
    "title": "Título do Post",
    "commentsCount": 2
  }
]
```

---

## POST /api/posts

Cria um novo post.

Exemplo:

```json
{
  "title": "Título do Post",
  "content": "Conteúdo do Post"
}
```

---

## GET /api/posts/{id}

Retorna um post específico pelo ID, incluindo:
- Título
- Conteúdo
- Comentários associados

Exemplo:

```json
{
  "id": 1,
  "title": "Título do Post",
  "content": "Conteúdo do Post",
  "comments": [
    {
      "id": 1,
      "content": "Comentário Associado"
    }
  ]
}
```

---

## POST /api/posts/{id}/comments

Adiciona um comentário a um post específico.

Exemplo:

```json
{
  "content": "Novo comentário associado a um Post"
}
```

---

# Estrutura do projeto

```bash
BlogTestSmn/
│
├── Controllers/
│   └── PostsController.cs
│
├── Data/
│   └── AppDbContext.cs
│
├── Models/
│   ├── BlogPost.cs
│   └── Comment.cs
│
├── Migrations/
│
├── Properties/
│
├── Dockerfile
├── docker-compose.yml
├── Program.cs
├── appsettings.json
└── BlogTestSmn.csproj
```

---


# Sobre DTOs e Seeder [IMPORTANTE]

Durante o desenvolvimento, considerei implementar:
- DTOs;
- Seed inicial do banco via JSON;

No entanto, preferi não adicionar essas estruturas neste primeiro contato com a stack, para manter a aplicação mais simples e coerente com minha familiaridade com .NET.
Apesar disso, procurei manter o código organizado e preparado para futuras evoluções.

---

# Uso do Docker - API em produção

API pronta para produção, como solicitado.
Mesmo sendo meu primeiro contato com ASP.NET Core, optei por utilizar Docker e PostgreSQL em containers por já possuir familiaridade prévia com ambientes containerizados.

A aplicação sobe utilizando Docker Compose, incluindo:
- API ASP.NET Core;
- Banco PostgreSQL.

---

# Como executar o projeto

## Necessário

- Docker Desktop
- .NET SDK 8 (para execução sem Docker)

---

# Executando com Docker

Na raiz do projeto:

```bash
docker compose up --build
```

Após a inicialização dos containers, acessar a URL do Swagger:

```txt
http://localhost:8081/swagger
```

---

# Executando localmente sem Docker

## 1. Subir apenas o banco PostgreSQL no Docker

```bash
docker compose up -d db
```

---

## 2. Restaurar dependências

```bash
dotnet restore
```

---

## 3. Executar migrations

```bash
dotnet ef database update
```

---

## 4. Rodar aplicação

```bash
dotnet run
```

Swagger:

```txt
https://localhost:xxxx/swagger
```

---

# Melhorias futuras (mais tempo para desenvolvimento)

Algumas melhorias que poderiam ser adicionadas caso houvesse mais tempo disponível:

- DTOs;
- Validações de entrada;
- Tratamento global de exceções;
- Testes unitários;
- Seed inicial do banco;
- Health Checks;

---

# Considerações finais

Este projeto foi desenvolvido com foco em aprendizado, entendimento da stack e entrega funcional da API proposta no desafio.

Mesmo sendo meu primeiro contato com ASP.NET Core, procurei aplicar boas práticas de organização, uso de migrations e containerização da aplicação.