drop table if exists persons

CREATE TABLE Persons (
personID INT PRIMARY KEY IDENTITY(1,1),
firstName VARCHAR(100) NOT NULL,
lastName VARCHAR(100) NOT NULL,
personType VARCHAR(50) NOT NULL
);