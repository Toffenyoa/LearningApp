/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET NAMES utf8 */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

CREATE DATABASE IF NOT EXISTS `learningapp` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_uca1400_ai_ci */;
USE `learningapp`;

CREATE TABLE IF NOT EXISTS `answers` (
  `ID` int(11) NOT NULL AUTO_INCREMENT,
  `Question_ID` int(11) NOT NULL,
  `Answer_Text` varchar(512) NOT NULL,
  `Answer_Value` tinyint(1) NOT NULL,
  PRIMARY KEY (`ID`),
  UNIQUE KEY `ID` (`ID`,`Question_ID`),
  KEY `Question_ID` (`Question_ID`),
  CONSTRAINT `1` FOREIGN KEY (`Question_ID`) REFERENCES `questions` (`ID`)
) ENGINE=InnoDB AUTO_INCREMENT=1220 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

CREATE TABLE IF NOT EXISTS `categories` (
  `ID` int(11) NOT NULL AUTO_INCREMENT,
  `Name` varchar(32) NOT NULL,
  PRIMARY KEY (`ID`),
  UNIQUE KEY `Name` (`Name`)
) ENGINE=InnoDB AUTO_INCREMENT=262 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

CREATE TABLE IF NOT EXISTS `questions` (
  `ID` int(11) NOT NULL AUTO_INCREMENT,
  `Question_Text` varchar(1024) NOT NULL,
  `Category_ID` int(11) NOT NULL,
  PRIMARY KEY (`ID`),
  KEY `fk_questions_category_ID` (`Category_ID`),
  CONSTRAINT `fk_questions_category_ID` FOREIGN KEY (`Category_ID`) REFERENCES `categories` (`ID`)
) ENGINE=InnoDB AUTO_INCREMENT=306 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

CREATE TABLE IF NOT EXISTS `tests` (
  `ID` int(11) NOT NULL AUTO_INCREMENT,
  `User_ID` int(11) NOT NULL,
  `Score` int(11) NOT NULL,
  PRIMARY KEY (`ID`),
  KEY `User_ID` (`User_ID`),
  CONSTRAINT `1` FOREIGN KEY (`User_ID`) REFERENCES `users` (`ID`),
  CONSTRAINT `CONSTRAINT_4` CHECK (`Score` between 0 and 100)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

CREATE TABLE IF NOT EXISTS `tests_questions` (
  `Test_ID` int(11) NOT NULL,
  `Question_ID` int(11) NOT NULL,
  `Slot` int(11) NOT NULL,
  PRIMARY KEY (`Test_ID`,`Question_ID`),
  KEY `Question_ID` (`Question_ID`),
  CONSTRAINT `1` FOREIGN KEY (`Test_ID`) REFERENCES `tests` (`ID`),
  CONSTRAINT `2` FOREIGN KEY (`Question_ID`) REFERENCES `questions` (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

CREATE TABLE IF NOT EXISTS `tests_questions_answers` (
  `Test_ID` int(11) NOT NULL,
  `Question_ID` int(11) NOT NULL,
  `Answer_ID` int(11) NOT NULL,
  PRIMARY KEY (`Test_ID`,`Question_ID`,`Answer_ID`),
  KEY `Answer_ID` (`Answer_ID`,`Question_ID`),
  CONSTRAINT `1` FOREIGN KEY (`Test_ID`, `Question_ID`) REFERENCES `tests_questions` (`Test_ID`, `Question_ID`),
  CONSTRAINT `2` FOREIGN KEY (`Answer_ID`, `Question_ID`) REFERENCES `answers` (`ID`, `Question_ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

CREATE TABLE IF NOT EXISTS `users` (
  `ID` int(11) NOT NULL AUTO_INCREMENT,
  `Name` varchar(64) NOT NULL,
  `EMail` varchar(64) NOT NULL,
  `PWD_Hash` varchar(256) NOT NULL,
  PRIMARY KEY (`ID`),
  UNIQUE KEY `Name` (`Name`),
  UNIQUE KEY `EMail` (`EMail`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

CREATE TABLE IF NOT EXISTS `users_questions` (
  `User_ID` int(11) NOT NULL,
  `Question_ID` int(11) NOT NULL,
  `Score` int(11) NOT NULL DEFAULT 0,
  `Attempts` int(11) NOT NULL DEFAULT 0,
  `Correct` int(11) NOT NULL DEFAULT 0,
  PRIMARY KEY (`User_ID`,`Question_ID`),
  KEY `Question_ID` (`Question_ID`),
  CONSTRAINT `1` FOREIGN KEY (`Question_ID`) REFERENCES `questions` (`ID`),
  CONSTRAINT `2` FOREIGN KEY (`User_ID`) REFERENCES `users` (`ID`),
  CONSTRAINT `CONSTRAINT_1` CHECK (`Attempts` >= 0),
  CONSTRAINT `CONSTRAINT_2` CHECK (`Correct` >= 0),
  CONSTRAINT `CONSTRAINT_3` CHECK (`Correct` <= `Attempts`),
  CONSTRAINT `CONSTRAINT_4` CHECK (`Score` between 0 and 100)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

/*!40103 SET TIME_ZONE=IFNULL(@OLD_TIME_ZONE, 'system') */;
/*!40101 SET SQL_MODE=IFNULL(@OLD_SQL_MODE, '') */;
/*!40014 SET FOREIGN_KEY_CHECKS=IFNULL(@OLD_FOREIGN_KEY_CHECKS, 1) */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40111 SET SQL_NOTES=IFNULL(@OLD_SQL_NOTES, 1) */;
