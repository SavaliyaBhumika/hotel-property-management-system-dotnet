
/*
USE `locl_company`;
*/
 
/*Create the table*/  


CREATE TABLE `res_latepaymentpolicy` (
  `LatePaymentID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `ProperyID` char(38) DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `OrderNo` int DEFAULT NULL,
  `MinDays` int DEFAULT NULL,
  `MaxDays` int DEFAULT NULL,
  `ChargePerDay` decimal(10,2) DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  PRIMARY KEY (`LatePaymentID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
