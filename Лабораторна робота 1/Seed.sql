IF DB_ID(N'CalculatorLab23') IS NULL
    CREATE DATABASE CalculatorLab23;
GO
USE CalculatorLab23;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.IsOperatorCases',N'U') IS NULL
    CREATE TABLE dbo.IsOperatorCases (
        CaseId int NOT NULL PRIMARY KEY,
        Label nvarchar(100) NOT NULL,
        Input nvarchar(50) NULL,
        Expected bit NULL,
        CONSTRAINT CK_IsOperatorCases_Expected CHECK (
            (Input IS NULL AND Expected IS NULL) OR
            (Input IS NOT NULL AND Expected IS NOT NULL)
        )
    );

IF OBJECT_ID(N'dbo.InsertSymbolCases',N'U') IS NULL
    CREATE TABLE dbo.InsertSymbolCases (
        CaseId int NOT NULL PRIMARY KEY,
        Label nvarchar(100) NOT NULL,
        Input nvarchar(max) NULL,
        Symbol nchar(1) NOT NULL,
        Position int NOT NULL,
        Expected nvarchar(max) NULL,
        CONSTRAINT CK_InsertSymbolCases_Expected CHECK (
            (Input IS NULL AND Expected IS NULL) OR
            (Input IS NOT NULL AND Expected IS NOT NULL)
        )
    );

DELETE FROM dbo.IsOperatorCases;
INSERT INTO dbo.IsOperatorCases (CaseId, Label, Input, Expected) VALUES
    (1, N'add', N'+', 1),
    (2, N'subtract', N'-', 1),
    (3, N'divide', N'/', 1),
    (4, N'multiply', N'*', 1),
    (5, N'modulo token', N'%', 1),
    (6, N'opening parenthesis', N'(', 1),
    (7, N'closing parenthesis', N')', 1),
    (8, N'unary plus', N'p', 1),
    (9, N'unary minus', N'm', 1),
    (10, N'digit', N'7', 0),
    (11, N'unrecognized letter', N'x', 0),
    (12, N'space', N' ', 0),
    (13, N'empty string', N'', 0),
    (14, N'multiple operators', N'+-', 0),
    (15, N'raw modulo spelling', N'mod', 0),
    (16, N'leading space', N' +', 0),
    (17, N'trailing space', N'+ ', 0),
    (18, N'uppercase unary marker', N'P', 0),
    (19, N'Unicode minus', N'−', 0),
    (20, N'null reference', NULL, NULL);

DELETE FROM dbo.InsertSymbolCases;
INSERT INTO dbo.InsertSymbolCases (CaseId, Label, Input, Symbol, Position, Expected) VALUES
    (1, N'first position', N'-12', N'm', 0, N'm12'),
    (2, N'middle position', N'3*+4', N'p', 2, N'3*p4'),
    (3, N'last position', N'10+', N'-', 2, N'10-'),
    (4, N'one character', N'+', N'p', 0, N'p'),
    (5, N'same value', N'123', N'2', 1, N'123'),
    (6, N'empty input', N'', N'x', 0, N''),
    (7, N'negative position', N'123', N'x', -1, N'123'),
    (8, N'position equals length', N'123', N'x', 3, N'123'),
    (9, N'position exceeds length', N'123', N'x', 4, N'123'),
    (10, N'Unicode character', N'абв', N'ї', 1, N'аїв'),
    (11, N'space as replacement', N'123', N' ', 2, N'12 '),
    (12, N'minimum position', N'123', N'x', -2147483648, N'123'),
    (13, N'maximum position', N'123', N'x', 2147483647, N'123'),
    (14, N'null reference', NULL, N'x', 0, NULL);
COMMIT TRANSACTION;
GO
