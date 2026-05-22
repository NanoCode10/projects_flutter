-- =====================================================================
-- Clínica SePrice - TP1 PP2 - Grupo 15
-- Script de creación de base de datos + datos seed
-- Motor: MySQL 8.x
-- =====================================================================

DROP DATABASE IF EXISTS clinica_seprice;
CREATE DATABASE clinica_seprice
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;
USE clinica_seprice;

-- ---------------------------------------------------------------------
-- Personas, roles y usuarios
-- ---------------------------------------------------------------------
CREATE TABLE persona (
    id_persona       INT AUTO_INCREMENT PRIMARY KEY,
    dni              VARCHAR(15)  NOT NULL UNIQUE,
    nombre           VARCHAR(80)  NOT NULL,
    apellido         VARCHAR(80)  NOT NULL,
    telefono         VARCHAR(30)  NULL,
    email            VARCHAR(120) NULL,
    fecha_nacimiento DATE         NULL,
    INDEX idx_persona_apellido (apellido)
) ENGINE=InnoDB;

CREATE TABLE rol (
    id_rol INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(40) NOT NULL UNIQUE
) ENGINE=InnoDB;

CREATE TABLE usuario (
    id_usuario    INT AUTO_INCREMENT PRIMARY KEY,
    id_persona    INT NOT NULL,
    id_rol        INT NOT NULL,
    username      VARCHAR(50)  NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    activo        TINYINT(1)   NOT NULL DEFAULT 1,
    FOREIGN KEY (id_persona) REFERENCES persona(id_persona),
    FOREIGN KEY (id_rol)     REFERENCES rol(id_rol)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- Obra social, paciente, profesional, especialidad
-- ---------------------------------------------------------------------
CREATE TABLE obra_social (
    id_obra_social INT AUTO_INCREMENT PRIMARY KEY,
    nombre         VARCHAR(120) NOT NULL UNIQUE,
    activo         TINYINT(1)   NOT NULL DEFAULT 1
) ENGINE=InnoDB;

CREATE TABLE paciente (
    id_paciente     INT AUTO_INCREMENT PRIMARY KEY,
    id_persona      INT NOT NULL UNIQUE,
    id_obra_social  INT NULL,
    numero_afiliado VARCHAR(50) NULL,
    FOREIGN KEY (id_persona)     REFERENCES persona(id_persona),
    FOREIGN KEY (id_obra_social) REFERENCES obra_social(id_obra_social)
) ENGINE=InnoDB;

CREATE TABLE especialidad (
    id_especialidad INT AUTO_INCREMENT PRIMARY KEY,
    nombre          VARCHAR(80) NOT NULL UNIQUE
) ENGINE=InnoDB;

CREATE TABLE profesional (
    id_profesional  INT AUTO_INCREMENT PRIMARY KEY,
    id_persona      INT NOT NULL UNIQUE,
    id_especialidad INT NOT NULL,
    matricula       VARCHAR(40) NOT NULL UNIQUE,
    activo          TINYINT(1)  NOT NULL DEFAULT 1,
    FOREIGN KEY (id_persona)      REFERENCES persona(id_persona),
    FOREIGN KEY (id_especialidad) REFERENCES especialidad(id_especialidad)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- Agenda del profesional (bloques semanales)
-- ---------------------------------------------------------------------
CREATE TABLE agenda (
    id_agenda          INT AUTO_INCREMENT PRIMARY KEY,
    id_profesional     INT  NOT NULL,
    dia_semana         TINYINT NOT NULL COMMENT '1=Lun ... 7=Dom',
    hora_inicio        TIME NOT NULL,
    hora_fin           TIME NOT NULL,
    duracion_turno_min INT  NOT NULL DEFAULT 20,
    consultorio        VARCHAR(20) NULL,
    FOREIGN KEY (id_profesional) REFERENCES profesional(id_profesional)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- Estudios clínicos
-- ---------------------------------------------------------------------
CREATE TABLE tipo_estudio (
    id_tipo_estudio    INT AUTO_INCREMENT PRIMARY KEY,
    nombre             VARCHAR(120) NOT NULL UNIQUE,
    sector             VARCHAR(60)  NOT NULL,
    requiere_ayuno     TINYINT(1)   NOT NULL DEFAULT 0,
    preparacion_previa VARCHAR(255) NULL,
    duracion_min       INT          NOT NULL DEFAULT 30
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- Turno: unifica consultorio externo y estudio clínico
-- ---------------------------------------------------------------------
CREATE TABLE turno (
    id_turno        INT AUTO_INCREMENT PRIMARY KEY,
    tipo            ENUM('CONSULTORIO','ESTUDIO') NOT NULL,
    id_paciente     INT NOT NULL,
    id_profesional  INT NULL,
    id_tipo_estudio INT NULL,
    fecha_hora      DATETIME NOT NULL,
    consultorio     VARCHAR(20) NULL,
    sector          VARCHAR(60) NULL,
    estado          ENUM('PENDIENTE','PRESENTE','ATENDIDO','AUSENTE','CANCELADO')
                    NOT NULL DEFAULT 'PENDIENTE',
    modalidad_pago  ENUM('OBRA_SOCIAL','PARTICULAR') NULL,
    fecha_creacion  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (id_paciente)     REFERENCES paciente(id_paciente),
    FOREIGN KEY (id_profesional)  REFERENCES profesional(id_profesional),
    FOREIGN KEY (id_tipo_estudio) REFERENCES tipo_estudio(id_tipo_estudio),
    INDEX idx_turno_fecha  (fecha_hora),
    INDEX idx_turno_estado (estado)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- Historia clínica
-- ---------------------------------------------------------------------
CREATE TABLE historia_clinica (
    id_historia    INT AUTO_INCREMENT PRIMARY KEY,
    id_paciente    INT  NOT NULL UNIQUE,
    fecha_apertura DATE NOT NULL DEFAULT (CURRENT_DATE),
    FOREIGN KEY (id_paciente) REFERENCES paciente(id_paciente)
) ENGINE=InnoDB;

CREATE TABLE entrada_hc (
    id_entrada     INT AUTO_INCREMENT PRIMARY KEY,
    id_historia    INT  NOT NULL,
    id_profesional INT  NOT NULL,
    id_turno       INT  NULL,
    fecha_hora     DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    sintomas       TEXT NULL,
    diagnostico    TEXT NULL,
    tratamiento    TEXT NULL,
    observaciones  TEXT NULL,
    FOREIGN KEY (id_historia)    REFERENCES historia_clinica(id_historia),
    FOREIGN KEY (id_profesional) REFERENCES profesional(id_profesional),
    FOREIGN KEY (id_turno)       REFERENCES turno(id_turno)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- Orden de servicio (estudios desde guardia / internación, CU-B-002B)
-- ---------------------------------------------------------------------
CREATE TABLE orden_servicio (
    id_orden                    INT AUTO_INCREMENT PRIMARY KEY,
    id_paciente                 INT NOT NULL,
    id_tipo_estudio             INT NOT NULL,
    id_profesional_solicitante  INT NOT NULL,
    sector_origen               ENUM('GUARDIA','INTERNACION') NOT NULL,
    ubicacion                   VARCHAR(60)  NULL,
    preparacion                 VARCHAR(255) NULL,
    estado                      ENUM('PENDIENTE','EN_PROCESO','REALIZADO','BLOQUEADO','CANCELADO')
                                NOT NULL DEFAULT 'PENDIENTE',
    fecha_creacion              DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (id_paciente)                 REFERENCES paciente(id_paciente),
    FOREIGN KEY (id_tipo_estudio)             REFERENCES tipo_estudio(id_tipo_estudio),
    FOREIGN KEY (id_profesional_solicitante)  REFERENCES profesional(id_profesional)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- Cola de espera unificada (llamador)
-- ---------------------------------------------------------------------
CREATE TABLE cola_espera (
    id_cola       INT AUTO_INCREMENT PRIMARY KEY,
    id_paciente   INT NOT NULL,
    id_turno      INT NULL,
    id_orden      INT NULL,
    sector        VARCHAR(60) NOT NULL COMMENT 'consultorio_N, laboratorio, imagenes, etc.',
    numero_orden  INT NOT NULL,
    estado        ENUM('EN_ESPERA','LLAMADO','EN_ATENCION','FINALIZADO','AUSENTE')
                  NOT NULL DEFAULT 'EN_ESPERA',
    fecha_ingreso DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (id_paciente) REFERENCES paciente(id_paciente),
    FOREIGN KEY (id_turno)    REFERENCES turno(id_turno),
    FOREIGN KEY (id_orden)    REFERENCES orden_servicio(id_orden),
    INDEX idx_cola_sector_estado (sector, estado)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- Insumos y estudios realizados
-- ---------------------------------------------------------------------
CREATE TABLE insumo (
    id_insumo     INT AUTO_INCREMENT PRIMARY KEY,
    nombre        VARCHAR(120) NOT NULL UNIQUE,
    stock_actual  INT NOT NULL DEFAULT 0,
    stock_minimo  INT NOT NULL DEFAULT 0
) ENGINE=InnoDB;

CREATE TABLE estudio_realizado (
    id_estudio_real     INT AUTO_INCREMENT PRIMARY KEY,
    id_paciente         INT NOT NULL,
    id_tipo_estudio     INT NOT NULL,
    id_turno            INT NULL,
    id_orden            INT NULL,
    id_profesional      INT NOT NULL,
    fecha_hora          DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    observaciones       TEXT NULL,
    comprobante_codigo  VARCHAR(40) NOT NULL UNIQUE,
    FOREIGN KEY (id_paciente)     REFERENCES paciente(id_paciente),
    FOREIGN KEY (id_tipo_estudio) REFERENCES tipo_estudio(id_tipo_estudio),
    FOREIGN KEY (id_turno)        REFERENCES turno(id_turno),
    FOREIGN KEY (id_orden)        REFERENCES orden_servicio(id_orden),
    FOREIGN KEY (id_profesional)  REFERENCES profesional(id_profesional)
) ENGINE=InnoDB;

-- =====================================================================
-- DATOS SEED
-- =====================================================================
INSERT INTO rol (nombre) VALUES
    ('ADMINISTRATIVO'),
    ('RECEPCIONISTA'),
    ('MEDICO'),
    ('TECNICO'),
    ('PACIENTE'),
    ('SUPERADMIN');

INSERT INTO obra_social (nombre) VALUES
    ('OSDE'),
    ('Swiss Medical'),
    ('Galeno'),
    ('PAMI'),
    ('IOMA');

INSERT INTO especialidad (nombre) VALUES
    ('Clínica Médica'),
    ('Cardiología'),
    ('Pediatría'),
    ('Traumatología'),
    ('Ginecología');

INSERT INTO tipo_estudio (nombre, sector, requiere_ayuno, preparacion_previa, duracion_min) VALUES
    ('Análisis de sangre',    'LABORATORIO', 1, 'Ayuno de 8 horas', 15),
    ('Radiografía de tórax',  'IMAGENES',    0, NULL,               20),
    ('Ecografía abdominal',   'IMAGENES',    1, 'Ayuno de 6 horas', 30),
    ('Electrocardiograma',    'CARDIOLOGIA', 0, NULL,               15);

INSERT INTO insumo (nombre, stock_actual, stock_minimo) VALUES
    ('Tubos de extracción',  200, 30),
    ('Agujas descartables',  500, 50),
    ('Guantes de látex',     800, 100),
    ('Gel para ecografía',    30,  5);

-- ---------------------------------------------------------------------
-- USUARIOS DEL SISTEMA
-- ---------------------------------------------------------------------

-- Superadmin (password: super123) — acceso a todos los módulos
INSERT INTO persona (dni, nombre, apellido, telefono, email)
VALUES ('30000001', 'Super', 'Admin', '011-0000-0001', 'superadmin@clinica.local');
INSERT INTO usuario (id_persona, id_rol, username, password_hash, activo)
VALUES (LAST_INSERT_ID(),
        (SELECT id_rol FROM rol WHERE nombre = 'SUPERADMIN'),
        'superadmin',
        '4e4c56e4a15f89f05c2f4c72613da2a18c9665d4f0d6acce16415eb06f9be776', 1);
-- ^ SHA256('super123')

-- Administrativo (password: admin123)
INSERT INTO persona (dni, nombre, apellido, telefono, email)
VALUES ('30000000', 'Admin', 'Sistema', '011-0000-0000', 'admin@clinica.local');
INSERT INTO usuario (id_persona, id_rol, username, password_hash, activo)
VALUES (LAST_INSERT_ID(),
        (SELECT id_rol FROM rol WHERE nombre = 'ADMINISTRATIVO'),
        'admin',
        '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 1);

-- Recepcionista (password: recep123)
INSERT INTO persona (dni, nombre, apellido, telefono, email)
VALUES ('28000222', 'María', 'Gómez', '011-2222-2222', 'mgomez@clinica.local');
INSERT INTO usuario (id_persona, id_rol, username, password_hash, activo)
VALUES (LAST_INSERT_ID(),
        (SELECT id_rol FROM rol WHERE nombre = 'RECEPCIONISTA'),
        'mgomez',
        '5d37ed314cf2b5c8462b52b12cd512e2ac4a180e75598da4f12bfb0dea6d0a67', 1);

-- ---------------------------------------------------------------------
-- PROFESIONALES (uno por especialidad) + sus usuarios
--   Médicos: password medico123   |   Técnico: password tecnico123
-- ---------------------------------------------------------------------
SET @h_med = '673ab82a6530ee3bd9b04ee72a4d66afa7fa059aedc685cf44e35d29d90ebafa'; -- medico123
SET @h_tec = '2bd5100f475915a8990f6a4b342ac161e5eb754581d81a4b6462843e63601ada'; -- tecnico123

-- Carlos Pérez — Clínica Médica (cperez)
INSERT INTO persona (dni, nombre, apellido, telefono, email)
VALUES ('25000111', 'Carlos', 'Pérez', '011-1111-1111', 'cperez@clinica.local');
SET @p_cperez = LAST_INSERT_ID();
INSERT INTO profesional (id_persona, id_especialidad, matricula)
VALUES (@p_cperez, (SELECT id_especialidad FROM especialidad WHERE nombre='Clínica Médica'), 'MN-12345');
SET @prof_cperez = LAST_INSERT_ID();
INSERT INTO usuario (id_persona, id_rol, username, password_hash, activo)
VALUES (@p_cperez, (SELECT id_rol FROM rol WHERE nombre='MEDICO'), 'cperez', @h_med, 1);

-- Laura Fernández — Cardiología (lfernandez)
INSERT INTO persona (dni, nombre, apellido, telefono, email)
VALUES ('26000112', 'Laura', 'Fernández', '011-1111-1112', 'lfernandez@clinica.local');
SET @p_lfer = LAST_INSERT_ID();
INSERT INTO profesional (id_persona, id_especialidad, matricula)
VALUES (@p_lfer, (SELECT id_especialidad FROM especialidad WHERE nombre='Cardiología'), 'MN-22001');
SET @prof_lfer = LAST_INSERT_ID();
INSERT INTO usuario (id_persona, id_rol, username, password_hash, activo)
VALUES (@p_lfer, (SELECT id_rol FROM rol WHERE nombre='MEDICO'), 'lfernandez', @h_med, 1);

-- Diego Romero — Pediatría (dromero)
INSERT INTO persona (dni, nombre, apellido, telefono, email)
VALUES ('27000113', 'Diego', 'Romero', '011-1111-1113', 'dromero@clinica.local');
SET @p_drom = LAST_INSERT_ID();
INSERT INTO profesional (id_persona, id_especialidad, matricula)
VALUES (@p_drom, (SELECT id_especialidad FROM especialidad WHERE nombre='Pediatría'), 'MN-22002');
INSERT INTO usuario (id_persona, id_rol, username, password_hash, activo)
VALUES (@p_drom, (SELECT id_rol FROM rol WHERE nombre='MEDICO'), 'dromero', @h_med, 1);

-- Martín Sosa — Traumatología (msosa)
INSERT INTO persona (dni, nombre, apellido, telefono, email)
VALUES ('27000114', 'Martín', 'Sosa', '011-1111-1114', 'msosa@clinica.local');
SET @p_msosa = LAST_INSERT_ID();
INSERT INTO profesional (id_persona, id_especialidad, matricula)
VALUES (@p_msosa, (SELECT id_especialidad FROM especialidad WHERE nombre='Traumatología'), 'MN-22003');
INSERT INTO usuario (id_persona, id_rol, username, password_hash, activo)
VALUES (@p_msosa, (SELECT id_rol FROM rol WHERE nombre='MEDICO'), 'msosa', @h_med, 1);

-- Paula Díaz — Ginecología (pdiaz)
INSERT INTO persona (dni, nombre, apellido, telefono, email)
VALUES ('27000115', 'Paula', 'Díaz', '011-1111-1115', 'pdiaz@clinica.local');
SET @p_pdiaz = LAST_INSERT_ID();
INSERT INTO profesional (id_persona, id_especialidad, matricula)
VALUES (@p_pdiaz, (SELECT id_especialidad FROM especialidad WHERE nombre='Ginecología'), 'MN-22004');
INSERT INTO usuario (id_persona, id_rol, username, password_hash, activo)
VALUES (@p_pdiaz, (SELECT id_rol FROM rol WHERE nombre='MEDICO'), 'pdiaz', @h_med, 1);

-- Sergio Luna — Técnico de estudios (sluna)
INSERT INTO persona (dni, nombre, apellido, telefono, email)
VALUES ('27000116', 'Sergio', 'Luna', '011-1111-1116', 'sluna@clinica.local');
SET @p_sluna = LAST_INSERT_ID();
INSERT INTO profesional (id_persona, id_especialidad, matricula)
VALUES (@p_sluna, (SELECT id_especialidad FROM especialidad WHERE nombre='Clínica Médica'), 'MT-30001');
INSERT INTO usuario (id_persona, id_rol, username, password_hash, activo)
VALUES (@p_sluna, (SELECT id_rol FROM rol WHERE nombre='TECNICO'), 'sluna', @h_tec, 1);

-- ---------------------------------------------------------------------
-- AGENDAS (para que "Tomar turno" tenga disponibilidad sin cargar a mano)
--   dia_semana: 1=Lun .. 7=Dom
-- ---------------------------------------------------------------------
-- Carlos Pérez: Lun/Mié/Vie 08:00-12:00, 20 min, Consultorio 1
INSERT INTO agenda (id_profesional, dia_semana, hora_inicio, hora_fin, duracion_turno_min, consultorio) VALUES
    (@prof_cperez, 1, '08:00:00', '12:00:00', 20, 'Consultorio 1'),
    (@prof_cperez, 3, '08:00:00', '12:00:00', 20, 'Consultorio 1'),
    (@prof_cperez, 5, '08:00:00', '12:00:00', 20, 'Consultorio 1');
-- Laura Fernández: Mar/Jue 14:00-18:00, 30 min, Consultorio 2
INSERT INTO agenda (id_profesional, dia_semana, hora_inicio, hora_fin, duracion_turno_min, consultorio) VALUES
    (@prof_lfer, 2, '14:00:00', '18:00:00', 30, 'Consultorio 2'),
    (@prof_lfer, 4, '14:00:00', '18:00:00', 30, 'Consultorio 2');

-- ---------------------------------------------------------------------
-- PACIENTES (con y sin obra social) + historia clínica abierta
-- ---------------------------------------------------------------------
-- Juan González — OSDE
INSERT INTO persona (dni, nombre, apellido, telefono, email, fecha_nacimiento)
VALUES ('35000333', 'Juan', 'González', '011-3333-3333', 'jgonzalez@mail.com', '1990-05-12');
SET @p_juan = LAST_INSERT_ID();
INSERT INTO paciente (id_persona, id_obra_social, numero_afiliado)
VALUES (@p_juan, (SELECT id_obra_social FROM obra_social WHERE nombre='OSDE'), 'OSDE-998877');
SET @pac_juan = LAST_INSERT_ID();
INSERT INTO historia_clinica (id_paciente) VALUES (@pac_juan);
SET @hc_juan = LAST_INSERT_ID();

-- Ana Martínez — Swiss Medical
INSERT INTO persona (dni, nombre, apellido, telefono, email, fecha_nacimiento)
VALUES ('33444555', 'Ana', 'Martínez', '011-4444-5555', 'amartinez@mail.com', '1985-09-30');
SET @p_ana = LAST_INSERT_ID();
INSERT INTO paciente (id_persona, id_obra_social, numero_afiliado)
VALUES (@p_ana, (SELECT id_obra_social FROM obra_social WHERE nombre='Swiss Medical'), 'SM-445566');
SET @pac_ana = LAST_INSERT_ID();
INSERT INTO historia_clinica (id_paciente) VALUES (@pac_ana);
SET @hc_ana = LAST_INSERT_ID();

-- Pedro Sánchez — particular (sin obra social)
INSERT INTO persona (dni, nombre, apellido, telefono, email, fecha_nacimiento)
VALUES ('29888777', 'Pedro', 'Sánchez', '011-9999-8888', 'psanchez@mail.com', '1978-02-18');
SET @p_pedro = LAST_INSERT_ID();
INSERT INTO paciente (id_persona, id_obra_social, numero_afiliado)
VALUES (@p_pedro, NULL, NULL);
SET @pac_pedro = LAST_INSERT_ID();
INSERT INTO historia_clinica (id_paciente) VALUES (@pac_pedro);

-- Lucía Romero — PAMI
INSERT INTO persona (dni, nombre, apellido, telefono, email, fecha_nacimiento)
VALUES ('41222333', 'Lucía', 'Romero', '011-7777-6666', 'lromero@mail.com', '2001-11-05');
SET @p_lucia = LAST_INSERT_ID();
INSERT INTO paciente (id_persona, id_obra_social, numero_afiliado)
VALUES (@p_lucia, (SELECT id_obra_social FROM obra_social WHERE nombre='PAMI'), 'PAMI-112233');
SET @pac_lucia = LAST_INSERT_ID();
INSERT INTO historia_clinica (id_paciente) VALUES (@pac_lucia);

-- ---------------------------------------------------------------------
-- HISTORIA CLÍNICA: atenciones previas de ejemplo
-- ---------------------------------------------------------------------
INSERT INTO entrada_hc (id_historia, id_profesional, fecha_hora, sintomas, diagnostico, tratamiento, observaciones) VALUES
    (@hc_juan, @prof_cperez, NOW() - INTERVAL 90 DAY,
     'Tos persistente y fiebre', 'Bronquitis aguda', 'Amoxicilina 500mg c/8h por 7 días', 'Reposo. Control en 10 días.'),
    (@hc_juan, @prof_cperez, NOW() - INTERVAL 30 DAY,
     'Control post tratamiento', 'Evolución favorable', 'Alta médica', 'Sin complicaciones.'),
    (@hc_ana,  @prof_lfer,   NOW() - INTERVAL 15 DAY,
     'Palpitaciones', 'Arritmia leve', 'Control con Holter', 'Solicitar electrocardiograma de seguimiento.');

-- =====================================================================
-- Fin del script
-- Usuarios disponibles:
--   superadmin / super123   (SUPERADMIN — ve todos los módulos)
--   admin      / admin123   (ADMINISTRATIVO)
--   cperez     / medico123  (MEDICO — Clínica Médica)
--   lfernandez / medico123  (MEDICO — Cardiología)
--   dromero    / medico123  (MEDICO — Pediatría)
--   msosa      / medico123  (MEDICO — Traumatología)
--   pdiaz      / medico123  (MEDICO — Ginecología)
--   sluna      / tecnico123 (TECNICO — estudios)
--   mgomez     / recep123   (RECEPCIONISTA)
-- Pacientes: Juan González (OSDE), Ana Martínez (Swiss Medical),
--            Pedro Sánchez (particular), Lucía Romero (PAMI)
-- =====================================================================
