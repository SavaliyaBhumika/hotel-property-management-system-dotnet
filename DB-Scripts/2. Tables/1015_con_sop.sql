/*
USE `locl_company`;
*/ 

/*Create the table*/ 

CREATE TABLE `con_sop` (
  `SOPID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `SOPType_Term` varchar(27) DEFAULT 'SOP' COMMENT 'SOP\\nScript\\n\nPolicy\nNote\n',
  `SOPName` varchar(121) DEFAULT NULL,
  `SOPDetail` varchar(3287) DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `OrderNo` int DEFAULT NULL,
  `CreatedOn` datetime DEFAULT NULL,
  `CreatedBy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `Module_Term` varchar(37) DEFAULT 'Frontdesk' COMMENT 'Frontdesk\nHousekeeping\nBackOffice\n',
  `MenuName` varchar(145) DEFAULT NULL,
  `IsSynch` bit(1) DEFAULT b'1',
  `SynchOn` datetime DEFAULT NULL,
  PRIMARY KEY (`SOPID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
