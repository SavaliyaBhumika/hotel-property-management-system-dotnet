
/*
USE `locl_company`;
*/
 
/*Create the table*/  

CREATE TABLE `usr_counterloginfo` (
  `CounterLogID` char(38) NOT NULL,
  `UserID` char(38) DEFAULT NULL,
  `CounterID` char(38) DEFAULT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `LogInDateTime` datetime DEFAULT NULL,
  `LogOutDateTime` datetime DEFAULT NULL,
  `CounterCloseID` char(38) DEFAULT NULL,
  `OpeningAmt` decimal(12,2) DEFAULT NULL,
  `DropAmt` decimal(10,2) DEFAULT NULL,
  `TotalReceived` decimal(10,2) DEFAULT NULL,
  `TotalPaidOut` decimal(10,2) DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  PRIMARY KEY (`CounterLogID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

 