INSERT INTO ZipcodeCitys (zipcode, city) VALUES (9220, "Aalborg ø/o");

INSERT INTO Persons (firstname, lastname, persontype, streetname, propertyNO, FKZipcodeCityID) 
VALUES ("Felix", "Mathiassen", "Seller", "Herningvej", "15a 146", 1);

INSERT INTO Sellers (FKPersonID, address, FKZipcodecityID, HasCVR, CVR)
VALUES(1, "Herningvej", 1, 1 , "131242");

INSERT INTO PersonEmails (FKPersonID, Email) VALUES (1, "felle@fellemanden.com");

INSERT INTO PersonPhoneNOs (FKPersonID, PhoneNO) VALUES (1, "13124269");