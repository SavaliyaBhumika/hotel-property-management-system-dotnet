/*
USE `locl_company`;
*/


/*Create the table*/ 
CREATE TABLE `con_dbconnection` (
  `DBConnectionID` char(38) NOT NULL,
  `ConnectionName` varchar(120) DEFAULT NULL,
  `Server` varchar(24) DEFAULT NULL,
  `PortNo` varchar(6) DEFAULT NULL,
  `UserName` varchar(37) DEFAULT NULL,
  `Password` varchar(37) DEFAULT NULL,
  `DBConnectionString` varchar(450) DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `UpdateBuy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `TotalDBs` int DEFAULT NULL,
  PRIMARY KEY (`DBConnectionID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
   
