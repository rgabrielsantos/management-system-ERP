-- Cadastro de endereço para clientes e fornecedores.
-- Migração aditiva: cria a tabela enderecos e adiciona uma coluna opcional
-- (id_endereco) em cliente e fornecedores. Nenhum dado existente é alterado.

CREATE TABLE enderecos (
  id_endereco   INT AUTO_INCREMENT PRIMARY KEY,
  cep           CHAR(8)      NOT NULL,
  logradouro    VARCHAR(150) NOT NULL,
  numero        VARCHAR(10)  NOT NULL,
  complemento   VARCHAR(100) NULL,
  bairro        VARCHAR(100) NOT NULL,
  cidade        VARCHAR(100) NOT NULL,
  uf            CHAR(2)      NOT NULL,
  data_cadastro DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
  INDEX ix_enderecos_cep (cep),
  CONSTRAINT ck_enderecos_cep CHECK (cep REGEXP '^[0-9]{8}$'),
  CONSTRAINT ck_enderecos_uf CHECK (uf REGEXP '^[A-Z]{2}$')
);

-- Cada cliente/fornecedor tem no máximo um endereço, e cada endereço pertence
-- a um único dono (índice único; MySQL permite vários NULL).
ALTER TABLE cliente
  ADD COLUMN id_endereco INT NULL,
  ADD UNIQUE INDEX ux_cliente_endereco (id_endereco),
  ADD CONSTRAINT fk_cliente_endereco
    FOREIGN KEY (id_endereco) REFERENCES enderecos (id_endereco);

ALTER TABLE fornecedores
  ADD COLUMN id_endereco INT NULL,
  ADD UNIQUE INDEX ux_fornecedores_endereco (id_endereco),
  ADD CONSTRAINT fk_fornecedores_endereco
    FOREIGN KEY (id_endereco) REFERENCES enderecos (id_endereco);
