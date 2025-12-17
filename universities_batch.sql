/*
  ЛР: SQL Server. БД «Университеты».

  ВАЖНО:
  - Скрипт рассчитан на запуск в режиме sqlcmd (в SSMS: Query -> SQLCMD Mode),
    чтобы работала переменная пути к файлу данных.
  - Положите файл universities_data.csv на машину SQL Server и укажите путь ниже.
*/

:setvar DataFile "C:\\Temp\\universities_data.csv"

/* (необязательно) Перезапуск с нуля: раскомментируйте, если нужно */
--IF DB_ID(N'Университеты') IS NOT NULL
--BEGIN
--    ALTER DATABASE [Университеты] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
--    DROP DATABASE [Университеты];
--END
--GO

/* Создание БД */
IF DB_ID(N'Университеты') IS NULL
BEGIN
    CREATE DATABASE [Университеты];
END
GO

USE [Университеты];
GO

/* Создание таблицы (поля названы кратко, латиницей) */
IF OBJECT_ID(N'dbo.univ', N'U') IS NOT NULL
    DROP TABLE dbo.univ;
GO

CREATE TABLE dbo.univ
(
    univ_id   INT            NOT NULL CONSTRAINT PK_univ PRIMARY KEY,
    univ_nm   NVARCHAR(80)   NOT NULL,
    univ_rt   TINYINT        NOT NULL CONSTRAINT CK_univ_rt CHECK (univ_rt BETWEEN 0 AND 100),
    city      NVARCHAR(20)   NOT NULL CONSTRAINT CK_univ_city CHECK (city IN (N'Москва', N'С-Петербург', N'Новосибирск')),
    fac_cnt   SMALLINT       NOT NULL CONSTRAINT CK_univ_fac CHECK (fac_cnt >= 0),
    comp_2007 DECIMAL(5,2)   NOT NULL CONSTRAINT CK_comp_2007 CHECK (comp_2007 >= 0),
    comp_2006 DECIMAL(5,2)   NOT NULL CONSTRAINT CK_comp_2006 CHECK (comp_2006 >= 0),
    comp_2005 DECIMAL(5,2)   NOT NULL CONSTRAINT CK_comp_2005 CHECK (comp_2005 >= 0),
    comp_2004 DECIMAL(5,2)   NOT NULL CONSTRAINT CK_comp_2004 CHECK (comp_2004 >= 0)
);
GO

/* Заполнение БД из текстового файла */
BULK INSERT dbo.univ
FROM '$(DataFile)'
WITH
(
    FIRSTROW = 2,
    FIELDTERMINATOR = ';',
    -- для Windows-строк (CRLF). Если у вас LF, замените на ROWTERMINATOR = '0x0a'
    ROWTERMINATOR = '0x0d0a',
    CODEPAGE = '65001',
    TABLOCK
);

SELECT COUNT(*) AS rows_loaded FROM dbo.univ;
SELECT TOP (10) * FROM dbo.univ ORDER BY univ_id;
GO

/* 1. Просмотр созданной БД. */
SELECT name, create_date, state_desc
FROM sys.databases
WHERE name = N'Университеты';
GO

/* 2. Просмотр таблицы БД. */
SELECT s.name AS [schema], t.name AS [table]
FROM sys.tables t
JOIN sys.schemas s ON s.schema_id = t.schema_id
WHERE t.name = N'univ';

SELECT TOP (5) * FROM dbo.univ ORDER BY univ_id;
GO

/* 3. Вывод описания столбцов БД. */
SELECT
    c.column_id,
    c.name AS column_name,
    TYPE_NAME(c.user_type_id) AS type_name,
    c.max_length,
    c.precision,
    c.scale,
    c.is_nullable
FROM sys.columns c
WHERE c.object_id = OBJECT_ID(N'dbo.univ')
ORDER BY c.column_id;
GO

/* 4. Измените порядок следования столбца 2-го и 3-го. */
/* В SQL Server порядок столбцов меняют пересозданием таблицы. */
CREATE TABLE dbo.univ_new
(
    univ_id   INT            NOT NULL CONSTRAINT PK_univ_new PRIMARY KEY,
    univ_rt   TINYINT        NOT NULL CONSTRAINT CK_univ_new_rt CHECK (univ_rt BETWEEN 0 AND 100),
    univ_nm   NVARCHAR(80)   NOT NULL,
    city      NVARCHAR(20)   NOT NULL CONSTRAINT CK_univ_new_city CHECK (city IN (N'Москва', N'С-Петербург', N'Новосибирск')),
    fac_cnt   SMALLINT       NOT NULL CONSTRAINT CK_univ_new_fac CHECK (fac_cnt >= 0),
    comp_2007 DECIMAL(5,2)   NOT NULL CONSTRAINT CK_new_comp_2007 CHECK (comp_2007 >= 0),
    comp_2006 DECIMAL(5,2)   NOT NULL CONSTRAINT CK_new_comp_2006 CHECK (comp_2006 >= 0),
    comp_2005 DECIMAL(5,2)   NOT NULL CONSTRAINT CK_new_comp_2005 CHECK (comp_2005 >= 0),
    comp_2004 DECIMAL(5,2)   NOT NULL CONSTRAINT CK_new_comp_2004 CHECK (comp_2004 >= 0)
);

INSERT INTO dbo.univ_new (univ_id, univ_rt, univ_nm, city, fac_cnt, comp_2007, comp_2006, comp_2005, comp_2004)
SELECT               univ_id, univ_rt, univ_nm, city, fac_cnt, comp_2007, comp_2006, comp_2005, comp_2004
FROM dbo.univ;

DROP TABLE dbo.univ;
EXEC sp_rename N'dbo.univ_new', N'univ';

SELECT c.column_id, c.name
FROM sys.columns c
WHERE c.object_id = OBJECT_ID(N'dbo.univ')
ORDER BY c.column_id;
GO

/* 5. Переименуйте столбец название университета в университет. */
EXEC sp_rename N'dbo.univ.univ_nm', N'univ', N'COLUMN';

SELECT c.column_id, c.name
FROM sys.columns c
WHERE c.object_id = OBJECT_ID(N'dbo.univ')
ORDER BY c.column_id;
GO

/* 6. Добавьте в БД четыре записи, доведя число записей до 14. */
INSERT INTO dbo.univ (univ_id, univ_rt, univ, city, fac_cnt, comp_2007, comp_2006, comp_2005, comp_2004)
VALUES
(11, 87, N'MAI',   N'Москва',       9,  8.1,  7.8,  7.5,  7.2),
(12, 86, N'SPbPU', N'С-Петербург', 19,  8.0,  7.7,  7.4,  7.1),
(13, 83, N'SibFU', N'Новосибирск', 12,  7.2,  7.0,  6.8,  6.5),
(14, 92, N'MIPT',  N'Москва',       7, 10.1,  9.8,  9.4,  9.0);

SELECT COUNT(*) AS rows_total FROM dbo.univ;
SELECT TOP (14) * FROM dbo.univ ORDER BY univ_id;
GO

/* 7. Выберите все записи таблицы. */
SELECT * FROM dbo.univ ORDER BY univ_id;
GO

/* 8. Выберите записи, относящиеся к одному городу. */
DECLARE @city NVARCHAR(20) = N'Москва';
SELECT *
FROM dbo.univ
WHERE city = @city
ORDER BY univ_rt DESC, univ_id;
GO

/* 9. Выберите пять записей с максимальным рейтингом. */
SELECT TOP (5) *
FROM dbo.univ
ORDER BY univ_rt DESC, univ_id;
GO

/* 10. Удалите четыре записи с минимальным рейтингом. */
;WITH x AS
(
    SELECT TOP (4) univ_id
    FROM dbo.univ
    ORDER BY univ_rt ASC, univ_id ASC
)
DELETE u
FROM dbo.univ u
JOIN x ON x.univ_id = u.univ_id;

SELECT COUNT(*) AS rows_after_delete FROM dbo.univ;
SELECT TOP (20) univ_id, univ, univ_rt, city FROM dbo.univ ORDER BY univ_rt ASC, univ_id;
GO

/* 11. Создайте временную таблицу со всеми записями. */
IF OBJECT_ID('tempdb..#univ_tmp') IS NOT NULL
    DROP TABLE #univ_tmp;

SELECT *
INTO #univ_tmp
FROM dbo.univ;

SELECT COUNT(*) AS tmp_rows FROM #univ_tmp;
SELECT TOP (20) * FROM #univ_tmp ORDER BY univ_id;
GO

/* 12. Добавьте столбец Средний конкурс, вычислите среднее за последние три года (2007, 2006, 2005). */
IF COL_LENGTH('dbo.univ', 'avg_comp') IS NULL
    ALTER TABLE dbo.univ ADD avg_comp DECIMAL(6,2) NULL;

UPDATE dbo.univ
SET avg_comp = (comp_2007 + comp_2006 + comp_2005) / 3.0;

SELECT univ_id, univ, comp_2007, comp_2006, comp_2005, avg_comp
FROM dbo.univ
ORDER BY avg_comp DESC, univ_id;
GO

/* 13. Обеспечьте безопасность созданной БД. */
/* Пример: создаём контейнерного (contained) пользователя только для чтения. */
ALTER DATABASE [Университеты] SET CONTAINMENT = PARTIAL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'univ_ro')
BEGIN
    CREATE USER univ_ro WITH PASSWORD = 'UnivR0_2025!';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'rl_univ_read')
BEGIN
    CREATE ROLE rl_univ_read;
END
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.database_role_members drm
    JOIN sys.database_principals r ON r.principal_id = drm.role_principal_id
    JOIN sys.database_principals m ON m.principal_id = drm.member_principal_id
    WHERE r.name = N'rl_univ_read' AND m.name = N'univ_ro'
)
BEGIN
    ALTER ROLE rl_univ_read ADD MEMBER univ_ro;
END
GRANT CONNECT TO univ_ro;
GRANT SELECT ON dbo.univ TO rl_univ_read;
DENY INSERT, UPDATE, DELETE ON dbo.univ TO rl_univ_read;
REVOKE CONNECT FROM GUEST;
ALTER DATABASE [Университеты] SET TRUSTWORTHY OFF;
GO

SELECT name, type_desc, authentication_type_desc
FROM sys.database_principals
WHERE name IN (N'univ_ro', N'rl_univ_read', N'guest');

SELECT dp.name AS principal, p.permission_name, p.state_desc
FROM sys.database_permissions p
JOIN sys.database_principals dp ON dp.principal_id = p.grantee_principal_id
WHERE dp.name IN (N'univ_ro', N'rl_univ_read')
ORDER BY dp.name, p.permission_name;
GO
