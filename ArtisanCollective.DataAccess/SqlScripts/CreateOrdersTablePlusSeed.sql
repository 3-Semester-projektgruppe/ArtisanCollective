drop table if exists Orders;

CREATE TABLE Orders (
OrderID INT PRIMARY KEY IDENTITY(1,1),
CustomerNO INT NOT NULL,
DateOfOrder DATETIME
);


INSERT INTO Orders(CustomerNO) VALUES (1);

Price MONEY NOT NULL
ProductID INT NOT NULL,