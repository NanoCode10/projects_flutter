# Clínica SePrice — TP1 Procesos Productivos 2

Sistema de gestión de turnos, atención y estudios clínicos para la Clínica
SePrice. **IFTS N° 29 — Procesos Productivos 2 — 3er cuatrimestre 2026 —
Grupo 15** (Albareda, Arenas, Cabrera, Macia, Pelearuzza).

Cubre los 8 casos de uso del enunciado, en dos circuitos:

- **Circuito A — Consultorios externos:** CU-A-001 Tomar turno · CU-A-002
  Acreditar turno · CU-A-003 Llamador + atención en historia clínica.
- **Circuito B — Estudios clínicos:** CU-B-001 Tomar turno de estudio ·
  CU-B-002A Laboratorio sin turno · CU-B-002B Solicitar estudio de
  guardia/internación · CU-B-002C Acreditar turno de estudio ·
  CU-B-003 Atender estudio (registro + comprobante + descuento de insumos).

## Tecnología

| Capa | Detalle |
|---|---|
| UI | WinForms (.NET 8) |
| Negocio | C# .NET 8 — `ClinicaSePrice.Servicios` |
| Datos | ADO.NET con `MySql.Data 8.4.0` (sin ORM: el SQL queda a la vista) |
| Base | MySQL 8+ |
| IDE | Visual Studio 2022 |

Arquitectura en 4 capas: **UI → Servicios → DAL → Entidades**. La UI nunca
toca la DAL directamente; siempre pasa por Servicios. Las operaciones que
afectan varias tablas (alta de paciente, acreditar, atender) son
transaccionales.

## Cómo levantarlo

1. **Crear la base** (MySQL en `localhost:3306`):
   ```
   mysql -u root -p < db/set_db.sql
   ```
   El script es idempotente (`DROP DATABASE IF EXISTS` al inicio): crea el
   esquema completo y los datos de prueba.
2. **Conexión:** si tu MySQL no es `root` / `root` en `localhost:3306`,
   abrí la app y usá **Conexión** en la esquina superior derecha del login.
   Ahí podés cambiar servidor, base, usuario, contraseña y puerto, probar
   la conexión y guardar. La configuración queda persistida en
   `conexion-db.json` junto al ejecutable.
3. **Abrir** `TP1_Grupo15_ClinicaSePrice.sln` en Visual Studio 2022.
4. Click derecho en **`ClinicaSePrice.UI`** → *Establecer como proyecto de
   inicio* → **F5**. (VS restaura el paquete NuGet automáticamente.)

## Usuarios de prueba

| Usuario | Contraseña | Rol |
|---|---|---|
| `superadmin` | `super123` | SUPERADMIN — acceso a todos los módulos (recomendado para la demo) |
| `admin` | `admin123` | ADMINISTRATIVO |
| `mgomez` | `recep123` | RECEPCIONISTA |
| `cperez` | `medico123` | MÉDICO — Clínica Médica |
| `lfernandez` | `medico123` | MÉDICO — Cardiología |
| `dromero` | `medico123` | MÉDICO — Pediatría |
| `msosa` | `medico123` | MÉDICO — Traumatología |
| `pdiaz` | `medico123` | MÉDICO — Ginecología |
| `sluna` | `tecnico123` | TÉCNICO — atención de estudios |

Un paciente también puede **crear su propia cuenta** desde el link
**Registrarme** en la pantalla de login (autogestión).

**Pacientes seed:** Juan González (OSDE, con historia clínica),
Ana Martínez (Swiss Medical), Pedro Sánchez (particular), Lucía Romero (PAMI).
**Agendas ya cargadas:** Carlos Pérez (Lun/Mié/Vie 08–12) y
Laura Fernández (Mar/Jue 14–18).

## Recorrido sugerido para la defensa

Entrar como **`superadmin`** (ve todo sin cambiar de sesión).

**Circuito A (consultorio):**
1. *Tomar turno consultorio* → Especialidad *Clínica Médica* →
   Dr. Pérez → hay turnos disponibles (la agenda viene cargada) → DNI
   `35000333` → confirmar.
2. *Acreditar turno consultorio* → DNI `35000333` → modalidad → acreditar
   (queda con número de orden en la cola).
3. *Llamador consultorio* → llamar siguiente → *Atender* → se carga la
   atención en la historia clínica (el turno queda ATENDIDO).

**Circuito B (estudios):**
1. *Tomar turno estudio* / *Laboratorio sin turno* / *Solicitar estudio
   guardia-internación*: tres formas de ingresar a la cola de estudios.
2. *Atención de estudios* → llamar siguiente → *Atender* → se registra el
   estudio con un **comprobante único** y se **descuentan los insumos**
   consumidos del stock (transaccional: si falta stock, se cancela todo).

## Roles y permisos

El menú principal habilita las opciones según el rol; además **cada
formulario revalida el rol al abrirse** (defensa en profundidad — no se
confía solo en el botón deshabilitado). `SUPERADMIN` accede a todo.

## Pantalla de acceso

La pantalla de login quedó con:

- acceso rápido a **Conexión** para configurar la DB sin tocar código
- autogestión de pacientes desde el link **Registrarme**
- imagen lateral tomada de `docs/img/logo.png`
- placeholders en usuario y contraseña para una carga más limpia

## Decisiones de diseño relevantes

- **Herencia** `Paciente : Persona` y `Profesional : Persona` (la base
  separa `persona` de las tablas hijas; los DAO hacen el JOIN).
- **Cola de espera unificada** para los dos circuitos: una entrada puede
  venir de un turno, de una orden de servicio, o de un ingreso sin turno.
- **Baja lógica** donde hay referencias históricas (profesional, obra
  social, vía campo `activo`); **baja física** con manejo de FK donde es
  seguro (tipo de estudio, insumo).
- Contraseñas con **SHA-256**. Conexión y transacciones con ADO.NET puro.

## Estado y trabajo futuro

Los 8 casos de uso están implementados y probados de punta a punta. En
`BACKLOG.md` queda el detalle de lo hecho y lo planificado como
**desarrollo futuro** (auditoría de HC, hashing con salt, notificaciones,
proyecto de tests automatizados, etc.).
