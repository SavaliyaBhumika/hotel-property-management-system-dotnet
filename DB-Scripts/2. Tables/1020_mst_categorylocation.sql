/*
USE `locl_company`;
*/


/*Create the table*/  
CREATE TABLE `mst_categorylocation` (
  `CategoryLocationID` char(38) NOT NULL,
  `CategoryID` char(38) DEFAULT NULL,
  `TransactionPointID` char(38) DEFAULT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `Location_Term` varchar(27) DEFAULT 'Frontdesk',
  `AssignOn` datetime DEFAULT NULL,
  `AssignBy` char(38) DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  PRIMARY KEY (`CategoryLocationID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
