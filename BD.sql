CREATE DATABASE NpsDb;
GO
USE NpsDb;
GO
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY,
    Username NVARCHAR(50) UNIQUE NOT NULL,
    Password NVARCHAR(MAX) NOT NULL, -- NOTA: En la vida real esto sería un HASH
    Role NVARCHAR(20) NOT NULL, -- 'Admin' o 'Votante' (Punto a)
    AccessFailedCount INT DEFAULT 0, -- (Punto h)
    IsBlocked BIT DEFAULT 0, -- (Punto h)
    HasVoted BIT DEFAULT 0, -- (Punto e)
    RefreshToken NVARCHAR(MAX) NULL, -- (Punto j)
    RefreshTokenExpiryTime DATETIME NULL -- (Punto j)
);

CREATE TABLE Votes (
    Id INT PRIMARY KEY IDENTITY,
    UserId INT FOREIGN KEY REFERENCES Users(Id),
    Score INT CHECK (Score >= 0 AND Score <= 10), -- (Punto c)
    CreatedAt DATETIME DEFAULT GETDATE()
);

-- Insertar un Admin y un Votante de prueba
INSERT INTO Users (Username, Password, Role) 
VALUES ('admin', 'admin123', 'Admin'), ('nicole_dev', 'user123', 'Votante');