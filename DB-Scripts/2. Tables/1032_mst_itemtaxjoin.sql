/*
USE `locl_company`;
*/
 
/*Create the table*/  

CREATE TABLE `mst_itemtaxjoin` (
  `ItemTaxID` char(38) NOT NULL,
  `ItemID` char(38) DEFAULT NULL,
  `TaxAcctID` char(38) DEFAULT NULL,
  `AssignOn` datetime DEFAULT NULL,
  `AssignBy` char(38) DEFAULT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `TAXRate` decimal(10,2) DEFAULT NULL,
  `IsTaxFlat` bit(1) DEFAULT b'0',
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `OrderNo` int DEFAULT NULL,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  PRIMARY KEY (`ItemTaxID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
