--Tabla 9 
--Tbl-SefurosMedicos

--Crear la base de datos
 CREATE DATABASE db_SegurosMedicos;
 GO

 --seleccionar la base de datos con la que se trabajara
  USE db_SegurosMedicos;
  GO

--Tabla 9 Tbl_SegurosMedicos
CREATE TABLE Tbl_SegurosMedicos(
CodigoSeguro int IDENTITY(1,1) PRIMARY KEY,
NombreSeguro VARCHAR(150) NOT NULL,
TipoSeguro VARCHAR(50) NOT NULL,
PorcentajeCobertura DECIMAL(10,2) NOT NULL,
Telefono VARCHAR(20) NOT NULL,
Direccion VARCHAR(200) NOT NULL,
MontoMaximo DECIMAL(10,2) NOT NULL,
Estado BIT NOT NULL,
UsuarioSistema VARCHAR(50) NOT NULL,
FechaSistema DATE,
HoraSistema TIME
);
GO

--DATOS DE LA TABLA 9 Tbl_SegurosMedicos
INSERT INTO Tbl_SegurosMedicos VALUES
('Seguros Universales',  'Básico',      0.50, '24561111', 'Zona 1, Guatemala',   5000.00,  1, 'admin', GETDATE(), GETDATE()),
('Seguro Familiar Plus', 'Intermedio',  0.70, '24562222', 'Zona 10, Guatemala',  10000.00, 1, 'admin', GETDATE(), GETDATE()),
('Elite Medical',        'Premium',     0.90, '24563333', 'Zona 14, Guatemala',  25000.00, 1, 'admin', GETDATE(), GETDATE()),
('Cobertura Total',      'Intermedio',  0.70, '24564444', 'Zona 4, Guatemala',   12000.00, 1, 'admin', GETDATE(), GETDATE()),
('Basic Health',         'Básico',      0.50, '24565555', 'Antigua Guatemala',   4500.00,  1, 'admin', GETDATE(), GETDATE());


--CONSULTAR TABLA
SELECT * FROM Tbl_SegurosMedicos ORDER BY CodigoSeguro;

--QUERYS
--Agragar
INSERT INTO Tbl_SegurosMedicos
(
    NombreSeguro,
    TipoSeguro,
    PorcentajeCobertura,
    Telefono,
    Direccion,
    MontoMaximo,
    Estado,
    UsuarioSistema,
    FechaSistema,
    HoraSistema
)
VALUES
(
    @NombreSeguro,
    @TipoSeguro,
    @PorcentajeCobertura,
    @Telefono,
    @Direccion,
    @MontoMaximo,
    @Estado,
    @UsuarioSistema,
    @FechaSistema,
    @HoraSistema
);

--ACTUALIZAR LA TABLA
UPDATE Tbl_SegurosMedicos
SET
    NombreSeguro        = @NombreSeguro,
    TipoSeguro          = @TipoSeguro,
    PorcentajeCobertura = @PorcentajeCobertura,
    Telefono            = @Telefono,
    Direccion           = @Direccion,
    MontoMaximo         = @MontoMaximo,
    Estado              = @Estado,
    UsuarioSistema      = @UsuarioSistema,
    FechaSistema        = @FechaSistema,
    HoraSistema         = @HoraSistema
WHERE CodigoSeguro = @CodigoSeguro;

--ELIMINAR REGISTRO
DELETE FROM Tbl_SegurosMedicos
WHERE CodigoSeguro = @CodigoSeguro;

--BUSCAR
SELECT
    CodigoSeguro,
    NombreSeguro,
    TipoSeguro,
    PorcentajeCobertura,
    Telefono,
    Direccion,
    MontoMaximo,
    Estado,
    UsuarioSistema,
    FechaSistema,
    HoraSistema
FROM Tbl_SegurosMedicos
WHERE CodigoSeguro = @CodigoSeguro;

--AGREGAR COMBOBOX
SELECT CodigoSeguro, NombreSeguro
FROM Tbl_SegurosMedicos;




--Tabala 10 Facturas
--Tabla 10 Tbl_Facturas
CREATE TABLE Tbl_Facturas(
   CodigoFactura       INT IDENTITY(1,1) PRIMARY KEY,
    CodigoAtencion      INT NOT NULL,
    CodigoSeguro        INT NOT NULL,
    FechaFactura        DATE NOT NULL,
    SubTotal            DECIMAL(10,2) NOT NULL,
    DescuentoSeguro     DECIMAL(10,2) NOT NULL,
    Impuesto            DECIMAL(10,2) NOT NULL,
    TotalPagar          DECIMAL(10,2) NOT NULL,
    Estado              BIT NOT NULL,
    UsuarioSistema      VARCHAR(50) NOT NULL,
    FechaSistema        DATE NOT NULL,
    HoraSistema         TIME NOT NULL,

    FOREIGN KEY (CodigoAtencion) REFERENCES Tbl_AtencionesPacientes(CodigoAtencion),
    FOREIGN KEY (CodigoSeguro)   REFERENCES Tbl_SegurosMedicos(CodigoSeguro)
);
GO


--Tabla temporal para AtencionesPacientes
CREATE TABLE Tbl_AtencionesPacientes (
    CodigoAtencion  INT IDENTITY(1,1) PRIMARY KEY,
    CodigoPaciente  INT,
    CodigoMedico    INT,
    Estado          BIT,
    UsuarioSistema  VARCHAR(50),
    FechaSistema    DATE,
    HoraSistema     TIME
);
GO

-- Datos de prueba
INSERT INTO Tbl_AtencionesPacientes VALUES
(1, 1, 1, 'admin', GETDATE(), GETDATE()),
(2, 2, 2, 1, 'admin', GETDATE(), GETDATE()),
(3, 3, 3, 1, 'admin', GETDATE(), GETDATE()),
(4, 4, 4, 1, 'admin', GETDATE(), GETDATE()),
(5, 5, 5, 1, 'admin', GETDATE(), GETDATE());
GO



--Datos de la tabla 10 Tbl_Facturas
INSERT INTO Tbl_Facturas VALUES
(1, 1, '2025-04-01', 1000.00, 500.00,  60.00,  560.00,  1, 'admin', GETDATE(), GETDATE()),
(2, 2, '2025-04-02', 2000.00, 1400.00, 72.00,  672.00,  1, 'admin', GETDATE(), GETDATE()),
(3, 3, '2025-04-03', 1500.00, 1350.00, 18.00,  168.00,  1, 'admin', GETDATE(), GETDATE()),
(4, 4, '2025-04-04', 800.00,  560.00,  28.80,  268.80,  1, 'admin', GETDATE(), GETDATE()),
(5, 5, '2025-04-05', 3000.00, 1500.00, 180.00, 1680.00, 1, 'admin', GETDATE(), GETDATE());
GO

--Consultar tabla
SELECT * FROM Tbl_Facturas ORDER BY CodigoFactura;

--QUERYS
INSERT INTO Tbl_Facturas
(
    CodigoAtencion,
    CodigoSeguro,
    FechaFactura,
    SubTotal,
    DescuentoSeguro,
    Impuesto,
    TotalPagar,
    Estado,
    UsuarioSistema,
    FechaSistema,
    HoraSistema
)
VALUES
(
    @CodigoAtencion,
    @CodigoSeguro,
    @FechaFactura,
    @SubTotal,
    @DescuentoSeguro,
    @Impuesto,
    @TotalPagar,
    @Estado,
    @UsuarioSistema,
    @FechaSistema,
    @HoraSistema
);

--Actualizar tabla
UPDATE Tbl_Facturas
SET
    CodigoAtencion  = @CodigoAtencion,
    CodigoSeguro    = @CodigoSeguro,
    FechaFactura    = @FechaFactura,
    SubTotal        = @SubTotal,
    DescuentoSeguro = @DescuentoSeguro,
    Impuesto        = @Impuesto,
    TotalPagar      = @TotalPagar,
    Estado          = @Estado,
    UsuarioSistema  = @UsuarioSistema,
    FechaSistema    = @FechaSistema,
    HoraSistema     = @HoraSistema
WHERE CodigoFactura = @CodigoFactura;

--Eliminar
DELETE FROM Tbl_Facturas
WHERE CodigoFactura = @CodigoFactura;

--Buscar
SELECT
    CodigoFactura,
    CodigoAtencion,
    CodigoSeguro,
    FechaFactura,
    SubTotal,
    DescuentoSeguro,
    Impuesto,
    TotalPagar,
    Estado,
    UsuarioSistema,
    FechaSistema,
    HoraSistema
FROM Tbl_Facturas
WHERE CodigoFactura = @CodigoFactura;

--Agregar ComboBox
SELECT CodigoFactura, FechaFactura
FROM Tbl_Facturas;

--Agregar ComboBox para tbl_facturas temporal
SELECT CodigoAtencion
FROM Tbl_AtencionesPacientes;

--Tabla 11 Tbl_DetalleFacturas
--Tabla 11 Tbl_DetalleFacturas
CREATE TABLE Tbl_DetalleFacturas (
    CodigoDetalle       INT IDENTITY(1,1) PRIMARY KEY,
    CodigoFactura       INT NOT NULL,
    TipoConcepto        VARCHAR(50),
    CodigoReferencia    INT NOT NULL,
    Cantidad            INT NOT NULL,
    PrecioUnitario      DECIMAL(10,2) NOT NULL,
    SubTotal            DECIMAL(10,2) NOT NULL,
    Impuesto            DECIMAL(10,2) NOT NULL,
    TotalDetalle        DECIMAL(10,2) NOT NULL,
    Estado              BIT NOT NULL,
    UsuarioSistema      VARCHAR(50) NOT NULL,
    FechaSistema        DATE NOT NULL,
    HoraSistema         TIME NOT NULL,

    FOREIGN KEY (CodigoFactura) REFERENCES Tbl_Facturas(CodigoFactura)
);
GO

--Datos de la tabla 11 Tbl_DetalleFacturas
INSERT INTO Tbl_DetalleFacturas VALUES
(1, 'Atención',        1, 2, 300.00, 600.00, 72.00, 672.00, 1, 'admin', GETDATE(), GETDATE()),
(1, 'Hospitalización', 2, 1, 400.00, 400.00, 48.00, 448.00, 1, 'admin', GETDATE(), GETDATE()),
(2, 'Laboratorio',     3, 3, 150.00, 450.00, 54.00, 504.00, 1, 'admin', GETDATE(), GETDATE()),
(3, 'Dieta',           4, 5, 80.00,  400.00, 48.00, 448.00, 1, 'admin', GETDATE(), GETDATE()),
(4, 'Atención',        5, 1, 800.00, 800.00, 96.00, 896.00, 1, 'admin', GETDATE(), GETDATE());
GO

--consultar tabla
SELECT * FROM Tbl_DetalleFacturas ORDER BY CodigoDetalle;

--QUERYS
INSERT INTO Tbl_DetalleFacturas
(
    CodigoFactura,
    TipoConcepto,
    CodigoReferencia,
    Cantidad,
    PrecioUnitario,
    SubTotal,
    Impuesto,
    TotalDetalle,
    Estado,
    UsuarioSistema,
    FechaSistema,
    HoraSistema
)
VALUES
(
    @CodigoFactura,
    @TipoConcepto,
    @CodigoReferencia,
    @Cantidad,
    @PrecioUnitario,
    @SubTotal,
    @Impuesto,
    @TotalDetalle,
    @Estado,
    @UsuarioSistema,
    @FechaSistema,
    @HoraSistema
);

--Actualizar
UPDATE Tbl_DetalleFacturas
SET
    CodigoFactura    = @CodigoFactura,
    TipoConcepto     = @TipoConcepto,
    CodigoReferencia = @CodigoReferencia,
    Cantidad         = @Cantidad,
    PrecioUnitario   = @PrecioUnitario,
    SubTotal         = @SubTotal,
    Impuesto         = @Impuesto,
    TotalDetalle     = @TotalDetalle,
    Estado           = @Estado,
    UsuarioSistema   = @UsuarioSistema,
    FechaSistema     = @FechaSistema,
    HoraSistema      = @HoraSistema
WHERE CodigoDetalle = @CodigoDetalle;

--Eliminar
DELETE FROM Tbl_DetalleFacturas
WHERE CodigoDetalle = @CodigoDetalle;

--Buscar
SELECT
    CodigoDetalle,
    CodigoFactura,
    TipoConcepto,
    CodigoReferencia,
    Cantidad,
    PrecioUnitario,
    SubTotal,
    Impuesto,
    TotalDetalle,
    Estado,
    UsuarioSistema,
    FechaSistema,
    HoraSistema
FROM Tbl_DetalleFacturas
WHERE CodigoDetalle = @CodigoDetalle;


--Tabla 12 Tbl_Pagos
--Tabla 12 Tbl_Pagos
CREATE TABLE Tbl_Pago (
    CodigoPago      INT IDENTITY(1,1) PRIMARY KEY,
    CodigoFactura   INT NOT NULL,
    FechaPago       DATE NOT NULL,
    MontoFactura    DECIMAL(10,2) NOT NULL,
    MontoPagado     DECIMAL(10,2) NOT NULL,
    MetodoPago      VARCHAR(50) NOT NULL,
    Mora            DECIMAL(10,2) NOT NULL,
    Cambio          DECIMAL(10,2) NOT NULL,
    TotalCancelado  DECIMAL(10,2) NOT NULL,
    Estado          BIT NOT NULL,
    UsuarioSistema  VARCHAR(50) NOT NULL,
    FechaSistema    DATE NOT NULL,
    HoraSistema     TIME NOT NULL,

    FOREIGN KEY (CodigoFactura) REFERENCES Tbl_Facturas(CodigoFactura)
);
GO

--Datos de la tabla 12 Tbl_Pagos
INSERT INTO Tbl_Pago VALUES
(1, '2025-04-01', 560.00,  600.00,  'Efectivo',     0.00,   40.00,  560.00,  1, 'admin', GETDATE(), GETDATE()),
(2, '2025-04-05', 672.00,  700.00,  'Tarjeta',      201.60, 0.00,   873.60,  1, 'admin', GETDATE(), GETDATE()),
(3, '2025-04-06', 168.00,  200.00,  'Transferencia',0.00,   32.00,  168.00,  1, 'admin', GETDATE(), GETDATE()),
(4, '2025-04-09', 268.80,  300.00,  'Depósito',     134.40, 0.00,   403.20,  1, 'admin', GETDATE(), GETDATE()),
(5, '2025-04-05', 1680.00, 2000.00, 'Efectivo',     0.00,   320.00, 1680.00, 1, 'admin', GETDATE(), GETDATE());
GO

--Consultar tabla
SELECT * FROM Tbl_Pago ORDER BY CodigoPago;

--Queryes
INSERT INTO Tbl_Pago
(
    CodigoFactura,
    FechaPago,
    MontoFactura,
    MontoPagado,
    MetodoPago,
    Mora,
    Cambio,
    TotalCancelado,
    Estado,
    UsuarioSistema,
    FechaSistema,
    HoraSistema
)
VALUES
(
    @CodigoFactura,
    @FechaPago,
    @MontoFactura,
    @MontoPagado,
    @MetodoPago,
    @Mora,
    @Cambio,
    @TotalCancelado,
    @Estado,
    @UsuarioSistema,
    @FechaSistema,
    @HoraSistema
);

--Actualizar
UPDATE Tbl_Pagos
SET
    CodigoFactura  = @CodigoFactura,
    FechaPago      = @FechaPago,
    MontoFactura   = @MontoFactura,
    MontoPagado    = @MontoPagado,
    MetodoPago     = @MetodoPago,
    Mora           = @Mora,
    Cambio         = @Cambio,
    TotalCancelado = @TotalCancelado,
    Estado         = @Estado,
    UsuarioSistema = @UsuarioSistema,
    FechaSistema   = @FechaSistema,
    HoraSistema    = @HoraSistema
WHERE CodigoPago = @CodigoPago;

--Eliminar
DELETE FROM Tbl_Pagos
WHERE CodigoPago = @CodigoPago;

--Buscar
SELECT
    CodigoPago,
    CodigoFactura,
    FechaPago,
    MontoFactura,
    MontoPagado,
    MetodoPago,
    Mora,
    Cambio,
    TotalCancelado,
    Estado,
    UsuarioSistema,
    FechaSistema,
    HoraSistema
FROM Tbl_Pagos
WHERE CodigoPago = @CodigoPago;

--Agregar ComboBox
SELECT CodigoPago, CodigoFactura
FROM Tbl_Pagos;