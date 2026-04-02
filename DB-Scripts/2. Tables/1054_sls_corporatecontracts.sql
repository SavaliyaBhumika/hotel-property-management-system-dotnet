
/*
USE `locl_company`;
*/
 
/*Create the table*/  
CREATE TABLE `usr_useraccessrights` (
  `UserID` char(38) NOT NULL,
  `AccessRightID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `AssignOn` datetime DEFAULT NULL,
  `AssignBy` char(38) DEFAULT NULL,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  PRIMARY KEY (`UserID`,`AccessRightID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
  
