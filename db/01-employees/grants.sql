-- La aplicación lee y escribe datos, pero no puede cambiar ni borrar tablas.
ALTER ROLE db_datareader ADD MEMBER [$(DB_USER)];
ALTER ROLE db_datawriter ADD MEMBER [$(DB_USER)];
GO
