# Sistema de Gestão (frontend)

React, TypeScript, Vite, axios e react-router. Telas conforme o Figma da equipe, para computador e celular.

## Rodar

    npm install
    cp .env.example .env      # no Windows: copy .env.example .env
    npm run dev

Com `VITE_USE_MOCK=true` o sistema roda sem backend, com dados de demonstração (qualquer e-mail e senha entram, e
nada é gravado). Para usar a API, mude para `false` e reinicie o `npm run dev`.

## O que a API precisa ter

Base: `VITE_API_URL`. Todas as rotas, menos o login, recebem `Authorization: Bearer <token>`.

| Rota | Corpo | Observação |
|---|---|---|
| `POST /auth/login` | `{ email, senha }` | responde `{ token, nome }`; 401 se inválido |
| `GET /clientes`, `POST /clientes`, `PUT /clientes/{id}` | `{ nome, cpf, email, ativo }` | |
| `GET /fornecedores`, `POST`, `PUT /{id}` | `{ nome, cnpj, telefone, email, ativo }` | |
| `GET /produtos`, `POST`, `PUT /{id}` | multipart: `nome, fornecedorId, preco, estoque, ativo, foto?` | resposta com `fotoUrl` |
| `GET /funcionarios`, `POST`, `PUT /{id}` | multipart: `nome, dataInicio, ativo, foto?` | resposta com `fotoUrl` |
| `GET /departamentos`, `POST`, `PUT /{id}` | `{ nome, descricao, funcionarioId, ativo }` | |
| `GET /vendas`, `POST`, `PUT /{id}` | `{ clienteId, produtoId, quantidade, valorFinal }` | a API define `dataVenda` |

Os `GET` devolvem uma lista com `id` e os campos acima (veja `src/types.ts`). Erros podem vir como `{ mensagem }`.

### Cuidados no backend

- Liberar CORS para `http://localhost:5173`.
- Recalcular `valorFinal`, validar o estoque e dar baixa nele (inclusive ao editar uma venda). Não confiar no valor enviado.
- Validar tipo e tamanho da foto (JPG ou PNG, até 2 MB). `fotoUrl` deve ser uma URL completa.
- Ao editar sem enviar `foto`, manter a foto atual.
- Em `[FromForm]`, o ASP.NET interpreta decimais pela cultura do servidor. O front envia `89.9`: use cultura invariante.

### Banco

As telas usam campos que ainda não estão no `banco_diagrama.sql`: o produto pertence a um fornecedor, o fornecedor
não tem mais produto obrigatório, há foto em produto e funcionário. A venda continua com um só produto.
Script (faça backup antes; não foi testado):

```sql
ALTER TABLE produtos
  ADD COLUMN id_fornecedor INT NULL,
  ADD COLUMN foto_url VARCHAR(255) NULL,
  ADD CONSTRAINT fk_produtos_fornecedor FOREIGN KEY (id_fornecedor) REFERENCES fornecedores (id_fornecedor);

UPDATE produtos p JOIN fornecedores f ON f.id_produto = p.id SET p.id_fornecedor = f.id_fornecedor;

-- confira o nome da chave com SHOW CREATE TABLE fornecedores
ALTER TABLE fornecedores DROP FOREIGN KEY fornecedores_ibfk_1, DROP COLUMN id_produto;

ALTER TABLE funcionario ADD COLUMN foto_url VARCHAR(255) NULL;
```

Nomes diferentes entre banco e JSON (ex.: `id_fornecedor` → `fornecedorId`, `status` do departamento → `ativo`)
se resolvem no mapeamento da API.

## Limitações

Busca, filtros, paginação e totais são calculados no navegador, o que serve para um volume pequeno de dados.
