CREATE TABLE JewelryItem (
productNo       INT PRIMARY KEY IDENTITY(1,1),
FKjewelryId     INT NOT NULL,
FOREIGN KEY (FKjewelryId) REFERENCES Jewelry(jewelryId)
);
