-- Los reportes solo leen: SELECT y ejecutar procedimientos.
ALTER ROLE db_datareader ADD MEMBER [$(DB_USER)];
GRANT EXECUTE ON SCHEMA::dbo TO [$(DB_USER)];
GO
