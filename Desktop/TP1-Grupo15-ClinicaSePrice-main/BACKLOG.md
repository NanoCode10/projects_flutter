# BACKLOG — TP1 Clínica SePrice

> Pasos pendientes ordenados por dependencias. Cada item indica los archivos a tocar y de qué depende.
> Cuando termines uno, marcalo `[x]` y commiteá.

## ✅ Hecho

- [x] Estructura solución 4 capas + DB schema + seed
- [x] Login con SHA256 + sesión por rol
- [x] Menú principal habilitando opciones por rol
- [x] ABM de pacientes (buscar, alta, modificar, eliminar)
- [x] Repo en GitHub (privado, 3 colaboradores invitados)
- [x] **B1.1 — ABM de profesionales** (buscar, alta, modificar, baja lógica activo/inactivo,
  combo de especialidades, validación de DNI y matrícula duplicados). Acceso ADMINISTRATIVO.
- [x] **B1.2 — ABM de agenda del profesional** (bloques semanales con validación de
  superposición). Acceso ADMINISTRATIVO.
- [x] **B1.3 — CU-A-001 Tomar turno consultorio** (genera slots desde la agenda,
  descuenta ocupados y pasados, busca/registra paciente, valida concurrencia).
  Acceso ADMINISTRATIVO / RECEPCIONISTA / PACIENTE. **→ Sprint 1 COMPLETO.**
- [x] **B2.1 — CU-A-002 Acreditar turno** (busca paciente, turno PENDIENTE→PRESENTE
  + modalidad, lo encola con número de orden por sector/día). Acceso RECEPCIONISTA.
- [x] **B2.2 — CU-A-003 Llamador + atención en HC** (cola por sector, llamar
  siguiente, marcar ausente, atender → registra entrada de HC, turno ATENDIDO
  y cola FINALIZADO). Acceso MEDICO/TECNICO. **→ Circuito A COMPLETO.**
- [x] **B3.1 — ABM tipos de estudio + insumos** (CRUD, validación de nombre
  único, insumos resaltan bajo stock). Acceso ADMINISTRATIVO.
- [x] **B3.2 — CU-B-001 Tomar turno estudio** (slots por horario fijo del
  sector + duración del estudio, aviso de ayuno/preparación). Acceso
  ADMINISTRATIVO / RECEPCIONISTA / PACIENTE.
- [x] **B3.3 — CU-B-002A Acreditar laboratorio sin turno** (walk-in:
  busca/registra paciente, valida cupo diario, encola sin turno). Acceso
  RECEPCIONISTA.
- [x] **B3.4 — CU-B-002B Solicitar estudio guardia/internación** (médico
  genera orden_servicio + encola; exige preparación si requiere ayuno).
  Acceso MEDICO.
- [x] **B3.5 — CU-B-002C Acreditar turno estudio** (FormAcreditarTurno
  parametrizado por tipo; bug de mapeo de TipoEstudio corregido de paso).
  Acceso RECEPCIONISTA.
- [x] **B3.6 — CU-B-003 Atender paciente según estudio** (3 caminos:
  turno/orden/walk-in; estudio_realizado + comprobante único + descuento
  de insumos transaccional). Acceso MEDICO/TECNICO.
  **→ Los 8 casos de uso del TP están implementados y probados.**

## 🔜 Sprint 1 — Profesionales, agenda y Tomar Turno (CU-A-001)

Sin estos ABMs no se puede tomar un turno de consultorio.

- [x] **B1.1 — ABM de profesionales** ✅ HECHO

- [x] **B1.2 — ABM de agenda del profesional** ✅ HECHO
  - Entidad `Agenda` + enum `DiaSemana` (1=Lun..7=Dom).
  - `AgendaDAO` (CRUD, listar por profesional). `AgendaService` valida:
    inicio < fin, duración > 0, duración ≤ bloque, y **no superposición**
    de bloques del mismo profesional el mismo día (bloques contiguos sí se permiten).
  - `FormAgenda` (combo de profesional + grid de bloques) y `FormAgendaEdit`.
  - Botón en menú, acceso ADMINISTRATIVO. Baja física (turno no tiene FK a agenda).

- [x] **B1.3 — CU-A-001 Tomar turno consultorio** ✅ HECHO
  - `SlotDisponible` (DTO). `TurnoDAO` (Registrar, horarios ocupados,
    chequeo de turno de paciente/profesional, listar por paciente).
  - `TurnoService.GenerarSlotsDisponibles` expande la agenda semanal en
    slots concretos, descuenta ocupados y horarios pasados (máx 60 días).
  - `TurnoService.TomarTurnoConsultorio` re-valida concurrencia (slot
    libre + paciente sin turno a esa hora) e inserta estado PENDIENTE.
  - `FormTomarTurno`: especialidad → profesional → rango → grilla de
    slots → buscar/registrar paciente → confirmar.

## 🔜 Sprint 2 — Acreditar + Llamador + HC (CU-A-002, CU-A-003)

Esto es la pieza central según la fundamentación del grupo.

- [x] **B2.1 — CU-A-002 Acreditar turno paciente** ✅ HECHO
  - `TurnoDAO.AcreditarTurnoYEncolar` (transacción: UPDATE turno→PRESENTE +
    modalidad, calcula nº de orden por sector/día, INSERT en cola_espera).
  - `TurnoService.AcreditarTurno` valida: turno existe, es CONSULTORIO,
    está PENDIENTE, es de hoy, y si modalidad=OBRA_SOCIAL el paciente
    tiene cobertura activa.
  - `FormAcreditarTurno`: busca por DNI, lista turnos de consultorio
    pendientes de hoy, fuerza PARTICULAR si no tiene OS, devuelve el
    número de orden asignado.
  - **Acceso:** RECEPCIONISTA. Nota: el INSERT inicial en cola_espera
    quedó en `TurnoDAO` (operación atómica del CU). El `ColaEsperaDAO`
    completo (listar/cambiar estado para el llamador) se hace en B2.2.

- [x] **B2.2 — CU-A-003 Llamador + atender en HC** ✅ HECHO
  - `ColaEsperaDAO` (sectores activos, listar por sector, próximo en
    espera, cambiar estado, marcar ausente atómico turno+cola).
  - `HistoriaClinicaDAO` (obtener/crear HC, listar entradas, registrar
    atención: INSERT entrada_hc + turno→ATENDIDO + cola→FINALIZADO, atómico).
  - `LlamadorService` + `HistoriaClinicaService`.
  - `ProfesionalDAO.BuscarPorIdPersona` (mapea usuario logueado→profesional).
  - `FormLlamador`: cola por sector, llamar siguiente, marcar ausente,
    atender → abre `FormHistoriaClinica`.
  - `FormHistoriaClinica`: doble modo — atención (desde llamador) y
    consulta solo-lectura por DNI (desde menú).
  - **Acceso:** MEDICO/TECNICO (llamador), MEDICO (HC consulta).

## 🔜 Sprint 3 — Circuito B: Estudios clínicos

Reutiliza llamador, agenda y HC del Sprint 2.

- [x] **B3.1 — ABM tipos de estudio + insumos** ✅ HECHO
  - `TipoEstudioDAO/Service` (CRUD, buscar, sectores DISTINCT para combo
    editable), `FormTiposEstudio` + `FormTipoEstudioEdit`.
  - `InsumoDAO/Service` (CRUD, buscar), `FormInsumos` (resalta bajo stock
    en rojo) + `FormInsumoEdit`.
  - Baja física con manejo de FK 1451 (como Paciente). Validación de
    nombre único en ambos.
  - **Acceso:** ADMINISTRATIVO

- [x] **B3.2 — CU-B-001 Tomar turno estudio** ✅ HECHO
  - `TurnoService.GenerarSlotsEstudio`: como no hay tabla de agenda para
    estudios, usa horario fijo Lun-Vie 08:00-16:00 + `tipo.DuracionMin`,
    descuenta turnos de estudio tomados y horarios pasados.
  - `TurnoService.TomarTurnoEstudio`: re-valida concurrencia, inserta
    turno ESTUDIO (sector = tipo.Sector, sin profesional).
  - `TurnoDAO`: ListarHorariosOcupadosEstudio + TipoEstudioTieneTurnoEn.
  - `FormTomarTurnoEstudio`: combo de tipo, muestra sector/duración y
    **aviso de ayuno/preparación**, rango, slots, buscar/registrar
    paciente, confirmar (recuerda la preparación en el mensaje).
  - **Acceso:** ADMINISTRATIVO, RECEPCIONISTA, PACIENTE

- [x] **B3.3 — CU-B-002A Acreditar laboratorio sin turno** ✅ HECHO
  - `ColaEsperaDAO.EncolarSinTurno` (tx, id_turno NULL, número por
    sector/día) + `ContarEnColaHoy` para el cupo.
  - `LaboratorioService.IngresarSinTurno`: valida cupo diario por sector
    (tope fijo 50, no hay tabla de capacidad en el esquema) y encola.
  - `FormLaboratorioSinTurno`: busca/registra paciente, combo de tipo de
    estudio con aviso de ayuno, ingresa a la cola e informa el nº de orden.
  - Se integra con el llamador existente (aparecen sin turno asociado).
  - **Acceso:** RECEPCIONISTA (autogestión paciente → Sprint 4)

- [x] **B3.4 — CU-B-002B Solicitar estudio guardia/internación** ✅ HECHO
  - `OrdenServicioDAO.RegistrarYEncolar` (tx: INSERT orden_servicio +
    cálculo de nº de orden + INSERT cola_espera con id_orden, sin turno).
  - `OrdenServicioService.Solicitar`: valida paciente/tipo/profesional/
    sector y exige preparación si el estudio requiere ayuno.
  - `FormSolicitarEstudio`: médico logueado como solicitante, busca/
    registra paciente, tipo de estudio, sector GUARDIA/INTERNACION,
    ubicación y preparación (autocompleta desde el tipo de estudio).
  - Se integra con el llamador (entradas con id_orden, sin turno).
  - **Acceso:** MEDICO

- [x] **B3.5 — CU-B-002C Acreditar paciente con turno para estudio** ✅ HECHO
  - `TurnoDAO.ListarPendientesEstudioHoy` + mapeo de `TipoEstudio` en
    `Mapear` (faltaba el JOIN a tipo_estudio — bug encontrado por el
    smoke test, ya corregido).
  - `TurnoService`: `Acreditar(idTurno, modalidad, tipoEsperado)`
    privado parametrizado; públicos `AcreditarTurno` (consultorio) y
    `AcreditarTurnoEstudio`. Sector de estudio = `turno.Sector`.
  - `FormAcreditarTurno` parametrizado por `TipoTurno` (constructor sin
    args = consultorio, compatible con B2.1).
  - **Acceso:** RECEPCIONISTA (botón propio "Acreditar turno estudio").

- [x] **B3.6 — CU-B-003 Atender paciente según estudio** ✅ HECHO
  - `EstudioRealizadoDAO.RegistrarYCerrar`: transacción que inserta
    estudio_realizado (comprobante único), descuenta insumos (valida
    stock; rollback total si falta), cola FINALIZADO, turno ATENDIDO
    y/o orden REALIZADO según corresponda.
  - `OrdenServicioDAO.ObtenerIdTipoEstudio` + `EstudioService`
    (ResolverTipoEstudio según turno/orden/walk-in; RegistrarEstudio
    genera el comprobante `EST-yyyyMMddHHmmss-<guid>`).
  - `FormRealizarEstudio`: tipo resuelto o elegible (walk-in), grilla
    editable de insumos con cantidades, observaciones.
  - `FormLlamador` parametrizado por `ModoLlamador` (Consultorio→HC /
    Estudio→FormRealizarEstudio); reutilizado, no duplicado.
  - **Acceso:** MEDICO/TECNICO. **→ Circuito B COMPLETO. Los 8 CU listos.**

## 🔜 Sprint 4 — Pulido, autogestión paciente, entrega

- [x] **Usuario SUPERADMIN con acceso a todos los módulos** ✅ HECHO
  - Rol `SUPERADMIN` + usuario `superadmin`/`super123`. `Roles.Superadmin`.
  - `FormPrincipal.ConfigurarMenuPorRol`: si es SUPERADMIN habilita todos
    los botones y retorna.
- [x] **Enriquecer el seed `set_db.sql`** ✅ HECHO
  - Un profesional por especialidad con su usuario (cperez, lfernandez,
    dromero, msosa, pdiaz) + técnico sluna. Seed reescrito con variables
    de sesión `@...` (más robusto que LAST_INSERT_ID encadenado).
  - 4 pacientes (Juan/OSDE, Ana/Swiss, Pedro/particular, Lucía/PAMI).
  - Agendas de cperez y lfernandez + 3 entradas de HC de ejemplo.
- [x] **Form de autogestión para rol PACIENTE** ✅ HECHO — `FormRegistroPaciente`
  desde el login + `AutogestionService` + `UsuarioDAO.RegistrarPacienteConUsuario`
  (transacción persona+paciente+HC+usuario PACIENTE). Sacar turno: el rol
  PACIENTE ya tenía habilitado Tomar turno en el menú.
- [x] **ABM de obras sociales** ✅ HECHO — CRUD completo + baja lógica.
- [x] **Chequeo de permisos por rol al abrir cada Form** ✅ HECHO —
  helper `AccesoForm.Verificar` aplicado a todos los forms de menú;
  SUPERADMIN pasa siempre.
- [x] **Validaciones de formato** ✅ HECHO — `Validaciones` (DNI numérico,
  email, teléfono) en Paciente/Profesional/Autogestión.
- [x] **README de entrega** ✅ HECHO — `README.md`.

### Desarrollo futuro (fuera de alcance de esta entrega)

- [ ] ABM de usuarios y roles (alta de empleados por el administrativo).
  El seed ya provee todos los usuarios necesarios para la demo.
- [ ] Auditoría: log de quién/cuándo vio o modificó una HC (NFR de CU-A-003).
- [ ] Password con salt/bcrypt en vez de SHA-256 (mejor práctica).
- [ ] Notificación al paciente (email/SMS) — mock, fuera de scope.
- [ ] Preseleccionar al paciente logueado en Tomar Turno (hoy ingresa su DNI).

## 🛠️ Deuda técnica / mejoras opcionales

- Mover credenciales de DB a `appsettings.local.json` (no versionado) en vez de hardcoded en `ConexionDB.cs`.
- Reemplazar smoke tests manuales por proyecto xUnit/NUnit real.
- Cubrir el caso de pérdida de conexión durante una atención (CU-A-003 lo menciona en NFR).
- Refactor del llamador a `BindingList<>` con notificación automática al grid (auto-refresh).

## 📋 Asignación sugerida en el grupo

| Sprint | Quién | CU |
|---|---|---|
| Sprint 1 | 2 personas | B1.1, B1.2, B1.3 |
| Sprint 2 | 2 personas | B2.1, B2.2 |
| Sprint 3 | 2-3 personas (en paralelo) | B3.1 a B3.6 |
| Sprint 4 | Todos | pulido + entrega |

**Tip de coordinación:** quien trabaje en `FormPrincipal` o en `db/set_db.sql` lo avisa en el grupo antes — son los archivos donde más fácil chocan dos PRs.
