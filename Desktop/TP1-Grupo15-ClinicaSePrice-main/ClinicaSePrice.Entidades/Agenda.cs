namespace ClinicaSePrice.Entidades;

public class Agenda
{
    public int IdAgenda { get; set; }
    public int IdProfesional { get; set; }
    public DiaSemana DiaSemana { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
    public int DuracionTurnoMin { get; set; } = 20;
    public string? Consultorio { get; set; }

    public string DiaNombre => DiaSemana switch
    {
        DiaSemana.Lunes     => "Lunes",
        DiaSemana.Martes    => "Martes",
        DiaSemana.Miercoles => "Miércoles",
        DiaSemana.Jueves    => "Jueves",
        DiaSemana.Viernes   => "Viernes",
        DiaSemana.Sabado    => "Sábado",
        DiaSemana.Domingo   => "Domingo",
        _ => DiaSemana.ToString()
    };

    public string Rango => $"{HoraInicio:hh\\:mm} - {HoraFin:hh\\:mm}";
}
