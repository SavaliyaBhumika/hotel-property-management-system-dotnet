/*
USE `locl_company`;
*/


/*Create the table*/ 

CREATE TABLE `acc_accountgroup` (
  `AcctGroupID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `RefAcctGroupID` char(38) DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `GroupCode` varchar(10) DEFAULT NULL,
  `GroupName` varchar(67) DEFAULT NULL,
  `IsDefault` bit(1) DEFAULT b'0',
  `HardCodeNo` int DEFAULT NULL,
  `LevelNo` int DEFAULT NULL,
  `BalanceType_Term` char(2) DEFAULT NULL,
  `CreatedOn` datetime DEFAULT NULL,
  `CreatedBy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `OrderNo` int DEFAULT NULL,
  PRIMARY KEY (`AcctGroupID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
