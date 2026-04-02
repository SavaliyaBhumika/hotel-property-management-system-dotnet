/*
USE `locl_company`;
*/


/*Create the table*/  

CREATE TABLE `acc_counter` (
  `CounterID` char(38) NOT NULL,
  `TransactionPointID` char(38) DEFAULT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `Location_Term` varchar(37) DEFAULT 'Frontdesk',
  `CounterDetail` varchar(371) DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `CreatedBy` char(38) DEFAULT NULL,
  `CreatedOn` datetime DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  PRIMARY KEY (`CounterID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
