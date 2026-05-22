using System.Text.Json;
using MySql.Data.MySqlClient;

namespace ClinicaSePrice.DAL;

public static class ConexionDB
{
    private const string ServidorPorDefecto  = "localhost";
    private const string BaseDatosPorDefecto = "clinica_seprice";
    private const string UsuarioPorDefecto   = "root";
    private const string PasswordPorDefecto  = "root";
    private const int    PuertoPorDefecto    = 3306;

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private static readonly string RutaConfig = Path.Combine(
        AppContext.BaseDirectory, "conexion-db.json");

    public static string CadenaConexion => ConstruirCadenaConexion(ObtenerConfiguracion());

    public static MySqlConnection NuevaConexion() => new(CadenaConexion);

    public static ConexionDbConfig ObtenerConfiguracion()
    {
        if (!File.Exists(RutaConfig))
            return ConfigPorDefecto();

        try
        {
            var json = File.ReadAllText(RutaConfig);
            var cfg = JsonSerializer.Deserialize<ConexionDbConfig>(json);
            return Normalizar(cfg);
        }
        catch
        {
            return ConfigPorDefecto();
        }
    }

    public static void GuardarConfiguracion(ConexionDbConfig config)
    {
        var normalizada = Validar(Normalizar(config));
        var json = JsonSerializer.Serialize(normalizada, JsonOptions);
        File.WriteAllText(RutaConfig, json);
    }

    public static void ProbarConexion(ConexionDbConfig config)
    {
        var normalizada = Validar(Normalizar(config));
        using var conn = new MySqlConnection(ConstruirCadenaConexion(normalizada));
        conn.Open();
    }

    private static ConexionDbConfig ConfigPorDefecto() => new()
    {
        Servidor = ServidorPorDefecto,
        BaseDatos = BaseDatosPorDefecto,
        Usuario = UsuarioPorDefecto,
        Password = PasswordPorDefecto,
        Puerto = PuertoPorDefecto
    };

    private static ConexionDbConfig Normalizar(ConexionDbConfig? config)
    {
        var cfg = config ?? ConfigPorDefecto();
        cfg.Servidor = string.IsNullOrWhiteSpace(cfg.Servidor) ? ServidorPorDefecto : cfg.Servidor.Trim();
        cfg.BaseDatos = string.IsNullOrWhiteSpace(cfg.BaseDatos) ? BaseDatosPorDefecto : cfg.BaseDatos.Trim();
        cfg.Usuario = string.IsNullOrWhiteSpace(cfg.Usuario) ? UsuarioPorDefecto : cfg.Usuario.Trim();
        cfg.Password ??= string.Empty;
        cfg.Puerto = cfg.Puerto <= 0 ? PuertoPorDefecto : cfg.Puerto;
        return cfg;
    }

    private static ConexionDbConfig Validar(ConexionDbConfig config)
    {
        if (string.IsNullOrWhiteSpace(config.Servidor))
            throw new ArgumentException("El servidor es obligatorio.");
        if (string.IsNullOrWhiteSpace(config.BaseDatos))
            throw new ArgumentException("La base de datos es obligatoria.");
        if (string.IsNullOrWhiteSpace(config.Usuario))
            throw new ArgumentException("El usuario es obligatorio.");
        if (config.Puerto <= 0)
            throw new ArgumentException("El puerto debe ser mayor a 0.");
        return config;
    }

    private static string ConstruirCadenaConexion(ConexionDbConfig config) =>
        $"Server={config.Servidor};Port={config.Puerto};Database={config.BaseDatos};" +
        $"Uid={config.Usuario};Pwd={config.Password};Charset=utf8mb4;" +
        "SslMode=None;AllowPublicKeyRetrieval=True;TreatTinyAsBoolean=true;";
}
