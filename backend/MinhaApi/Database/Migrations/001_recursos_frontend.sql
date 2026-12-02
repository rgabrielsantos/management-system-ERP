ALTER TABLE produtos
  ADD COLUMN id_fornecedor INT NULL,
  ADD COLUMN foto_url VARCHAR(255) NULL;

ALTER TABLE funcionario
  ADD COLUMN foto_url VARCHAR(255) NULL;

UPDATE produtos p
JOIN fornecedores f ON f.id_produto = p.id
SET p.id_fornecedor = f.id_fornecedor
WHERE p.id_fornecedor IS NULL;

ALTER TABLE produtos
  ADD INDEX ix_produtos_fornecedor (id_fornecedor),
  ADD CONSTRAINT fk_produtos_fornecedor
    FOREIGN KEY (id_fornecedor) REFERENCES fornecedores (id_fornecedor);
