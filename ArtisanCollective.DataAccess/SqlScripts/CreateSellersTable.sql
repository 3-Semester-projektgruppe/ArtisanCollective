drop table if exists Sellers;


CREATE TABLE Sellers (
id int identity(1,1),
firstName varchar(50),
lastName varchar(50), 
phoneNO varchar(50), 
email varchar(50), 
[address] varchar(50), 
zipcode varchar(50),
city varchar(50))