/*
USE `locl_company`;
*/
 
/*Create the table*/  

CREATE TABLE `pro_attributes` (
  `AttributeID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `AttributeName` varchar(67) DEFAULT NULL,
  `AttributeDetail` varchar(379) DEFAULT NULL,
  `MapAttributeName_Term` varchar(67) DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `CreatedBy` char(38) DEFAULT NULL,
  `CreatedOn` datetime DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `OrderNo` int DEFAULT NULL,
  PRIMARY KEY (`AttributeID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
