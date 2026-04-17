drop table if exists ZipcodeCitys;

CREATE TABLE ZipcodeCitys (
zipcodeCityID INT PRIMARY KEY IDENTITY(1,1),
zipcode VARCHAR(50) NOT NULL,
city VARCHAR(50) NOT NULL
);