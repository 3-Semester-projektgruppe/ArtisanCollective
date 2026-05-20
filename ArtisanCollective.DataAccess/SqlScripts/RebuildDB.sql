--Sidst opdateret: 07-05-2026

--Drops all tables
DROP TABLE IF EXISTS Orderlines;
DROP TABLE IF EXISTS Orders;
DROP TABLE IF EXISTS Customers;
DROP TABLE IF EXISTS Products;


--Creates Products table plus 3 seeds
CREATE TABLE Products ( productID INT PRIMARY KEY IDENTITY(1,1),
productName VARCHAR(50) NOT NULL,
price money NOT NULL,
quantity INT NOT NULL,
CONSTRAINT CHK_Products_price CHECK (price >= 0),
CONSTRAINT CHK_Products_quantity CHECK (quantity >= 0)
);

INSERT INTO Products (productName, price, quantity) 
VALUES ('Armbånd af læder', 495, 1), ('Sølv ring', 800, 1), ('Halskæde med rav', 545, 2); 

--Creates Customers table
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


--Creates Order table with 3 seeds
CREATE TABLE Orders (
OrderID INT PRIMARY KEY IDENTITY(1,1),
CustomerNO INT NOT NULL,
DateOfOrder DATETIME
);

INSERT INTO Orders(CustomerNO, DateOfOrder) VALUES (1,'2026-05-06T12:55:44.943'),(2,'2026-05-06T12:55:44.943'),(3,'2026-05-06T12:55:44.943');

--Creates Orderlines table with 3 seeds per order
CREATE TABLE Orderlines (
 orderLineID INT PRIMARY KEY IDENTITY(1,1),
 orderID INT NOT NULL,
 productID INT NOT NULL,
 quantity INT NOT NULL,
 FOREIGN KEY (orderID) REFERENCES Orders(orderID),
 FOREIGN KEY (productID) REFERENCES Products(productID)
);

INSERT INTO Orderlines (orderID, ProductID, quantity) VALUES 
(1,1,1),(1,2,2),(1,3,3),
(2,1,2),(2,2,3),(2,3,1),
(3,1,3),(3,2,1),(3,3,2);