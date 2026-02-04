-- --------------------------------------------------------
-- Servidor:                     127.0.0.1
-- Versão do servidor:           8.0.30 - MySQL Community Server - GPL
-- OS do Servidor:               Win64
-- HeidiSQL Versão:              12.1.0.6537
-- --------------------------------------------------------

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET NAMES utf8 */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;


-- Copiando estrutura do banco de dados para imperium
CREATE DATABASE IF NOT EXISTS `imperium` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;
USE `imperium`;

-- Copiando estrutura para tabela imperium.caixamovimento
CREATE TABLE IF NOT EXISTS `caixamovimento` (
  `CaxMovId` int NOT NULL AUTO_INCREMENT,
  `CaxMovDataHora` datetime NOT NULL,
  `CaxMovTipo` enum('ENTRADA','SAIDA') CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `CaxMovValor` decimal(10,2) NOT NULL,
  `CaxMovDescricao` varchar(255) NOT NULL,
   `PedId` INT NULL,
  `UsuId` int NOT NULL,
  PRIMARY KEY (`CaxMovId`),
  KEY `FK_CaixaMovimento_Usuario` (`UsuId`),
  CONSTRAINT `FK_CaixaMovimento_Usuario` FOREIGN KEY (`UsuId`) REFERENCES `usuario` (`UsuId`),
   CONSTRAINT fk_caixa_pedido
    FOREIGN KEY (PedId) REFERENCES pedido (PedId)
    ON DELETE SET NULL
    ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- Copiando dados para a tabela imperium.caixamovimento: ~0 rows (aproximadamente)

-- Copiando estrutura para tabela imperium.carrinho
CREATE TABLE IF NOT EXISTS `carrinho` (
  `CarId` int NOT NULL AUTO_INCREMENT,
  `CarDataCre` datetime NOT NULL,
  `CarDataAtu` datetime NOT NULL,
  `CarQtd` int NOT NULL,
  `CarTam` varchar(5) NOT NULL,
  `UsuId` int NOT NULL,
  `RoupaId` int NOT NULL,
  PRIMARY KEY (`CarId`),
  UNIQUE KEY `idx_carrinho_usuario_produto_tamanho` (`UsuId`,`RoupaId`,`CarTam`),
  KEY `FK_Carrinho_2` (`RoupaId`),
  CONSTRAINT `FK_Carrinho_1` FOREIGN KEY (`UsuId`) REFERENCES `usuario` (`UsuId`),
  CONSTRAINT `FK_Carrinho_2` FOREIGN KEY (`RoupaId`) REFERENCES `roupa` (`RoupaId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- Copiando dados para a tabela imperium.carrinho: ~0 rows (aproximadamente)

-- Copiando estrutura para tabela imperium.catroupa
CREATE TABLE IF NOT EXISTS `catroupa` (
  `CatRId` int NOT NULL AUTO_INCREMENT,
  `CatRSexo` varchar(50) NOT NULL,
  `CatRTipo` varchar(100) NOT NULL,
  `CatRSessao` varchar(100) NOT NULL,
  PRIMARY KEY (`CatRId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- Copiando dados para a tabela imperium.catroupa: ~0 rows (aproximadamente)

-- Copiando estrutura para tabela imperium.enderecoentrega
CREATE TABLE IF NOT EXISTS `enderecoentrega` (
  `EndEntId` int NOT NULL AUTO_INCREMENT,
  `EndEntRef` varchar(50) NOT NULL,
  `EndEntRua` varchar(150) NOT NULL,
  `EndEntCep` varchar(9) NOT NULL,
  `EndEntNum` int NOT NULL,
  `EndEntBairro` varchar(100) NOT NULL,
  `EndEntCid` varchar(150) NOT NULL,
  `EndEntEst` varchar(2) NOT NULL,
  `EndEntComple` varchar(100) DEFAULT NULL,
  `UsuId` int NOT NULL,
  PRIMARY KEY (`EndEntId`),
  KEY `FK_EnderecoEntrega_2` (`UsuId`),
  CONSTRAINT `FK_EnderecoEntrega_2` FOREIGN KEY (`UsuId`) REFERENCES `usuario` (`UsuId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- Copiando dados para a tabela imperium.enderecoentrega: ~0 rows (aproximadamente)

-- Copiando estrutura para tabela imperium.estoque
CREATE TABLE IF NOT EXISTS `estoque` (
  `EstoId` int NOT NULL AUTO_INCREMENT,
  `EstoNum` varchar(15) NOT NULL,
  `EstoEst` varchar(50) NOT NULL,
  `EstoCid` varchar(50) NOT NULL,
  `EstoRua` varchar(150) NOT NULL,
  `EstoBairro` varchar(100) NOT NULL,
  `EstoCep` varchar(9) NOT NULL,
  `EstoDesc` varchar(150) NOT NULL,
  PRIMARY KEY (`EstoId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- Copiando dados para a tabela imperium.estoque: ~0 rows (aproximadamente)

-- Copiando estrutura para tabela imperium.estoqueproduto
CREATE TABLE IF NOT EXISTS `estoqueproduto` (
  `EstProId` int NOT NULL AUTO_INCREMENT,
  `EstProQtd` int NOT NULL DEFAULT '0',
  `EstProDataAtu` date NOT NULL,
  `EstoId` int NOT NULL,
  `RoupaId` int NOT NULL,
  PRIMARY KEY (`EstProId`),
  UNIQUE KEY `idx_esto_roupa` (`EstoId`,`RoupaId`),
  KEY `RoupaId` (`RoupaId`),
  CONSTRAINT `estoqueproduto_ibfk_1` FOREIGN KEY (`EstoId`) REFERENCES `estoque` (`EstoId`),
  CONSTRAINT `estoqueproduto_ibfk_2` FOREIGN KEY (`RoupaId`) REFERENCES `roupa` (`RoupaId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- Copiando dados para a tabela imperium.estoqueproduto: ~0 rows (aproximadamente)

-- Copiando estrutura para tabela imperium.favorito
CREATE TABLE IF NOT EXISTS `favorito` (
  `FavProId` int NOT NULL AUTO_INCREMENT,
  `FavProData` datetime NOT NULL,
  `UsuId` int NOT NULL,
  `RoupaId` int NOT NULL,
  PRIMARY KEY (`FavProId`),
  UNIQUE KEY `idx_fav_usuario_produto` (`UsuId`,`RoupaId`),
  KEY `FK_Favorito_Roupa` (`RoupaId`),
  CONSTRAINT `FK_Favorito_Roupa` FOREIGN KEY (`RoupaId`) REFERENCES `roupa` (`RoupaId`),
  CONSTRAINT `FK_Favorito_Usuario` FOREIGN KEY (`UsuId`) REFERENCES `usuario` (`UsuId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- Copiando dados para a tabela imperium.favorito: ~0 rows (aproximadamente)

-- Copiando estrutura para tabela imperium.funcionario
CREATE TABLE IF NOT EXISTS `funcionario` (
  `UsuId` int NOT NULL,
  `FunSalario` decimal(10,2) NOT NULL,
  `FunDataAdmissao` date NOT NULL,
  `FunCargo` varchar(100) NOT NULL,
  PRIMARY KEY (`UsuId`),
  CONSTRAINT `funcionario_ibfk_1` FOREIGN KEY (`UsuId`) REFERENCES `usuario` (`UsuId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- Copiando dados para a tabela imperium.funcionario: ~0 rows (aproximadamente)

-- Copiando estrutura para tabela imperium.pagamento
CREATE TABLE IF NOT EXISTS `pagamento` (
  `PagId` int NOT NULL AUTO_INCREMENT,
  `PagDataHora` datetime NOT NULL,
  `PagValor` decimal(10,2) NOT NULL,
  `PagTransacaoCod` varchar(255) DEFAULT NULL,
  `PedId` int NOT NULL,
  PRIMARY KEY (`PagId`),
  KEY `FK_Pagamento_1` (`PedId`),
  CONSTRAINT `FK_Pagamento_1` FOREIGN KEY (`PedId`) REFERENCES `pedido` (`PedId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- Copiando dados para a tabela imperium.pagamento: ~0 rows (aproximadamente)

-- Copiando estrutura para tabela imperium.pedido
CREATE TABLE IF NOT EXISTS `pedido` (
  `PedId` int NOT NULL AUTO_INCREMENT,
  `PedData` datetime NOT NULL,
  `PedValorTotal` decimal(10,2) NOT NULL,
  `PedFormEnt` smallint NOT NULL,
  `PedStatus` smallint NOT NULL,
  `UsuId` int NOT NULL,
  `EndEntId` int NOT NULL,
  PRIMARY KEY (`PedId`),
  KEY `UsuId` (`UsuId`),
  KEY `EndEntId` (`EndEntId`),
  CONSTRAINT `pedido_ibfk_1` FOREIGN KEY (`UsuId`) REFERENCES `usuario` (`UsuId`),
  CONSTRAINT `pedido_ibfk_2` FOREIGN KEY (`EndEntId`) REFERENCES `enderecoentrega` (`EndEntId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- Copiando dados para a tabela imperium.pedido: ~0 rows (aproximadamente)

-- Copiando estrutura para tabela imperium.pedidoproduto
CREATE TABLE IF NOT EXISTS `pedidoproduto` (
  `PedProId` int NOT NULL AUTO_INCREMENT,
  `PedProQtd` int NOT NULL,
  `PedProTam` varchar(5) NOT NULL,
  `PedProPrecoUnitario` decimal(10,2) NOT NULL,
  `PedId` int NOT NULL,
  `RoupaId` int NOT NULL,
  PRIMARY KEY (`PedProId`),
  KEY `PedId` (`PedId`),
  KEY `RoupaId` (`RoupaId`),
  CONSTRAINT `pedidoproduto_ibfk_1` FOREIGN KEY (`PedId`) REFERENCES `pedido` (`PedId`),
  CONSTRAINT `pedidoproduto_ibfk_2` FOREIGN KEY (`RoupaId`) REFERENCES `roupa` (`RoupaId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- Copiando dados para a tabela imperium.pedidoproduto: ~0 rows (aproximadamente)

-- Copiando estrutura para tabela imperium.roupa
CREATE TABLE IF NOT EXISTS `roupa` (
  `RoupaId` int NOT NULL AUTO_INCREMENT,
  `RoupaNome` varchar(100) NOT NULL,
  `RoupaModelUrl` varchar(255) NOT NULL,
  `RoupaImgUrl` varchar(255) NOT NULL,
  `RoupaValor` decimal(10,2) NOT NULL,
  `CatRId` int NOT NULL,
  PRIMARY KEY (`RoupaId`),
  UNIQUE KEY `RoupaImgUrl` (`RoupaImgUrl`),
  UNIQUE KEY `idx_roupa_nome_modelo` (`RoupaNome`,`RoupaModelUrl`,`RoupaImgUrl`),
  KEY `FK_Roupa_4` (`CatRId`),
  CONSTRAINT `FK_Roupa_4` FOREIGN KEY (`CatRId`) REFERENCES `catroupa` (`CatRId`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- Copiando dados para a tabela imperium.roupa: ~0 rows (aproximadamente)

-- Copiando estrutura para tabela imperium.usuario
CREATE TABLE IF NOT EXISTS `usuario` (
  `UsuId` int NOT NULL AUTO_INCREMENT,
  `UsuUID` varchar(255) NOT NULL,
  `UsuEmail` varchar(150) NOT NULL,
  `UsuNome` varchar(255) NOT NULL,
  `UsuCpf` varchar(14) DEFAULT NULL,
  `UsuTel` varchar(15) DEFAULT NULL,
  `UsuDataNasc` date DEFAULT NULL,
  `UsuFuncao` enum('CLIENTE','FUNCIONARIO','GERENTE') CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL DEFAULT 'CLIENTE',
  PRIMARY KEY (`UsuId`),
  UNIQUE KEY `UsuUID` (`UsuUID`),
  UNIQUE KEY `UsuEmail` (`UsuEmail`),
  UNIQUE KEY `UsuCpf` (`UsuCpf`),
  UNIQUE KEY `UsuTel` (`UsuTel`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- Copiando dados para a tabela imperium.usuario: ~1 rows (aproximadamente)
INSERT INTO `usuario` (`UsuId`, `UsuUID`, `UsuEmail`, `UsuNome`, `UsuCpf`, `UsuTel`, `UsuDataNasc`, `UsuFuncao`) VALUES
	(1, 'senha123', 'ge@gmail.com', 'Edu', '1111', '22222', '2024-12-02', 'GERENTE'),
	(3, 'senha124', 'mateuspe@gmail.com', 'Mateu Pereira', 'caixamovimento', '44444', '2025-12-02', 'FUNCIONARIO');

/*!40103 SET TIME_ZONE=IFNULL(@OLD_TIME_ZONE, 'system') */;
/*!40101 SET SQL_MODE=IFNULL(@OLD_SQL_MODE, '') */;
/*!40014 SET FOREIGN_KEY_CHECKS=IFNULL(@OLD_FOREIGN_KEY_CHECKS, 1) */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40111 SET SQL_NOTES=IFNULL(@OLD_SQL_NOTES, 1) */;
imperium