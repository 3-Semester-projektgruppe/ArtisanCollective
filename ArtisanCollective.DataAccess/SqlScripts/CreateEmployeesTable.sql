drop table if exists Employees;


CREATE TABLE Employees (
FKPersonID INT PRIMARY KEY,
role VARCHAR(50),
permissions VARCHAR(255),
FOREIGN KEY (FKPersonID) REFERENCES Persons (personID) ON DELETE CASCADE
);