/*
USE `locl_company`;
*/


/*Create the table*/ 

CREATE TABLE `acc_account` (
  `AcctID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `AcctGroupID` char(38) DEFAULT NULL,
  `ParentAcctGroupID` char(38) DEFAULT NULL,
  `BalanceType_Term` char(2) DEFAULT 'CR' COMMENT 'CR\nDB\n',
  `IsDefaultAccount` bit(1) DEFAULT b'0',
  `HardCodeNo` int DEFAULT NULL,
  `AccountPurpose_Term` varchar(27) DEFAULT 'MOP Account' COMMENT 'MOP Account\\nAccommodation Account\\nItem Account\\nService Account\nTAX Account\n',
  `OpeningBalance` decimal(10,2) DEFAULT NULL,
  `CurrentBalance` decimal(10,2) DEFAULT NULL,
  `IsTAXFlat` bit(1) DEFAULT b'0',
  `TAXRate` decimal(10,2) DEFAULT NULL,
  `IsTAXRefundable` bit(1) DEFAULT b'1',
  `MOP_Term` varchar(17) DEFAULT 'CASH' COMMENT 'CASH\nCARD\nBANK TRANSFER\nCHEQUE\n\n',
  `DisplayName` varchar(19) DEFAULT NULL,
  `AccountName` varchar(19) DEFAULT NULL,
  `AccountCode` varchar(7) DEFAULT NULL,
  `CreatedOn` datetime DEFAULT NULL,
  `CreatedBy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `OrderNo` int DEFAULT NULL,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  PRIMARY KEY (`AcctID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
