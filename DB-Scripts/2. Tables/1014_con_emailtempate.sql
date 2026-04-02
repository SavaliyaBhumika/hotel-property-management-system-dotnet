/*
USE `locl_company`;
*/ 

/*Create the table*/ 

CREATE TABLE `con_emailtempate` (
  `EMailTemplateID` char(38) NOT NULL,
  `EMailAccountID` char(38) DEFAULT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `OperationType_Term` varchar(121) DEFAULT 'Reservation Saved' COMMENT 'Reservation Saved\nReservation CheckIn\nReservation CheckOut\nFolio Balance Update\n',
  `AssignOn` datetime DEFAULT NULL,
  `AssignBy` char(38) DEFAULT NULL,
  `EMailTitle` varchar(161) DEFAULT NULL,
  `EMailBody` varchar(3270) DEFAULT NULL,
  `CreatedOn` datetime DEFAULT NULL,
  `CreatedBy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  PRIMARY KEY (`EMailTemplateID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
