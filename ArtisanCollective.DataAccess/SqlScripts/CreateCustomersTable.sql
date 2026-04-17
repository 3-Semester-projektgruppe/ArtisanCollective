drop table if exists Customers;

CREATE TABLE Customers (
FKPersonID INT PRIMARY KEY,
address VARCHAR(50),
FKZipcodeCityID INT,
FOREIGN KEY (FKPersonID) REFERENCES Person(personID) ON DELETE CASCADE,
FOREIGN KEY (FKZipcodeCityID) REFERENCES ZipcodeCitys (zipcodeCityID)
);