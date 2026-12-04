# Sistema de Gestão ERP

Aplicação de gestão comercial com frontend React/Vite, API ASP.NET Core e MySQL local.

## Banco local

1. Inicie o MySQL local e execute `backend/MinhaApi/Database/schema.sql` para criar o banco `sistema_gestao` e as tabelas. Para o banco existente desta máquina, a migração aditiva `backend/MinhaApi/Database/Migrations/001_recursos_frontend.sql` já foi aplicada.
2. Configure a connection string local no armazenamento privado do .NET User Secrets. Na raiz do projeto, substitua usuário e senha pelos dados do seu MySQL:

	```sh
	dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=sistema_gestao;User Id=SEU_USUARIO;Password=SUA_SENHA;" --project backend/MinhaApi
	```

	A connection string usada nesta máquina já foi migrada para User Secrets e não fica mais em `appsettings.json`.

## Executar

Inicie o backend em um terminal:

```sh
cd backend/MinhaApi
dotnet run --launch-profile http
```

Em outro terminal, inicie o frontend:

```sh
cd frontend
npm install
cp .env.example .env
npm run dev
```

O frontend usa `http://localhost:5077/api` por padrão local. O Swagger fica em `http://localhost:5077/swagger`.
Não há mais modo de demonstração nem dados fictícios no frontend.

## Credenciais de acesso

O login consulta a tabela `usuarios`. Como não havia usuário cadastrado, crie o primeiro administrador em modo local:

```sh
cd backend/MinhaApi
dotnet run -- --bootstrap-admin
```

O comando só cria uma conta quando a tabela está vazia, pede a senha sem exibi-la e grava somente o hash BCrypt. Depois inicie a API normalmente.

## Observação de schema

Para outro banco existente, faça backup e aplique cada migração uma única vez. As migrações ficam em `backend/MinhaApi/Database/Migrations/`, em ordem numérica:

- `001_recursos_frontend.sql`: foto e fornecedor dos produtos e foto dos funcionários.
- `002_enderecos.sql`: tabela `enderecos` e a coluna opcional `id_endereco` em `cliente` e `fornecedores`.
- `003_endereco_funcionario.sql`: a coluna opcional `id_endereco` em `funcionario`.

Todas só adicionam campos opcionais e preservam dados e vínculos existentes:

```sh
mysql -u SEU_USUARIO -p sistema_gestao < backend/MinhaApi/Database/Migrations/002_enderecos.sql
mysql -u SEU_USUARIO -p sistema_gestao < backend/MinhaApi/Database/Migrations/003_endereco_funcionario.sql
```

## Endereço e busca de CEP

Clientes, fornecedores e funcionários têm um endereço opcional. No formulário, os 8 números do CEP preenchem logradouro, bairro, cidade e UF. A API consulta o ViaCEP e, se ele falhar, a BrasilAPI (`GET /api/enderecos/cep/{cep}`), e guarda os CEPs encontrados em cache por 24 h. Sem internet, o endereço pode ser preenchido à mão.
