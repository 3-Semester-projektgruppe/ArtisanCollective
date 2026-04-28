CREATE TABLE Jewelry (
 jewelryId   INT PRIMARY KEY IDENTITY(1,1),
 title       VARCHAR(100) NOT NULL,
 description VARCHAR(500),
 category    VARCHAR(50),
 material    VARCHAR(50),
 colour      VARCHAR(50),
 size        VARCHAR(50),
 jewelryQuantity VARCHAR(50)
);