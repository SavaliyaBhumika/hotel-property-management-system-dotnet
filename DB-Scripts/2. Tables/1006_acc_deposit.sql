/*
USE `locl_company`;
*/


/*Create the table*/ 

CREATE TABLE `acc_deposit` (
  `DepositID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `DepositName` varchar(67) DEFAULT NULL,
  `MapDepositName_Term` varchar(67) DEFAULT NULL,
  `DepositDetail` varchar(321) DEFAULT NULL,
  `DepositAmount` decimal(10,2) DEFAULT NULL,
  `IsDepositFlat` bit(1) DEFAULT b'0',
  `DepositType_Term` varchar(37) DEFAULT 'Accommodation' COMMENT 'Accommodation\nFood Charges\nElectric Charges\nService Charges\nMisc',
  `PostingAcctID` char(38) DEFAULT NULL,
  `CreatedOn` datetime DEFAULT NULL,
  `CreatedBy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  PRIMARY KEY (`DepositID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
