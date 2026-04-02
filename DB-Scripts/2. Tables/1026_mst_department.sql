/*
USE `locl_company`;
*/


/*Create the table*/  

CREATE TABLE `mst_department` (
  `DepartmentID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `DepartmentCode` varchar(7) DEFAULT NULL,
  `DepartmentName` varchar(61) DEFAULT NULL,
  `DepartmentDetail` varchar(320) DEFAULT NULL,
  `OrderNo` int DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `HeadOfDeptID` char(38) DEFAULT NULL,
  `TotalEmployees` int DEFAULT NULL,
  PRIMARY KEY (`DepartmentID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
