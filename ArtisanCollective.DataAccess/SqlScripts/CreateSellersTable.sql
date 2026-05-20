drop table if exists Sellers;

CREATE TABLE Sellers (
FKPersonID INT PRIMARY KEY,
address VARCHAR(50),
FKZipcodeCityID INT,
HasCVR BIT NOT NULL,
CVRNumber VARCHAR(50),
FOREIGN KEY (FKPersonID) REFERENCES Persons (personID) ON DELETE CASCADE,
FOREIGN KEY (FKZipcodeCityID) REFERENCES ZipcodeCitys (zipcodeCityID)
);