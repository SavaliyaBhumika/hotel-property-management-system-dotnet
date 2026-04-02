/*
USE `locl_company`;
*/ 

/*Create the table*/ 

CREATE TABLE `con_term` (
  `TermID` char(38) NOT NULL,
  `TermCategoryID` char(38) DEFAULT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `TermCode` varchar(10) DEFAULT NULL,
  `TermName` varchar(345) DEFAULT NULL,
  `TermDetail` varchar(320) DEFAULT NULL,
  `IsDafault` bit(1) DEFAULT b'1',
  `HardCodeValue` varchar(45) DEFAULT NULL,
  `BackColor` varchar(8) DEFAULT NULL,
  `ForeColor` varchar(8) DEFAULT NULL,
  `iCon` varchar(161) DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `OrderNo` int DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `IsDefaultSelected` bit(1) DEFAULT b'0',
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `DefaultInput` varchar(230) DEFAULT NULL,
  PRIMARY KEY (`TermID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
