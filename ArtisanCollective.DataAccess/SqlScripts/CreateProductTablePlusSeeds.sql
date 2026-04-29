drop table if exists Products;

CREATE TABLE Products (
productID INT PRIMARY KEY IDENTITY(1,1),
productName VARCHAR(50) NOT NULL,
price money NOT NULL,
quantity INT NOT NULL
);


INSERT INTO Products (productName, price, quantity) 
VALUES ('Armbånd af læder', 495, 1), ('Sølv ring', 800, 1), ('Halskæde med rav', 545, 2); 
