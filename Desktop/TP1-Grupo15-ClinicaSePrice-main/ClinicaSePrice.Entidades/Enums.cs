namespace ClinicaSePrice.Entidades;

public enum TipoTurno
{
    CONSULTORIO,
    ESTUDIO
}

public enum EstadoTurno
{
    PENDIENTE,
    PRESENTE,
    ATENDIDO,
    AUSENTE,
    CANCELADO
}

public enum ModalidadPago
{
    OBRA_SOCIAL,
    PARTICULAR
}

public enum EstadoOrdenServicio
{
    PENDIENTE,
    EN_PROCESO,
    REALIZADO,
    BLOQUEADO,
    CANCELADO
}

public enum SectorOrigen
{
    GUARDIA,
    INTERNACION
}

public enum EstadoCola
{
    EN_ESPERA,
    LLAMADO,
    EN_ATENCION,
    FINALIZADO,
    AUSENTE
}

public enum DiaSemana
{
    Lunes = 1,
    Martes = 2,
    Miercoles = 3,
    Jueves = 4,
    Viernes = 5,
    Sabado = 6,
    Domingo = 7
}
