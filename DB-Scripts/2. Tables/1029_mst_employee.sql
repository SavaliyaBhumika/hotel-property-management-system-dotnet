/*
USE `locl_company`;
*/


/*Create the table*/  

CREATE TABLE `mst_employee` (
  `EmployeeID` char(38) NOT NULL,
  `EmployeeCode` varchar(7) DEFAULT NULL,
  `FName` varchar(67) DEFAULT NULL,
  `MName` varchar(67) DEFAULT NULL,
  `LName` varchar(45) DEFAULT NULL,
  `DisplayName` varchar(210) DEFAULT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `DepartmentID` char(38) DEFAULT NULL,
  `IsSystemUser` bit(1) DEFAULT b'1',
  `UserID` char(38) DEFAULT NULL,
  `Gender_Term` varchar(7) DEFAULT 'Male' COMMENT 'Male\nFemale\n',
  `Designation_Term` varchar(47) DEFAULT NULL,
  `DateOfJoining` datetime DEFAULT NULL,
  `DateOfLeaving` datetime DEFAULT NULL,
  `Status_Term` varchar(37) DEFAULT 'Active' COMMENT 'Active\nBlock',
  `BloodGroup_Term` varchar(5) DEFAULT 'B+' COMMENT 'B+\nA+\nB-\nA-\nAB+\nAB-\nO+\nO-',
  `MaritalStatu_Term` varchar(27) DEFAULT 'UnMarried' COMMENT 'Married\nUnMarried\nWidow\n',
  `PresentAddressID` char(38) DEFAULT NULL,
  `PermenantAddressID` char(38) DEFAULT NULL,
  `IsDocumentUploaded` bit(1) DEFAULT b'1',
  `IsDocumentVarified` bit(1) DEFAULT b'0',
  `DocumentVarifiedOn` datetime DEFAULT NULL,
  `DocumentVarifiedBy` char(38) DEFAULT NULL,
  `ReasonForLeaving_Term` varchar(120) DEFAULT NULL,
  `MobileNo` varchar(13) DEFAULT NULL,
  `PhoneNo` varchar(13) DEFAULT NULL,
  `ExtNo` varchar(5) DEFAULT NULL,
  `EmployementType_Term` varchar(27) DEFAULT 'Full Time' COMMENT 'Full Time,\nParttime,\nContract\n',
  `ProfilePic` varchar(320) DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `CreatedBy` char(38) DEFAULT NULL,
  `CreatedOn` datetime DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  PRIMARY KEY (`EmployeeID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
