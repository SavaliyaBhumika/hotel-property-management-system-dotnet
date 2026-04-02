/*
USE `locl_company`;
*/


/*Create the table*/  
 CREATE TABLE `mst_category` (
  `CategoryID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `Code` varchar(7) DEFAULT NULL,
  `CategoryName` varchar(57) DEFAULT NULL,
  `MapCategoryName_Term` varchar(57) DEFAULT NULL,
  `CategoryDetail` varchar(327) DEFAULT NULL,
  `RefCategoryID` char(38) DEFAULT NULL,
  `Status_Term` varchar(27) DEFAULT 'Active' COMMENT 'Active\nBlock\n',
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `CreatedBy` char(38) DEFAULT NULL,
  `CreatedOn` datetime DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `LevelNo` int DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `OrderNo` int DEFAULT NULL,
  PRIMARY KEY (`CategoryID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
