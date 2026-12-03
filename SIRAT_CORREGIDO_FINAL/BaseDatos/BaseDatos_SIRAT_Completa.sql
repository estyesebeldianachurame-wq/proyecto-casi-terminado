-- =====================================================
--  SIRAT - Sistema de Registro de Menores Desaparecidos
--  BASE DE DATOS COMPLETA (SQL Server)
--
--  Ejecutar TODO el archivo de una sola vez (boton Ejecutar o F5)
--  en SQL Server Management Studio.
--  Deja lista la base "Desaparecidos" para el programa: tablas,
--  los 4 estados del caso y el usuario para entrar.
--
--  Para entrar al programa:   usuario = admin    contrasena = 1234
-- =====================================================

-- OJO: si ya tienes una base "Desaparecidos" VIEJA en tu computador,
-- primero hay que borrarla (se pierden sus datos). Cierra el programa y
-- las otras ventanas de consulta, quita los -- de estas 4 lineas,
-- ejecutalas SOLAS, vuelve a poner los -- y despues ejecuta todo el archivo:
--
-- USE master
-- ALTER DATABASE Desaparecidos SET SINGLE_USER WITH ROLLBACK IMMEDIATE
-- DROP DATABASE Desaparecidos
-- GO

-- ---------- 1. LA BASE ----------

CREATE DATABASE Desaparecidos
GO

USE Desaparecidos
GO

-- ---------- 2. TABLAS (en el orden en que se necesitan) ----------

-- Estados en los que puede estar un caso (FrmCaso y FrmReportes los buscan por nombre)
CREATE TABLE ESTADO_CASO (
    ID_Estado     INT IDENTITY(1,1) PRIMARY KEY,
    Nombre_Estado VARCHAR(30) NOT NULL UNIQUE
)
GO

-- Personal que trabaja en el sistema (FrmPersonal)
-- Unidad no tiene casilla en la pantalla: si no se envia, la base pone "Unidad SIRAT"
CREATE TABLE PERSONAL (
    ID_Personal INT IDENTITY(1,1) PRIMARY KEY,
    Nombres     VARCHAR(60) NOT NULL,
    ApellidoP   VARCHAR(40) NOT NULL,
    ApellidoM   VARCHAR(40),
    CI          INT NOT NULL UNIQUE,
    Cargo       VARCHAR(40),
    Unidad      VARCHAR(80) DEFAULT 'Unidad SIRAT',
    Telefono    VARCHAR(20),
    Correo      VARCHAR(100),
    Estado      VARCHAR(20)
)
GO

-- Usuarios que pueden entrar al sistema (FrmLogin y FrmUsuario)
-- Rol: Administrador o Investigador (FrmLogin lo guarda en mayusculas)
CREATE TABLE USUARIO (
    ID_Usuario  INT IDENTITY(1,1) PRIMARY KEY,
    ID_Personal INT,
    Usuario     VARCHAR(20) NOT NULL UNIQUE,
    Contrasena  VARCHAR(50) NOT NULL,
    Rol         VARCHAR(20),
    Estado      VARCHAR(20),
    FOREIGN KEY (ID_Personal) REFERENCES PERSONAL(ID_Personal)
)
GO

-- Casos (FrmCaso): cada caso tiene un estado y un departamento
CREATE TABLE CASO (
    ID_Caso      INT IDENTITY(1,1) PRIMARY KEY,
    Nro_Caso     VARCHAR(20) NOT NULL UNIQUE,
    Relato       VARCHAR(MAX),
    Fecha_Caso   DATE,
    Hora_D       TIME,
    Lugar_D      VARCHAR(120),
    ID_Estado    INT,
    Departamento VARCHAR(50) NOT NULL DEFAULT 'LA PAZ',
    FOREIGN KEY (ID_Estado) REFERENCES ESTADO_CASO(ID_Estado)
)
GO

-- Menores desaparecidos (FrmMenorDesaparecido); ID_Caso se llena cuando se crea el caso
CREATE TABLE M_DESAPARECIDO (
    ID_Menor           INT IDENTITY(1,1) PRIMARY KEY,
    Nombres            VARCHAR(60) NOT NULL,
    Apellido_P         VARCHAR(40) NOT NULL,
    Apellido_M         VARCHAR(40),
    CI                 INT NOT NULL,
    Fecha_Nacimiento   DATE,
    Genero             VARCHAR(20),
    Nacionalidad       VARCHAR(40),
    Estatura           DECIMAL(4,2),
    Senas_Particulares VARCHAR(200),
    Fotografia         VARCHAR(250),
    Fecha_Desaparicion DATE,
    ID_Caso            INT,
    FOREIGN KEY (ID_Caso) REFERENCES CASO(ID_Caso)
)
GO

-- Personas que hacen la denuncia (FrmDenunciante); Vinculo = parentesco con el menor
CREATE TABLE DENUNCIANTE (
    ID_Denunciante   INT IDENTITY(1,1) PRIMARY KEY,
    Nombre           VARCHAR(60) NOT NULL,
    Apellido_P       VARCHAR(40) NOT NULL,
    Apellido_M       VARCHAR(40),
    CI               INT NOT NULL,
    Telefono         INT,
    Telefono_Alterno INT,
    Vinculo          VARCHAR(30)
)
GO

-- Une el denunciante con el caso que reporta (FrmCaso)
CREATE TABLE REPORTA (
    ID_Denunciante   INT NOT NULL,
    ID_Caso          INT NOT NULL,
    Hora             TIME,
    Lugar            VARCHAR(120),
    Fecha_de_Reporte DATE,
    PRIMARY KEY (ID_Denunciante, ID_Caso),
    FOREIGN KEY (ID_Denunciante) REFERENCES DENUNCIANTE(ID_Denunciante),
    FOREIGN KEY (ID_Caso) REFERENCES CASO(ID_Caso)
)
GO

-- Une al personal encargado con el caso (FrmCaso)
CREATE TABLE ENCARGADO (
    ID_Personal INT NOT NULL,
    ID_Caso     INT NOT NULL,
    PRIMARY KEY (ID_Personal, ID_Caso),
    FOREIGN KEY (ID_Personal) REFERENCES PERSONAL(ID_Personal),
    FOREIGN KEY (ID_Caso) REFERENCES CASO(ID_Caso)
)
GO

-- Discapacidades que se registran con el menor (FrmMenorDesaparecido y FrmConsulta)
CREATE TABLE DISCAPACIDAD (
    ID_Discapacidad     INT IDENTITY(1,1) PRIMARY KEY,
    Nombre_Discapacidad VARCHAR(60) NOT NULL,
    Tipo                VARCHAR(40),
    Descripcion         VARCHAR(200)
)
GO

-- Une cada menor con sus discapacidades
CREATE TABLE DETALLE_DISCAPACIDAD (
    ID_Detalle      INT IDENTITY(1,1) PRIMARY KEY,
    ID_Menor        INT NOT NULL,
    ID_Discapacidad INT NOT NULL,
    FOREIGN KEY (ID_Menor) REFERENCES M_DESAPARECIDO(ID_Menor),
    FOREIGN KEY (ID_Discapacidad) REFERENCES DISCAPACIDAD(ID_Discapacidad)
)
GO

-- ---------- 3. DATOS PARA EMPEZAR ----------

-- Los 4 estados del caso (el programa los busca por nombre, no los cambies)
INSERT INTO ESTADO_CASO (Nombre_Estado) VALUES ('En_investigacion')
INSERT INTO ESTADO_CASO (Nombre_Estado) VALUES ('Resuelto')
INSERT INTO ESTADO_CASO (Nombre_Estado) VALUES ('Cerrado')
INSERT INTO ESTADO_CASO (Nombre_Estado) VALUES ('Archivado')
GO

-- Personal del administrador (el usuario necesita una persona)
INSERT INTO PERSONAL (Nombres, ApellidoP, ApellidoM, CI, Cargo, Telefono, Correo, Estado)
VALUES ('Administrador', 'SIRAT', 'Sistema', 1000001, 'Administrativo/a', '70000000', 'admin@sirat.bo', 'Activo')
GO

-- Usuario para probar:  usuario = admin   contrasena = 1234   (rol Administrador)
INSERT INTO USUARIO (ID_Personal, Usuario, Contrasena, Rol, Estado)
VALUES (1, 'admin', '1234', 'Administrador', 'Activo')
GO

-- ---------- 4. REVISION (debe mostrar los 4 estados y el usuario admin) ----------
SELECT * FROM ESTADO_CASO
SELECT Usuario, Contrasena, Rol, Estado FROM USUARIO
GO
