drop table if exists persons

CREATE TABLE Persons (
personID INT PRIMARY KEY IDENTITY(1,1),
firstName VARCHAR(50) NOT NULL,
lastName VARCHAR(50) NOT NULL,
personType VARCHAR(50) NOT NULL,
streetname VARCHAR(50),
propertyNO VARCHAR(50),
FKZipcodeCityID INT,
FOREIGN KEY (FKZipcodeCityID) REFERENCES
ZipcodeCitys (zipcodeCityID)
);