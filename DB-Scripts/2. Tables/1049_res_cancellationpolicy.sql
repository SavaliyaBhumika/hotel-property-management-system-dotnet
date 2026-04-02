
/*
USE `locl_company`;
*/
 
/*Create the table*/  

CREATE TABLE `res_cancellationpolicy` (
  `CancellationPolicyID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `MinDays` int DEFAULT NULL,
  `MaxDays` int DEFAULT NULL,
  `DepositCancellationCharges` decimal(10,2) DEFAULT NULL,
  `RentCancellationCharges` decimal(10,2) DEFAULT NULL,
  `PolicyID` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  PRIMARY KEY (`CancellationPolicyID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
