/*
USE `locl_company`;
*/


/*Create the table*/  

CREATE TABLE `mst_documents` (
  `DocumentID` char(38) NOT NULL,
  `AssociattionID` char(38) DEFAULT NULL,
  `AssociationType_Term` varchar(120) DEFAULT NULL,
  `DocumentType_Term` varchar(61) DEFAULT '.PDF' COMMENT '''.PDF, .JPEG, .JPG, .PNG, .XLS, .XLSX''',
  `DocumentTitle` varchar(160) DEFAULT NULL,
  `FileName` varchar(160) DEFAULT NULL,
  `DocumentPath` varchar(161) DEFAULT NULL,
  `Note` varchar(321) DEFAULT NULL,
  `DocumentNo` varchar(27) DEFAULT NULL,
  `ValidTill` datetime DEFAULT NULL,
  `Thumbnail` varchar(321) DEFAULT NULL,
  `Status_Term` varchar(27) DEFAULT 'Uploaded' COMMENT '''Uploaded, Varified, InReview, Rejected, Expired''',
  `UploadedBy` char(38) DEFAULT NULL,
  `UploadedOn` datetime DEFAULT NULL,
  `IsActive` bit(1) DEFAULT NULL,
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `SeqNo` bigint NOT NULL AUTO_INCREMENT,
  `RefDocumentID` char(38) DEFAULT NULL,
  `OrderNo` int DEFAULT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  PRIMARY KEY (`DocumentID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
