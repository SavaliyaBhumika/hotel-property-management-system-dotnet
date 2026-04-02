/*
USE `locl_company`;
*/
 
/*Create the table*/  

CREATE TABLE `pro_wingfloor` (
  `WingID` char(38) NOT NULL,
  `FloorID` char(38) NOT NULL,
  `CompanyID` char(38) NOT NULL,
  `PropertyID` char(38) NOT NULL,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `OrderNo` int DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `AssignOn` datetime DEFAULT NULL,
  `AssignBy` char(38) DEFAULT NULL,
  `TotalRooms` int DEFAULT '0',
  `TotalOccupancy` int DEFAULT '0',
  PRIMARY KEY (`WingID`,`FloorID`,`CompanyID`,`PropertyID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
