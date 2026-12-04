-- Endereço opcional também para funcionários (usa a tabela criada na 002).
ALTER TABLE funcionario
  ADD COLUMN id_endereco INT NULL,
  ADD UNIQUE INDEX ux_funcionario_endereco (id_endereco),
  ADD CONSTRAINT fk_funcionario_endereco
    FOREIGN KEY (id_endereco) REFERENCES enderecos (id_endereco);
