CREATE TABLE [Order] (
orderID     INT PRIMARY KEY IDENTITY(1,1),
orderNO     VARCHAR(50) NOT NULL,
date        DATETIME NOT NULL
);

CREATE TABLE OrderLine
(
    orderLineID INT PRIMARY KEY IDENTITY(1,1),
    quantity    INT NOT NULL,
    orderID     INT NOT NULL,
    FKjewelryId INT NOT NULL,
    FOREIGN KEY (orderID) REFERENCES [Order](orderID),
    FOREIGN KEY (FKjewelryId) REFERENCES Jewelry (jewelryId)
);