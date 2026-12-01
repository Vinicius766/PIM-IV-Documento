-- Script: adiciona coluna IMAGEM (varbinary(max)) na tabela PRODUTOS_INFO_NUTRICIONAL
-- Faça backup do banco antes de executar.
-- Execute este script no banco de dados usado pela aplicação (SQL Server).
-- reclicado não é necessário executar novamente, pois a coluna já foi adicionada. como tambem as imagens ficam salvas no banco de dados, então não é necessário executar novamente.
IF NOT EXISTS (
	SELECT 1 FROM sys.columns
	WHERE Name = N'IMAGEM'
	  AND Object_ID = Object_ID(N'dbo.PRODUTOS_INFO_NUTRICIONAL')
)
BEGIN
	ALTER TABLE dbo.PRODUTOS_INFO_NUTRICIONAL
	ADD IMAGEM VARBINARY(MAX) NULL;

	PRINT 'Coluna IMAGEM adicionada com sucesso.';
END
ELSE
BEGIN
	PRINT 'Coluna IMAGEM já existe na tabela PRODUTOS_INFO_NUTRICIONAL.';
END
