/*
USE `locl_company`;
*/
 
/*Create the table*/  

CREATE TABLE `pro_roomattributes` (
  `RoomID` char(38) NOT NULL,
  `AttributeID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `OrderNo` int DEFAULT NULL,
  PRIMARY KEY (`RoomID`,`AttributeID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

