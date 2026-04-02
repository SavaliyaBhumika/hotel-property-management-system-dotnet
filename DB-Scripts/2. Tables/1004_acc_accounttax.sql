/*
USE `locl_company`;
*/


/*Create the table*/ 

CREATE TABLE `acc_accounttax` (
  `AcctTaxID` char(38) NOT NULL,
  `AcctID` char(38) DEFAULT NULL,
  `TAXAcctID` char(38) DEFAULT NULL,
  `TAXRate` decimal(10,2) DEFAULT NULL,
  `IsTAXFlat` bit(1) DEFAULT b'0',
  `CompanyID` char(38) DEFAULT NULL,
  `AssignOn` datetime DEFAULT NULL,
  `AssignBy` char(38) DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `OrderNo` int DEFAULT NULL,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  PRIMARY KEY (`AcctTaxID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
