
/*
USE `locl_company`;
*/
 
/*Create the table*/  

CREATE TABLE `pro_ratecard` (
  `RateID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `RateCode` varchar(7) DEFAULT NULL,
  `RateName` varchar(45) DEFAULT NULL,
  `MapRateName_Term` varchar(45) DEFAULT NULL,
  `RateDetail` varchar(3270) DEFAULT NULL,
  `StayType_Term` varchar(27) DEFAULT 'Monthly' COMMENT 'Daily\nMonthly',
  `RateType_Term` varchar(37) DEFAULT 'Room Rate' COMMENT 'Room Rate\nCorporate Rate\nService Package\nPackage\n\n',
  `PostingAcctID` char(38) DEFAULT NULL,
  `StartDate` datetime DEFAULT NULL,
  `EndDate` datetime DEFAULT NULL,
  `PostingFrequency_Term` varchar(27) DEFAULT 'Daily' COMMENT 'Daily\nMonthly\n',
  `PkgNoOfNight` int DEFAULT NULL,
  `Policy` varchar(3271) DEFAULT NULL,
  `IsAvailableOnIRS` bit(1) DEFAULT b'0',
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `CreatedOn` datetime DEFAULT NULL,
  `CreatedBy` char(38) DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `TotalReservations` int DEFAULT NULL,
  `pro_RateCardcol` varchar(45) DEFAULT NULL,
  `IsWithServices` bit(1) DEFAULT b'1',
  PRIMARY KEY (`RateID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
