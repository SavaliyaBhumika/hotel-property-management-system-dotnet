/*
USE `locl_company`;
*/
 
/*Create the table*/  

CREATE TABLE `mst_item` (
  `ItemID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `Code` varchar(10) DEFAULT NULL,
  `ItemName` varchar(61) DEFAULT NULL,
  `MapItemName_Term` varchar(61) DEFAULT NULL,
  `ItemDetail` varchar(321) DEFAULT NULL,
  `ItemType_Term` varchar(47) DEFAULT 'Service' COMMENT 'Service\nLaundry\nStock Part\nItem',
  `Status_Term` varchar(27) DEFAULT 'Active',
  `PostingAcctID` char(38) DEFAULT NULL,
  `COGSAcctID` char(38) DEFAULT NULL,
  `AssetAcctID` char(38) DEFAULT NULL,
  `PreferredVendorID` char(38) DEFAULT NULL,
  `MinStock` decimal(10,2) DEFAULT NULL,
  `MaxStock` decimal(10,2) DEFAULT NULL,
  `UnitOfMeasure_Term` varchar(37) DEFAULT 'Unit' COMMENT 'Unit\nLtr\nKG\nGram\nTon',
  `SalesPrice` decimal(10,2) DEFAULT NULL,
  `Thumbnail` varchar(261) DEFAULT NULL,
  `BarcodeText` varchar(121) DEFAULT NULL,
  `PurchasePrice` decimal(10,2) DEFAULT NULL,
  `StockOnHand` decimal(10,2) DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `CreatedOn` datetime DEFAULT NULL,
  `CreatedBy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  PRIMARY KEY (`ItemID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
