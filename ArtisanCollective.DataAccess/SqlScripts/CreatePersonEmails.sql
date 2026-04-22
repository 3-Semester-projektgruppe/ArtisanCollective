drop table if exists PersonEmails;

CREATE TABLE PersonEmails (
FKPersonID INT,
Email VARCHAR(50),
PRIMARY KEY (FKPersonID),
FOREIGN KEY (FKPersonID) REFERENCES Person (personID) ON DELETE CASCADE
);