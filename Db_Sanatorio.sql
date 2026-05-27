    --CREACIÓN DE BD
            CREATE DATABASE db_Sanatorio;
            GO

            USE db_Sanatorio;
            GO

    --CREACION DE LAS TABLAS

        --TABLA 1 PACIENTES
            CREATE TABLE Tbl_Pacientes 
            (
                CodigoPaciente INT IDENTITY(1,1) PRIMARY KEY,
                Nombre VARCHAR(100) NOT NULL,
                Apellido VARCHAR(100) NOT NULL,
                DPI BIGINT NOT NULL,
                FechaNacimiento DATE NOT NULL,
                Genero VARCHAR(20) NOT NULL,
                Telefono VARCHAR(20) NOT NULL,
                Direccion VARCHAR(200) NOT NULL,
                Edad INT NOT NULL,
                Estado BIT NOT NULL,
                UsuarioSistema VARCHAR (50) NOT NULL,
                FechaRegistro DATETIME NOT NULL,
                HoraSistema TIME NOT NULL
            );
            GO
        --TABLA 2 MEDICOS
            CREATE TABLE Tbl_Medicos 
            (
                CodigoMedico INT IDENTITY(1,1) PRIMARY KEY,
                Nombre VARCHAR(100) NOT NULL,
                Apellido VARCHAR(100) NOT NULL,
                Especialidad VARCHAR(100) NOT NULL,
                Telefono VARCHAR(20) NOT NULL,
                Correo VARCHAR(100) NOT NULL,
                HonorarioBase DECIMAL (10,2),
                AñosExperiencia INT NOT NULL,
                BonoExperiencia DECIMAL (10,2) NOT NULL,
                Estado BIT NOT NULL,
                UsuarioSistema VARCHAR (50) NOT NULL,
                FechaRegistro DATETIME NOT NULL,
                HoraSistema TIME NOT NULL

            );
            GO
        --TABLA 3 TIPO SERVICIOS
            CREATE TABLE Tbl_TipoServicios 
            (
                CodigoTipoServicio INT IDENTITY(1,1) PRIMARY KEY,
                NombreServicio VARCHAR(100) NOT NULL,
                TarifaBase DECIMAL(10,2) NOT NULL,
                AplicaEmergencia BIT NOT NULL,
                AplicaHospitalizacion BIT NOT NULL,
                AplicaLaboratorio BIT NOT NULL,
                NivelComplejidad VARCHAR(50) NOT NULL,
                RecargoBase DECIMAL(10,2) NOT NULL,
                Estado BIT NOT NULL,
                UsuarioSistema VARCHAR(50) NOT NULL,
                FechaSistema DATE NOT NULL,
                HoraSistema TIME NOT NULL
            );
            GO
        --TABLA 5 ATENCIÓN PACIENTES 
                CREATE TABLE Tbl_Sanatorio(
                CodigoSanatorio INT IDENTITY (1,1) PRIMARY KEY,
                Nombre VARCHAR(150) NOT NULL ,
                Ubicacion VARCHAR(150) NOT NULL,
                CapacidadHabitaciones INT NOT NULL,
                Telefono VARCHAR(20) NOT NULL,
                Director VARCHAR(150) NOT NULL,
                TipoSanatorio VARCHAR(150),
                CostoOperacionDiario DECIMAL(10,2) NOT NULL,
                NivelServicio VARCHAR(50) NOT NULL,
                Estado BIT NOT NULL,
                UsuarioSistema VARCHAR(50) NOT NULL,
                FechaSistema DATE NOT NULL,
                HorarioSistema TIME NOT NULL
                );
                GO
        --TABLA 4 ATENCIÓN PACIENTES 
                CREATE TABLE Tbl_AtencionesPacientes 
                (
                CodigoAtencion INT IDENTITY(1,1) PRIMARY KEY,
                CodigoPaciente INT NOT NULL,
                CodigoMedico INT NOT NULL,
                CodigoTipoServicio INT NOT NULL,
                CodigoSanatorio INT NOT NULL,
                FechaAtencion DATE NOT NULL,
                CostoBase DECIMAL(10,2) NOT NULL,
                RecargoEmergencia DECIMAL(10,2) NOT NULL,
                TotalAtencion DECIMAL(10,2) NOT NULL,
                Estado BIT NOT NULL,
                UsuarioSistema VARCHAR(50) NOT NULL,
                FechaSistema DATE NOT NULL,
                HoraSistema TIME NOT NULL,

                FOREIGN KEY (CodigoPaciente) REFERENCES Tbl_Pacientes(CodigoPaciente),
                FOREIGN KEY (CodigoMedico) REFERENCES Tbl_Medicos(CodigoMedico),
                FOREIGN KEY (CodigoTipoServicio) REFERENCES Tbl_TipoServicios(CodigoTipoServicio),
                FOREIGN KEY (CodigoSanatorio) REFERENCES Tbl_Sanatorio(CodigoSanatorio)

            );
            GO

            --TABLA HOSPITALIZACIONES

                CREATE TABLE Tbl_Hospitalizaciones
                (
                CodigoHospitalizacion INT IDENTITY (1,1) PRIMARY KEY,
                CodigoAtencion INT NOT NULL,
                NumeroHabitacion VARCHAR(20) NOT NULL,
                Dias INT NOT NULL,
                CostoDia DECIMAL(10,2) NOT NULL,
                CostoMedico DECIMAL(10,2) NOT NULL,
                SubTotal DECIMAL(10,2) NOT NULL,
                Descuento DECIMAL(10,2) NOT NULL,
                TotalHospitalizaciones DECIMAL (10,2) NOT NULL,
                Estado BIT NOT NULL,
                UsuarioSistema VARCHAR(50) NOT NULL,
                FechaSistema DATE NOT NULL,
                HoraSistema TIME NOT NULL,
                FOREIGN KEY (CodigoAtencion) REFERENCES Tbl_AtencionesPacientes (CodigoAtencion)
                

                );
               GO
        --TABLA LABORATORIO
                CREATE TABLE Tbl_Laboratorio (
                CodigoLaboratorio INT IDENTITY (1,1) PRIMARY KEY,
                CodigoAtencion INT NOT NULL,
                TipoExamen VARCHAR(100) NOT NULL,
                CostoExamen DECIMAL(10,2) NOT NULL,
                Cantidad INT NOT NULL,
                Urgente BIT NOT NULL,
                RecargoUrgente DECIMAL(10,2) NOT NULL,
                SubTotal DECIMAL(10,2) NOT NULL,
                Estado BIT NOT NULL,
                UsuarioSistema VARCHAR(50) NOT NULL,
                FechaSistema DATE NOT NULL,
                HoraSistema TIME NOT NULL,


                 FOREIGN KEY (CodigoAtencion) REFERENCES Tbl_AtencionesPacientes(CodigoAtencion)
                );
                GO
        --TABLA DIETA
                CREATE TABLE Tbl_Dietas
                (
                CodigoDieta INT IDENTITY (1,1) PRIMARY KEY,
                CodigoHospitalizacion INT NOT NULL,
                TipoDieta VARCHAR(100) NOT NULL,
                CostoDiario DECIMAL(10,2) NOT NULL,
                Dias INT NOT NULL,
                Nutricionista VARCHAR(150) NOT NULL,
                SubTotal DECIMAL(10,2) NOT NULL,
                Impuesto DECIMAL(10,2) NOT NULL,
                TotalDieta DECIMAL(10,2) NOT NULL,
                Estado BIT NOT NULL,
                UsuarioSistema VARCHAR(50) NOT NULL,
                FechaSistema DATE NOT NULL,
                HoraSistema TIME NOT NULL,

                FOREIGN KEY (CodigoHospitalizacion)  REFERENCES Tbl_Hospitalizaciones(CodigoHospitalizacion)
                );
                GO
        --TABLA SEGUROS MEDICOS
                CREATE TABLE Tbl_SegurosMedicos
                (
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
        --TABLA FACTURA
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

        --TABLA DETALLE FACTURA
                CREATE TABLE Tbl_DetalleFacturas 
                (
                    CodigoDetalle       INT IDENTITY(1,1) PRIMARY KEY,
                    CodigoFactura       INT NOT NULL,
                    TipoConcepto        VARCHAR(50),
                    CodigoReferencia    INT NOT NULL,
                    Cantidad            INT NOT NULL,
                    PrecioUnitario      DECIMAL(10,2) NOT NULL,
                    SubTotal            DECIMAL(10,2) NOT NULL,
                    Impuesto            DECIMAL(10,2) NOT NULL,
                    TotalDetalle        DECIMAL(10,2) NOT NULL,
                    Estado              BIT,
                    UsuarioSistema      VARCHAR(50),
                    FechaSistema        DATE,
                    HoraSistema         TIME,

                    FOREIGN KEY (CodigoFactura) REFERENCES Tbl_Facturas(CodigoFactura)
                );
                GO

        --TABLA PAGO
            CREATE TABLE Tbl_Pago 
            (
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

        --CARGAR DATOS A LAS TABLAS

        		-- TABLA 1: PACIENTES
		INSERT INTO Tbl_Pacientes VALUES
		('Juan','Perez',1234567890101,'1993-03-10','Masculino','55511111','Cuilapa, Santa Rosa',34,1,'Litzi Revolorio','2025-02-04','10:35:00'),
		('Valentina','Linares',1234567890102,'1989-08-20','Femenino','55522222','Guazacapán, Santa Rosa',39,1,'Litzi Revolorio','2025-02-04','10:35:00'),
		('Mario','Ramirez',1234567890103,'2006-01-15','Masculino','55533333','Santa Cruz Naranjo, Santa Rosa',24,1,'Litzi Revolorio','2025-02-04','10:35:00'),
		('Nancy','Gomez',1234567890104,'1999-11-05','Femenino','55544444','Taxisco, Santa Rosa',29,1,'Litzi Revolorio','2025-02-04','10:35:00'),
		('Luis','Martinez',1234567890105,'2004-03-25','Masculino','55555555','Barberena, Santa Rosa',36,1,'Litzi Revolorio','2025-02-04','10:35:00');

		-- TABLA 2: MEDICOS
		INSERT INTO Tbl_Medicos VALUES
		('Kevin','Estrada','Cardiologia','55566666','docKE@gmail.com',500,10,200,1,'Litzi Revolorio','2025-02-04','10:35:00'),
		('Belinda','López','Pediatria','55577777','docBL@gmail.com',400,8,150,1,'Litzi Revolorio','2025-02-04','10:35:00'),
		('José','Ramírez','Dermatologia','55588888','docJR@gmail.com',450,7,180,1,'Litzi Revolorio','2025-02-04','10:35:00'),
		('Lucia','Gómez','Neurologia','55599999','docLG@gmail.com',600,12,250,1,'Litzi Revolorio','2025-02-04','10:35:00'),
		('Luis','Martínez','General','55500000','docLM1@gmail.com',300,5,100,1,'Litzi Revolorio','2025-02-04','10:35:00');

		-- TABLA 3: TIPO SERVICIOS
		INSERT INTO Tbl_TipoServicios VALUES
		('Consulta General',100,0,0,0,'Baja',10,1,'Litzi Revolorio','2025-02-04','10:35:00'),
		('Emergencia',200,1,0,0,'Alta',50,1,'Litzi Revolorio','2025-02-04','10:35:20'),
		('Hospitalizacion',500,0,1,0,'Alta',100,1,'Litzi Revolorio','2025-02-04','10:35:00'),
		('Laboratorio',150,0,0,1,'Media',20,1,'Litzi Revolorio','2025-02-04','10:35:00'),
		('Cirugia',1000,1,1,0,'Alta',200,1,'Litzi Revolorio','2025-02-04','10:35:00');

        -- TABLA 4: SANATORIO
        INSERT INTO Tbl_Sanatorio VALUES
        ('Sanatorio Central','Ciudad de Guatemala',150,'2234-5678','Dr. Roberto Méndez','General',850.00,'Nivel A',1,'admin','2025-01-01','08:00:00'),
        ('Clínica Santa Rosa','Quetzaltenango',80,'7765-4321','Dra. María López','Pediátrico',650.00,'Nivel B',1,'admin','2025-01-01','08:00:00'),
        ('Sanatorio Los Pinos','Antigua Guatemala',120,'7832-1234','Dr. Carlos Ruiz','Geriátrico',750.00,'Nivel A',1,'admin','2025-01-01','08:00:00'),
        ('Centro Médico del Sur','Escuintla',60,'7884-5678','Dra. Ana Pérez','General',500.00,'Nivel C',1,'admin','2025-01-01','08:00:00'),
        ('Sanatorio San José','Cobán',90,'7952-3456','Dr. Luis García','Psiquiátrico',700.00,'Nivel B',1,'admin','2025-01-01','08:00:00'),
        ('Clínica del Norte','Huehuetenango',45,'7764-8901','Dra. Sofía Torres','General',420.00,'Nivel C',1,'admin','2025-01-01','08:00:00'),
        ('Sanatorio El Rosario','Petén',70,'7926-3412','Dr. Miguel Ramos','Oncológico',900.00,'Nivel A',1,'admin','2025-01-01','08:00:00'),
        ('Centro Médico Oriental','Zacapa',55,'7941-2345','Dra. Patricia Díaz','General',480.00,'Nivel C',1,'admin','2025-01-01','08:00:00'),
        ('Sanatorio Las Flores','Jalapa',65,'7922-6789','Dr. Fernando Vásquez','Materno',580.00,'Nivel B',1,'admin','2025-01-01','08:00:00'),
        ('Clínica Santa Elena','Retalhuleu',50,'7771-4567','Dra. Carmen Morales','General',390.00,'Nivel C',1,'admin','2025-01-01','08:00:00');

		-- TABLA 5: ATENCIONES PACIENTES
		INSERT INTO Tbl_AtencionesPacientes VALUES
		(1,1,1,1,'2025-01-01',500,0,600,1,'Litzi Revolorio','2025-02-04','10:35:00'),
		(2,2,2,2,'2025-01-02',300,50,400,1,'Litzi Revolorio','2025-02-04','10:35:00'),
		(3,3,3,3,'2025-01-03',500,0,600,1,'Litzi Revolorio','2025-02-04','10:35:00'),
		(4,4,4,4,'2025-01-04',600,0,650,1,'Litzi Revolorio','2025-02-04','10:35:00'),
		(5,5,5,5,'2025-01-05',1000,200,1200,1,'Litzi Revolorio','2025-02-04','10:35:00');

		-- TABLA 6: HOSPITALIZACIONES
        INSERT INTO Tbl_Hospitalizaciones VALUES
        (1,'101',5,850.00,1200.00,5450.00,272.50,5177.50,1,'admin','2025-01-01','08:00:00'),
        (2,'102',3,650.00,900.00,2850.00,142.50,2707.50,1,'admin','2025-01-03','08:00:00'),
        (3,'203',7,750.00,1500.00,6750.00,337.50,6412.50,1,'admin','2025-01-05','09:00:00'),
        (4,'104',2,500.00,800.00,1800.00,90.00,1710.00,1,'admin','2025-01-07','07:30:00'),
        (5,'305',10,900.00,2000.00,11000.00,550.00,10450.00,1,'admin','2025-01-08','10:00:00');
       

        -- TABLA 7: LABORATORIO
        INSERT INTO Tbl_Laboratorio VALUES
        (1, 'Hemograma Completo',    150.00, 1, 0,   0.00, 150.00, 1, 'admin', '2025-01-01', '08:00:00'),
        (2, 'Glucosa en Sangre',     100.00, 1, 1,  40.00, 140.00, 1, 'admin', '2025-01-03', '09:00:00'),
        (3, 'Perfil Lipidico',       200.00, 1, 0,   0.00, 200.00, 1, 'admin', '2025-01-05', '07:30:00'),
        (4, 'Examen General Orina',   60.00, 3, 0,   0.00, 180.00, 1, 'admin', '2025-01-07', '08:30:00'),
        (5, 'Cultivo Bacteriano',    350.00, 1, 1, 175.00, 525.00, 1, 'admin', '2025-01-08', '10:00:00');
        

		-- TABLA 8: DIETAS
        INSERT INTO Tbl_Dietas VALUES
        (1,  'Dieta Blanda',           120.00,  5, 'Lic. Maria Recinos',   600.00,  72.00,  672.00, 1, 'admin', '2025-01-01', '08:00:00'),
        (2,  'Dieta Liquida',           90.00,  3, 'Lic. Carlos Fuentes',  270.00,  32.40,  302.40, 1, 'admin', '2025-01-03', '09:00:00'),
        (3,  'Dieta Hipocalorica',     150.00,  7, 'Lic. Ana Morales',    1050.00, 126.00, 1176.00, 1, 'admin', '2025-01-05', '07:30:00'),
        (4,  'Dieta Diabetica',        130.00,  2, 'Lic. Jose Perez',      260.00,  31.20,  291.20, 1, 'admin', '2025-01-07', '08:30:00'),
        (5,  'Dieta Hiposodica',       140.00, 10, 'Lic. Laura Mendez',   1400.00, 168.00, 1568.00, 1, 'admin', '2025-01-08', '10:00:00');



       -- TABLA 9: SEGUROS MEDICOS 
        INSERT INTO Tbl_SegurosMedicos VALUES
        ('Seguros Universales',  'Básico',      0.50, '24561111', 'Zona 1, Guatemala',   5000.00,  1, 'admin', GETDATE(), GETDATE()),
        ('Seguro Familiar Plus', 'Intermedio',  0.70, '24562222', 'Zona 10, Guatemala',  10000.00, 1, 'admin', GETDATE(), GETDATE()),
        ('Elite Medical',        'Premium',     0.90, '24563333', 'Zona 14, Guatemala',  25000.00, 1, 'admin', GETDATE(), GETDATE()),
        ('Cobertura Total',      'Intermedio',  0.70, '24564444', 'Zona 4, Guatemala',   12000.00, 1, 'admin', GETDATE(), GETDATE()),
        ('Basic Health',         'Básico',      0.50, '24565555', 'Antigua Guatemala',   4500.00,  1, 'admin', GETDATE(), GETDATE());

        -- TABLA 10:  FACTURAS
        INSERT INTO Tbl_Facturas VALUES
        (1, 1, '2025-04-01', 1000.00, 500.00,  60.00,  560.00,  1, 'admin', GETDATE(), GETDATE()),
        (2, 2, '2025-04-02', 2000.00, 1400.00, 72.00,  672.00,  1, 'admin', GETDATE(), GETDATE()),
        (3, 3, '2025-04-03', 1500.00, 1350.00, 18.00,  168.00,  1, 'admin', GETDATE(), GETDATE()),
        (4, 4, '2025-04-04', 800.00,  560.00,  28.80,  268.80,  1, 'admin', GETDATE(), GETDATE()),
        (5, 5, '2025-04-05', 3000.00, 1500.00, 180.00, 1680.00, 1, 'admin', GETDATE(), GETDATE());

        -- TABLA 11: DETALLE FACTURAS
        INSERT INTO Tbl_DetalleFacturas VALUES
        (1, 'Atención',        1, 2, 300.00, 600.00, 72.00, 672.00, 1, 'admin', GETDATE(), GETDATE()),
        (1, 'Hospitalización', 2, 1, 400.00, 400.00, 48.00, 448.00, 1, 'admin', GETDATE(), GETDATE()),
        (2, 'Laboratorio',     3, 3, 150.00, 450.00, 54.00, 504.00, 1, 'admin', GETDATE(), GETDATE()),
        (3, 'Dieta',           4, 5, 80.00,  400.00, 48.00, 448.00, 1, 'admin', GETDATE(), GETDATE()),
        (4, 'Atención',        5, 1, 800.00, 800.00, 96.00, 896.00, 1, 'admin', GETDATE(), GETDATE());

        -- TABLA 12: PAGO
        INSERT INTO Tbl_Pago VALUES
        (1, '2025-04-01', 560.00,  600.00,  'Efectivo',     0.00,   40.00,  560.00,  1, 'admin', GETDATE(), GETDATE()),
        (2, '2025-04-05', 672.00,  700.00,  'Tarjeta',      201.60, 0.00,   873.60,  1, 'admin', GETDATE(), GETDATE()),
        (3, '2025-04-06', 168.00,  200.00,  'Transferencia',0.00,   32.00,  168.00,  1, 'admin', GETDATE(), GETDATE()),
        (4, '2025-04-09', 268.80,  300.00,  'Depósito',     134.40, 0.00,   403.20,  1, 'admin', GETDATE(), GETDATE()),
        (5, '2025-04-05', 1680.00, 2000.00, 'Efectivo',     0.00,   320.00, 1680.00, 1, 'admin', GETDATE(), GETDATE());


 
        --CREACION DE LAS TABLAS
            --TABLA 1 PACIENTES
            SELECT * FROM Tbl_Pacientes ORDER BY CodigoPaciente ASC;

            --TABLA 2 MEDICOS
            SELECT * FROM Tbl_Medicos ORDER BY CodigoMedico ASC;

            --TABLA 3 TIPO SERVICIOS
            SELECT * FROM Tbl_TipoServicios ORDER BY CodigoTipoServicio ASC;

            --TABLA 4 SANATORIO
            SELECT * FROM Tbl_Sanatorio ORDER BY CodigoSanatorio ASC;

            --TABLA 5 ATENCION PACIENTES
            SELECT * FROM Tbl_AtencionesPacientes ORDER BY CodigoAtencion ASC;

            --TABLA 6 HOSPITALIZACIONES
            SELECT * FROM Tbl_Hospitalizaciones ORDER BY CodigoHospitalizacion ASC;

            --TABLA 7 LABORATORIO
            SELECT * FROM Tbl_Laboratorio ORDER BY CodigoLaboratorio ASC;

            --TABLA 8 DIAETA
            SELECT * FROM Tbl_Dietas ORDER BY CodigoDieta ASC;

            --TABLA 9 SEGUROS MEDICOS
            SELECT * FROM Tbl_SegurosMedicos ORDER BY CodigoSeguro ASC;

            --TABLA 10 FACTURAS
            SELECT * FROM Tbl_Facturas ORDER BY CodigoFactura ASC;

            --TABLA 11 DATALLE FACTURA
            SELECT * FROM Tbl_DetalleFacturas ORDER BY CodigoDetalle ASC;

            --TABLA 12 PAGO
            SELECT * FROM Tbl_Pago ORDER BY CodigoPago ASC;

            --AGREGAR REGISTROS

            --AGREGAR DE SEGUROS MEDICOS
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

            --AGREGAR Facturas
           Insert INTO Tbl_Facturas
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
            Values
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

            --Agregar detalle factura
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
          


            --ACTUALIZAR LA TABLA

            --ACTUALIZA REGISTRO DE LA TABLA TBL_SEGUROS MEDICOS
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

            --ACTUALIZA REGISTRO DE LA TABLA TBL_FACTURAS
            UPDATE Tbl_Facturas
            SET
                CodigoAtencion      = @CodigoAtencion,
                CodigoSeguro        = @CodigoSeguro,
                FechaFactura        = @FechaFactura,
                SubTotal            = @SubTotal,
                DescuentoSeguro     = @DescuentoSeguro,
                Impuesto            = @Impuesto,
                TotalPagar          = @TotalPagar,
                Estado              = @Estado,
                UsuarioSistema      = @UsuarioSistema,
                FechaSistema        = @FechaSistema,
                HoraSistema         = @HoraSistema
            WHERE CodigoFactura = @CodigoFactura;

            --ACTUALIZA REGISTRO DE LA TABLA TBL_DETALLE FACTURAS
            UPDATE Tbl_DetalleFacturas
            SET
                CodigoFactura       = @CodigoFactura,
                TipoConcepto        = @TipoConcepto,
                CodigoReferencia    = @CodigoReferencia,
                Cantidad            = @Cantidad,
                PrecioUnitario      = @PrecioUnitario,
                SubTotal            = @SubTotal,
                Impuesto            = @Impuesto,
                TotalDetalle        = @TotalDetalle,
                Estado              = @Estado,
                UsuarioSistema      = @UsuarioSistema,
                FechaSistema        = @FechaSistema,
                HoraSistema         = @HoraSistema
            WHERE CodigoDetalle = @CodigoDetalle;

            --ELIMINAR REGISTRO

            --ELIMINA REGISTRO DE LA TABLA TBL_SEGUROS MEDICOS
            DELETE FROM Tbl_SegurosMedicos
            WHERE CodigoSeguro = @CodigoSeguro;

            --ELIMINA REGISTRO DE LA TABLA TBL_FACTURAS
            DELETE FROM Tbl_Facturas
            WHERE CodigoFactura = @CodigoFactura;

            --ELIMINA REGISTRO DE LA TABLA TBL_DETALLE FACTURAS
            DELETE FROM Tbl_DetalleFacturas
            WHERE CodigoDetalle = @CodigoDetalle;



            --BUSCAR

            --BUSCAR REGISTRO EN LA TABLA TBL_SEGUROS
            SELECT *
            FROM Tbl_SegurosMedicos
            WHERE CodigoSeguro LIKE '%' + @CodigoSeguro + '%';

            --BUSCAR REGISTRO EN LA TABLA TBL_FACTURAS
            SELECT *
            FROM Tbl_Facturas
            WHERE CodigoFactura LIKE '%' + @CodigoFactura + '%';

             --BUSCAR REGISTRO EN LA TABLA TBL_DETALLE FACTURAS
             SELECT *
             FROM Tbl_DetalleFacturas
             WHERE CodigoDetalle LIKE '%' + @CodigoDetalle + '%';



            --AGREGAR COMBOBOX

            --CODIGO SEGURO TBL_SEGUROS MEDICOS
            --Principal cbox
            SELECT CodigoSeguro, NombreSeguro
            FROM Tbl_SegurosMedicos;

            --TIPO DE SEGURO TBL_SEGUROS MEDICOS
            --Tipo de seguro cbox
            SELECT TipoSeguro, NombreSeguro
            FROM Tbl_SegurosMedicos;

            --PORCENTAJE DE COBERTURA TBL_SEGUROS MEDICOS
            --Porcentaje de cobertura txt
            SELECT PorcentajeCobertura, NombreSeguro
            FROM Tbl_SegurosMedicos;

            --MONTO MAXIMO TBL_SEGUROS MEDICOS
            --Monto maximo nud
            SELECT MontoMaximo
            FROM Tbl_SegurosMedicos
            WHERE CodigoSeguro = @CodigoSeguro;

            --DATOS DE FACTURAS
            --CODIGO ATENCION TBL_FACTURAS
           SELECT CodigoAtencion 
           FROM Tbl_AtencionesPacientes;

            --CODIGO SEGURO TBL_FACTURAS
            SELECT CodigoSeguro, NombreSeguro
            FROM Tbl_SegurosMedicos
            WHERE CodigoSeguro = @CodigoSeguro;

            --LISTAR FACTURAS
            SELECT CodigoFactura, FechaFactura
            FROM Tbl_Facturas
            WHERE Estado = @Estado;

            --TOTAL A PAGAR TBL_FACTURAS
            SELECT TotalPagar
            FROM Tbl_Facturas
            WHERE CodigoFactura = @CodigoFactura;

            --FECHA FACTURA TBL_FACTURAS
            SELECT FechaFactura
            FROM Tbl_Facturas
            WHERE CodigoFactura = @CodigoFactura;

            --DATOS DE DETALLE FACTURA 


