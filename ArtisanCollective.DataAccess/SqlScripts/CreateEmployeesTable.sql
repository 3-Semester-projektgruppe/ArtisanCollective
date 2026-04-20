drop table if exists Employees;


CREATE TABLE Employees (
FKPersonID INT PRIMARY KEY,
jobTitle VARCHAR(50),
role VARCHAR(50),
FOREIGN KEY (FKPersonID) REFERENCES Persons (personID) ON DELETE CASCADE
);