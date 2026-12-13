USE sistema_gestao;

ALTER TABLE usuarios
  ADD COLUMN codigo_2fa_hash VARCHAR(255) NULL,
  ADD COLUMN codigo_2fa_expira DATETIME NULL,
  ADD COLUMN codigo_2fa_tentativas INT NOT NULL DEFAULT 0;

CREATE DATABASE IF NOT EXISTS sistema_gestao DEFAULT CHARACTER SET utf8mb4;
USE sistema_gestao;

CREATE TABLE enderecos (
  id_endereco INT AUTO_INCREMENT PRIMARY KEY,
  cep CHAR(8) NOT NULL,
  logradouro VARCHAR(150) NOT NULL,
  numero VARCHAR(10) NOT NULL,
  complemento VARCHAR(100) NULL,
  bairro VARCHAR(100) NOT NULL,
  cidade VARCHAR(100) NOT NULL,
  uf CHAR(2) NOT NULL,
  data_cadastro DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  INDEX ix_enderecos_cep (cep),
  CONSTRAINT ck_enderecos_cep CHECK (cep REGEXP '^[0-9]{8}$'),
  CONSTRAINT ck_enderecos_uf CHECK (uf REGEXP '^[A-Z]{2}$')
);

CREATE TABLE cliente (
  Id INT AUTO_INCREMENT PRIMARY KEY,
  Nome VARCHAR(150) NOT NULL,
  Email VARCHAR(150) NULL,
  Cpf VARCHAR(11) NOT NULL,
  Ativo BOOLEAN NOT NULL DEFAULT TRUE,
  id_endereco INT NULL,
  UNIQUE INDEX ux_cliente_endereco (id_endereco),
  CONSTRAINT fk_cliente_endereco FOREIGN KEY (id_endereco)
    REFERENCES enderecos (id_endereco)
);

CREATE TABLE fornecedores (
  id_fornecedor INT AUTO_INCREMENT PRIMARY KEY,
  id_produto INT NULL,
  cnpj VARCHAR(14) NOT NULL,
  data_cadastro DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  email VARCHAR(150) NULL,
  telefone VARCHAR(20) NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  nome VARCHAR(150) NOT NULL,
  id_endereco INT NULL,
  INDEX ix_fornecedores_produto (id_produto),
  UNIQUE INDEX ux_fornecedores_endereco (id_endereco),
  CONSTRAINT fk_fornecedores_endereco FOREIGN KEY (id_endereco)
    REFERENCES enderecos (id_endereco)
);

CREATE TABLE produtos (
  id INT AUTO_INCREMENT PRIMARY KEY,
  id_fornecedor INT NULL,
  nome VARCHAR(150) NOT NULL,
  preco DECIMAL(10,2) NOT NULL,
  estoque INT NOT NULL DEFAULT 0,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  foto_url VARCHAR(255) NULL,
  INDEX ix_produtos_fornecedor (id_fornecedor)
);

ALTER TABLE fornecedores
  ADD CONSTRAINT fk_fornecedores_produto FOREIGN KEY (id_produto)
    REFERENCES produtos (id);
ALTER TABLE produtos
  ADD CONSTRAINT fk_produtos_fornecedor FOREIGN KEY (id_fornecedor)
    REFERENCES fornecedores (id_fornecedor);

CREATE TABLE funcionario (
  id_funcionario INT AUTO_INCREMENT PRIMARY KEY,
  nome VARCHAR(150) NOT NULL,
  data_inicio DATE NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  foto_url VARCHAR(255) NULL,
  id_endereco INT NULL,
  UNIQUE INDEX ux_funcionario_endereco (id_endereco),
  CONSTRAINT fk_funcionario_endereco FOREIGN KEY (id_endereco)
    REFERENCES enderecos (id_endereco)
);

CREATE TABLE departamento (
  id_departamento INT AUTO_INCREMENT PRIMARY KEY,
  id_funcionario INT NOT NULL,
  nome VARCHAR(100) NOT NULL,
  descricao VARCHAR(255) NULL,
  status BOOLEAN NOT NULL DEFAULT TRUE,
  CONSTRAINT fk_departamento_funcionario FOREIGN KEY (id_funcionario)
    REFERENCES funcionario (id_funcionario)
);

CREATE TABLE vendas (
  id_venda INT AUTO_INCREMENT PRIMARY KEY,
  id_cliente INT NOT NULL,
  id_produto INT NOT NULL,
  valor_final DECIMAL(10,2) NOT NULL,
  data_venda DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  quantidade INT NOT NULL,
  INDEX ix_vendas_data (data_venda),
  CONSTRAINT fk_vendas_cliente FOREIGN KEY (id_cliente) REFERENCES cliente (Id),
  CONSTRAINT fk_vendas_produto FOREIGN KEY (id_produto) REFERENCES produtos (id)
);

CREATE TABLE usuarios (
  id INT AUTO_INCREMENT PRIMARY KEY,
  nome VARCHAR(150) NOT NULL,
  email VARCHAR(150) NOT NULL UNIQUE,
  senha_hash VARCHAR(255) NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  codigo_2fa_hash VARCHAR(255) NULL,
  codigo_2fa_expira DATETIME NULL,
  codigo_2fa_tentativas INT NOT NULL DEFAULT 0
);

USE sistema_gestao;

ALTER TABLE usuarios
  ADD COLUMN codigo_2fa_hash VARCHAR(255) NULL,
  ADD COLUMN codigo_2fa_expira DATETIME NULL,
  ADD COLUMN codigo_2fa_tentativas INT NOT NULL DEFAULT 0;