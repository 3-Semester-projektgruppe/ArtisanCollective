drop table if exists PersonPhoneNOs;

CREATE TABLE PersonPhoneNOs (
FKPersonID INT,
phoneNO VARCHAR(20),
PRIMARY KEY (FKPersonID),
FOREIGN KEY (FKPersonID) REFERENCES Person(personID) ON DELETE CASCADE
);