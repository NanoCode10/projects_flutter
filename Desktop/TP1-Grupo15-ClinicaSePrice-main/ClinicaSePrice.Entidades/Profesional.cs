namespace ClinicaSePrice.Entidades;

public class Profesional : Persona
{
    public int IdProfesional { get; set; }
    public Especialidad Especialidad { get; set; } = new();
    public string Matricula { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}
