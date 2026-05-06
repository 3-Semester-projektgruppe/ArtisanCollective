DROP TABLE IF EXISTS Customers;

CREATE TABLE Customers (
CustomerID INT PRIMARY KEY IDENTITY(1,1),
Email VARCHAR(50),
PhoneNO VARCHAR(50),
CustomerAddress VARCHAR(50),
Zipcode VARCHAR(50),
City VARCHAR(50) )

INSERT INTO Customers (Email, PhoneNO, CustomerAddress, Zipcode, City) VALUES ('felle@fellemanden.dk', '12345678', 'Herover 47', '9220', 'Aalborg Ø'); 
INSERT INTO Customers (Email, PhoneNO, CustomerAddress, Zipcode, City) VALUES ('daste@fellemanden.dk', '87654321', 'Derover 42', '9220', 'Aalborg Ø');
INSERT INTO Customers (Email, PhoneNO, CustomerAddress, Zipcode, City) VALUES ('nanna@fellemanden.dk', '11223344', 'Herover 44', '9220', 'Aalborg Ø');