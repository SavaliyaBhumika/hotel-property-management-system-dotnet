/*
USE `locl_company`;
*/


/*Create the table*/ 

CREATE TABLE `acc_fynancialyear` (
  `FynancialYearID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `Label` varchar(75) DEFAULT NULL,
  `StartDate` datetime DEFAULT NULL,
  `EndDate` datetime DEFAULT NULL,
  `Status_Term` varchar(27) DEFAULT 'Closed' COMMENT 'Closed\nRunning\nComing\n',
  `TotalAsset` decimal(19,2) DEFAULT NULL,
  `TotalIncome` decimal(18,2) DEFAULT NULL,
  `TotalExpense` decimal(19,2) DEFAULT NULL,
  `TotalLiability` decimal(19,2) DEFAULT NULL,
  `TotalPAndL` decimal(19,2) DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  PRIMARY KEY (`FynancialYearID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
