drop table if exists Customers;

CREATE TABLE Customers (
FKPersonID INT PRIMARY KEY,
address VARCHAR(50),
FKZipcodeCityID INT,
FOREIGN KEY (FKPersonID) REFERENCES Person(personID) ON DELETE CASCADE,
FOREIGN KEY (FKZipcodeCityID) REFERENCES ZipcodeCitys (zipcodeCityID)
);


DROP TABLE IF EXISTS Customers;

CREATE TABLE Customers (
CustomerID INT PRIMARY KEY IDENTITY(1,1),
Email VARCHAR(50),
PhoneNO VARCHAR(50),
CustomerAddress VARCHAR(50),
Zipcode VARCHAR(50),
City VARCHAR(50) )

INSERT INTO Customers (Email, PhoneNO, CustomerAddress, Zipcode, City) VALUES ('felle@fellemanden.dk', '12345678', 'Herover 47', '9220', 'Aalborg Ø'); 

