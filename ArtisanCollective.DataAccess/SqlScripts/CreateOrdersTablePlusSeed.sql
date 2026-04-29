drop table if exists Orders;

CREATE TABLE Orders (
OrderID INT PRIMARY KEY IDENTITY(1,1),
ProductID INT NOT NULL,
CustomerNO INT NOT NULL,
Price MONEY NOT NULL
);


INSERT INTO Orders(ProductID, CustomerNO, Price) VALUES (1, 1, 545);