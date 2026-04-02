/*
USE `locl_company`;
*/ 

/*Create the table*/ 

CREATE TABLE `con_emailconfig` (
  `EMailAccountID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `EMail` varchar(61) DEFAULT NULL,
  `DomainName` varchar(45) DEFAULT NULL,
  `SMTPAddress` varchar(61) DEFAULT NULL,
  `IncomingMailServer` varchar(121) DEFAULT NULL,
  `OutgoingMailServer` varchar(121) DEFAULT NULL,
  `UserName` varchar(61) DEFAULT NULL,
  `Password` varchar(61) DEFAULT NULL,
  `PortNo` varchar(6) DEFAULT NULL,
  `CreatedOn` datetime DEFAULT NULL,
  `CreatedBy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  PRIMARY KEY (`EMailAccountID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
