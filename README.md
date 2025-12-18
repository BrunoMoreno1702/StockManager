# StockManagerAPI 

API REST com CRUD para gerenciamento de produtos de estoque. Permite criar, listar todos os produtos, listar produto específico, atualizar e remover produtos, possui autenticação JWT para proteger as operações.

# Tecnologias utilizadas

- **.NET 8**
- **PostgreSQL** (com Npgsql e Dapper)
- **Swagger** (para testar os endpoints)
- **JWT Bearer** (autenticação)
- **xUnit + Moq** (para testes unitários)

# Pré-requisitos

- .NET 8 SDK
- PostgreSQL instalado e rodando local
- Chave secreta para JWT (Definir em `appsettings.Development.json`)

# Como rodar o projeto localmente

1. Clone o repositório e entre na pasta raiz.

2. Restaure as dependências e compile:

   ```bash
   dotnet restore
   dotnet build
   ```

3. Configure a conexão com o banco no arquivo **appsettings.Development.json**:

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Port=5432;Database=stockdb;Username=usuario;Password=sua_senha"
     },
     "Jwt": {
       "Key": "chave_secreta"
     }
   }
   ```

4. Crie as tabelas no PostgreSQL (rode os scripts abaixo):

   ```sql
   --Products: Tabela que guarda todas as informações do produto.
   CREATE TABLE products (
     id_product_int SERIAL PRIMARY KEY,
     name_str TEXT NOT NULL,
     price_num NUMERIC(18,2) NOT NULL,
     quantity_stock_int INT NOT NULL,
     delete_bit CHAR(1) NOT NULL DEFAULT '0'
   );

   --Tabela de controle de usuários autorizados a resgatar o token (apenas usuários com a role Admin)
   CREATE TABLE stock_manager_users(
     login_str CHARACTER VARYING NOT NULL,
     password_str CHARACTER VARYING NOT NULL,
     role_str CHARACTER VARYING NOT NULL,
     delete_bit BIT NOT NULL
   );
   ```

4.1. Crie pelo menos um usuário administrador com senha Hash:

A API faz uma autenticação verificando a coluna **role_str** na tabela **stock_manager_users**. Somente usuários com a **role_str = 'Admin'** podem resgatar o token JWT.

Exemplo prático para gerar a senha em Hash usando C#:

```csharp
using Microsoft.AspNetCore.Identity;

var hasher = new PasswordHasher<IdentityUser>();
var senha = "admin123";
Console.WriteLine($"Senha: {senha}
Hash: {hasher.HashPassword(null, senha)}");
```

5. Inicie a API:

```bash
dotnet run --project ./Stock.API/Stock.API.csproj
```

## Autenticação
Para utilizar os métodos protegidos, é necessário resgatar o Token através do método `auth/login`, utilize o login e senha registrados na tabela **stock_manager_user** e cole o token retornado em **Authorize**.

# Resumo dos endpoints

- **GET /api/products**
- **GET /api/products/{id}**
- **POST /api/products** (Authorize: Bearer token)  
  Body: `{ "name": "string", "price": 123.45, "quantity": 10 }`
- **PUT /api/products/{id}** (Authorize: Bearer token, role "Admin")  
  Body: `{ "name": "string", "price": 123.45, "quantity": 10 }`
- **DELETE /api/products/{id}** (Authorize: Bearer token)
- **POST /api/auth/login**  
  - Body: `{ "login": "admin", "password": "senha" }`  
  - Resposta: `200 { "token": "<jwt>" }` ou `401` se credenciais inválidas.  
  - OBS: a API deve validar `login_str` e `password_str` (hash) e emitir JWT assinado com `Jwt:Key`.

# Autenticação

- JWT Bearer. Token deve ser assinado com a mesma `Jwt:Key`.
- Dentro do Swagger: Authorize → cole `"Bearer {token}"`.

# Testes

- Rodar todos os testes da solução:

  ```bash
  dotnet test
  ```

- Rodar apenas o projeto de testes:

  ```bash
  dotnet test ./Stock.Tests/Stock.Tests.csproj
  ```

- Rodar apenas a classe `ProductServiceTests`:

  ```bash
  dotnet test --filter "FullyQualifiedName~Stock.Tests.ProductServiceTests"
  ```

- Gerar TRX:

  ```bash
  dotnet test --logger "trx;LogFileName=ProductServiceTests.trx"
  ```
