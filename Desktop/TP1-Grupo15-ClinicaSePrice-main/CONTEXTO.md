# CONTEXTO — TP1 Clínica SePrice

> Documento para retomar el proyecto rápido. Si lo abrís en una sesión nueva (vos o Claude), leelo primero.

## Qué es

TP1 de Procesos Productivos 2 — IFTS N° 29 — 3er cuatrimestre 2026 — **Grupo 15**
(Albareda, Arenas, Cabrera, Macia, Pelearuzza).

Sistema de gestión para la **Clínica SePrice** que cubre 8 casos de uso documentados en
`TP1_PP2_ComA_Grupo15_Albareda_Cabrera_Arenas_Pelearuzza_Macia (2).md`:

- **Circuito A — Consultorios externos:** Tomar turno, Acreditar turno, Registrar atención en HC.
- **Circuito B — Estudios clínicos:** Tomar turno para estudio, Acreditar laboratorio sin turno,
  Solicitar estudio guardia/internación, Acreditar paciente con turno, Atender paciente.

## Stack

| Capa | Tecnología |
|---|---|
| UI | WinForms (.NET 8) |
| Lógica de negocio | C# .NET 8 (class lib) |
| Acceso a datos | ADO.NET puro con `MySql.Data 8.4.0` (sin EF, sin Dapper — el SQL queda a la vista) |
| Base de datos | MySQL 9.3 local |
| IDE | Visual Studio 2022 |

## Arquitectura — 4 proyectos en `TP1_Grupo15_ClinicaSePrice.sln`

```
ClinicaSePrice.UI            (WinForms, Startup Project)
        │
        ▼
ClinicaSePrice.Servicios     (validación, reglas de negocio, sesión)
        │
        ▼
ClinicaSePrice.DAL           (DAOs con ADO.NET, transacciones)
        │
        ▼
ClinicaSePrice.Entidades     (POCOs + enums, sin dependencias)
```

**Regla:** la UI nunca toca DAL directamente. Pasa siempre por Servicios.

## Convenciones de modelado

- **Herencia para mostrar OOP:** `Paciente : Persona`, `Profesional : Persona`.
  La DB tiene `persona` + `paciente` (FK) como tablas separadas. Los DAOs hacen JOIN al mapear.
- **Composición para relaciones N a N o referencias opcionales:** `Turno.Paciente`, `Turno.Profesional?`, `Turno.TipoEstudio?` (un turno es de consultorio O de estudio, nunca ambos).
- **Enums** en `Entidades/Enums.cs` espejan los `ENUM` de MySQL: `EstadoTurno`, `TipoTurno`, `ModalidadPago`, `EstadoOrdenServicio`, `SectorOrigen`, `EstadoCola`.
- **Roles** como constantes string en `Entidades/Rol.cs` (`Roles.Administrativo`, etc.) — coinciden con la columna `rol.nombre`.

## Sesión y autorización

- `Servicios/SesionActual.cs` (estática) guarda el `Usuario` logueado durante la app.
- `FormPrincipal.ConfigurarMenuPorRol()` habilita/deshabilita los botones del menú según `SesionActual.RolActual`.
- Los formularios sensibles chequean el rol al entrar mediante `ClinicaSePrice.UI/AccesoForm.cs`.

## Base de datos

- Script único: `db/set_db.sql` (idempotente: `DROP DATABASE IF EXISTS` al inicio).
- Cargar con: `mysql -u root -p clinica_seprice < db/set_db.sql` o `mysql -e "source db/set_db.sql"`.
- **Encoding:** todo `utf8mb4`. Si en algún momento un pipe rompe acentos, usar `source` en vez de `< file`.
- Usuarios seed (passwords ya hasheados con SHA256):
  - `admin / admin123` — ADMINISTRATIVO
  - `cperez / medico123` — MEDICO
  - `mgomez / recep123` — RECEPCIONISTA
- Paciente seed: Juan González, DNI 35000333, OSDE.

## Conexión

- `ClinicaSePrice.DAL/ConexionDB.cs` ya no usa solo constantes hardcoded.
- Default: `localhost:3306` / `root:root` / DB `clinica_seprice`.
- La app puede cambiar estos datos desde el link **Conexión** del login.
- La configuración se guarda en `conexion-db.json` junto al ejecutable.
- Si el archivo no existe o está mal formado, vuelve a los valores por defecto.
- La cadena usa `AllowPublicKeyRetrieval=True` para evitar el error típico de MySQL
  con RSA public key en conexiones locales.

## Lo que ya funciona end-to-end

- Login con SHA256 contra la DB (`AuthService`).
- Configuración de conexión a DB desde la UI (`FormConexionDB`) con botón de prueba.
- Menú principal con habilitación por rol.
- ABM completo de pacientes: buscar (DNI/nombre/apellido), alta transaccional (persona + paciente + apertura de HC), modificación con validación de DNI duplicado, eliminación con manejo de FK violations.
- Autogestión de paciente desde login: crea persona + paciente + historia clínica + usuario PACIENTE en una sola transacción.

## Convenciones de código

- `Nullable` y `ImplicitUsings` habilitados en todos los proyectos.
- Forms con `.Designer.cs` partial (header `#nullable enable`). Controls inicializados por código en `InitializeComponent()` — se puede usar el diseñador visual de VS sin problema.
- Sin comentarios salvo cuando el "por qué" no es obvio.
- DAOs: `using` para `MySqlConnection`/`Command`/`Reader`. Las operaciones multi-tabla van en transacción.
- Servicios: validaciones de input + reglas de negocio (ej: "no DNI duplicado"). Pueden tirar `ArgumentException` (validación) o `InvalidOperationException` (regla de negocio).
- UI captura esas dos excepciones por separado para mostrar mensaje al usuario.

## Verificación rápida tras tocar cosas

```powershell
$dn = "C:\Program Files\dotnet\dotnet.exe"
& $dn build TP1_Grupo15_ClinicaSePrice.sln -c Debug
```

(El SDK 9 o 10 compila el target `net8.0` sin necesidad de instalar el SDK 8 explícitamente.)

Flujos verificados manualmente / por smoke real en esta máquina:

- login con roles `SUPERADMIN`, `ADMINISTRATIVO`, `RECEPCIONISTA`, `MEDICO`, `TECNICO`
- tomar turno consultorio
- acreditar turno
- llamador + atención + historia clínica
- circuito de estudios completo
- laboratorio sin turno
- solicitud de estudio por guardia / internación
- autogestión de paciente + login posterior

## Login

- `ClinicaSePrice.UI/FormLogin.*` tiene un layout más visual con imagen lateral.
- La imagen se toma de `docs/img/logo.png` y se copia al output como `Assets/logo.png`.
- El foco inicial queda en el botón **Ingresar** para que se vea el placeholder de usuario.
- `Usuario` y `Contraseña` usan placeholders dentro del textbox.

## Git / colaboración

- Repo: https://github.com/juanmanuelalbareda/TP1-Grupo15-ClinicaSePrice (público).
- Branch única `main`. Si el grupo crece en paralelismo, conviene branches por feature (`feature/llamador`, `feature/estudios`, etc.) + PR.
- Antes de empezar el día: `git pull`. Antes de cerrar: `git push`.
- El `.gitignore` ya excluye `bin/`, `obj/`, `.vs/`, `*.user`, `*.suo`, `_smoketest/`.
