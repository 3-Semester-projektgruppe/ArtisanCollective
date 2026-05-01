CREATE TABLE JewelryPrice (
priceId     INT PRIMARY KEY IDENTITY(1,1),
price       DECIMAL(10,2) NOT NULL,
date        DATETIME NOT NULL,
FKjewelryId INT NOT NULL,
FOREIGN KEY (FKjewelryId) REFERENCES Jewelry(jewelryId)
);
