/*
USE `locl_company`;
*/ 

/*Create the table*/ 

CREATE TABLE `con_termcategory` (
  `TermCategoryID` char(38) NOT NULL,
  `CategoryName` varchar(61) DEFAULT NULL,
  `CategoryDetail` varchar(320) DEFAULT NULL,
  `OrderNo` int DEFAULT NULL,
  PRIMARY KEY (`TermCategoryID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
