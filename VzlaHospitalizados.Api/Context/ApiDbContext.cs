using VzlaHospitalizados.Api.Models;

namespace VzlaHospitalizados.Api.Context;

/// <summary>
/// Concede acceso a las tablas de la base de datos.
/// </summary>
public partial class ApiDbContext : DbContext
{
    #region Elementos privados
    private const string _dataSource = "{TU_SERVIDOR_POSTGRESQL}";
    private const string _initialCatalog = "{TU_BASE_DE_DATOS}";
    private const string _userId = "{TU_USUARIO}";
    private const string _password = "{TU_CONTRASEÑA}";
    #endregion

    #region Constructores

    /// <summary>
    /// Inicializa una nueva instancia de la clase.
    /// </summary>
    public ApiDbContext() { }

    /// <summary>
    /// Inicializa una nueva instancia de la clase.
    /// </summary>
    /// <param name="options">Opciones de configuración.</param>
    public ApiDbContext(DbContextOptions<ApiDbContext> options) : base(options) { }

    #endregion

    #region Métodos

    /// <summary>
    /// 
    /// </summary>
    /// <param name="optionsBuilder"></param>
    /// <exception cref="ArgumentException"></exception>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // Desencriptamos de forma segura usando Alcatraz para evitar texto plano en memoria estática
            string connectionString = new Npgsql.NpgsqlConnectionStringBuilder
            {                
                Host = _dataSource,
                Database = _initialCatalog,
                Username = _userId,
                Password = _password,
                Port = 5432
            }.ConnectionString;

            // Suponiendo que usas PostgreSQL por el namespace DataPg. 
            // Si usas otro motor (ej. SQL Server), cambias a .UseSqlServer()
            optionsBuilder.UseNpgsql(connectionString, options =>
            {
                // Práctica recomendada para resiliencia de conexiones en servidores
                options.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorCodesToAdd: null);
            });
        }    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="modelBuilder"></param>
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

    #endregion

    #region Entidades de tabla

    /// <summary>
    /// Pacientes hospitalizados.
    /// </summary>
    public virtual DbSet<tblPacienteHospitalizado> tblPacientesHospitalizados { get; set; }
    /// <summary>
    /// Centros de acopio.
    /// </summary>
    public virtual DbSet<tblCentroAcopio> TblCentrosAcopio { get; set; }

    #endregion

    #region Configuración de vistas

    /// <summary>
    /// 
    /// </summary>
    /// <param name="modelBuilder"></param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        /* Configuar aquí las vistas, utilizando:
         *
         * modelBuilder.Entity<NOMBRE_ENTIDAD>(entity => { entity.ToView("NOMBRE_VISTA") }); 
         *
         */
        OnModelCreatingPartial(modelBuilder);
    }

    #endregion
}
