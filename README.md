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

## Comprovante de venda por e-mail

Ao registrar uma venda, o cliente com e-mail cadastrado recebe automaticamente uma mensagem com saudação (bom dia, boa tarde ou boa noite), o resumo da compra e o comprovante em PDF anexo. O envio acontece em segundo plano: a venda é salva na hora, e o e-mail tenta de novo até 3 vezes se o servidor SMTP falhar. A tela de Vendas avisa se o comprovante está sendo enviado ou se o cliente não tem e-mail.

O envio vem desligado. Para ligar com uma conta Gmail, crie uma [senha de app](https://myaccount.google.com/apppasswords) (precisa da verificação em duas etapas ativa) e guarde tudo nos User Secrets, nunca no `appsettings.json`:

```sh
cd backend/MinhaApi
dotnet user-secrets set "Email:Ativo" "true"
dotnet user-secrets set "Email:Usuario" "sua.conta@gmail.com"
dotnet user-secrets set "Email:Remetente" "sua.conta@gmail.com"
dotnet user-secrets set "Email:Senha" "SENHA_DE_APP_DE_16_LETRAS"
dotnet user-secrets set "Email:NomeRemetente" "Nome da Loja"
```

`Email:Host` (`smtp.gmail.com`) e `Email:Porta` (`587`) já estão no `appsettings.json`; troque-os se usar outro provedor. Ao iniciar, a API registra no log se o envio está ativo. Se a API for encerrada com e-mails ainda na fila, eles não são enviados; o comprovante continua disponível no botão **Comprovante** da tela de Vendas.
