CREATE TABLE Tag (
tagId   INT PRIMARY KEY IDENTITY(1,1),
tag     VARCHAR(50) NOT NULL
);

CREATE TABLE JewelryTag (
tagId       INT NOT NULL,
jewelryId   INT NOT NULL,
PRIMARY KEY (tagId, jewelryId),
FOREIGN KEY (tagId) REFERENCES Tag(tagId),
FOREIGN KEY (jewelryId) REFERENCES Jewelry(jewelryId)
);
