/*
USE `locl_company`;
*/


/*Create the table*/ 

CREATE TABLE `acc_usercounters` (
  `UserCounterID` char(38) NOT NULL,
  `UserID` char(38) DEFAULT NULL,
  `CounterID` char(38) DEFAULT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `TransactionPointID` char(38) DEFAULT NULL,
  `Location_Term` varchar(37) DEFAULT 'Frontdesk',
  `CounterLoginLogID` char(38) DEFAULT NULL,
  `AssignOn` datetime DEFAULT NULL,
  `AssignBy` char(38) DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `CurrentStatus_Term` varchar(27) DEFAULT 'Closed' COMMENT 'Open\nClosed\n',
  PRIMARY KEY (`UserCounterID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
