drop table if exists Sellers;

CREATE TABLE Sellers (
FKPersonID INT PRIMARY KEY,
address VARCHAR(255),
FKZipcodeCityID INT,
FOREIGN KEY (FKPersonID) REFERENCES Persons (personID) ON DELETE CASCADE,
FOREIGN KEY (FKZipcodeCityID) REFERENCES ZipcodeCitys (zipcodeCityID)
);