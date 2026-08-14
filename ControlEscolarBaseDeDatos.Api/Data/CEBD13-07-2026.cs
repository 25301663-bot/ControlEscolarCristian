using ControlEscolarBaseDeDatos.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ControlEscolarBaseDeDatos.Api.Data;

// DbContext permite realizar CRUD sin escribir codigo SQL
public class ControlEscolarDbContext : DbContext
{
    // Constructor recibe cadena de conexión a la BD
    public ControlEscolarDbContext(DbContextOptions<ControlEscolarDbContext> options)
        : base(options)
    {
    }

    // Asignar Modelos
    public DbSet<Estado> Estados { get; set; }
    public DbSet<Municipio> Municipios { get; set; }
    public DbSet<Localidad> Localidades { get; set; }
    public DbSet<Genero> Generos { get; set; }
    public DbSet<Carrera> Carreras { get; set; }
    public DbSet<DatosPersonales> DatosPersonales { get; set; }
    public DbSet<Alumno> Alumnos { get; set; }
    public DbSet<TipoPersonal> TiposPersonal { get; set; }
    public DbSet<Personal> Personal { get; set; }
    public DbSet<DatosEscuela> DatosEscuela { get; set; }

    // Asignar campos a propiedades
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        ConfigurarEstados(modelBuilder);
        ConfigurarMunicipios(modelBuilder);
        ConfigurarLocalidades(modelBuilder);
        ConfigurarGeneros(modelBuilder);
        ConfigurarCarreras(modelBuilder);
        ConfigurarDatosPersonales(modelBuilder);
        ConfigurarAlumnos(modelBuilder);
        ConfigurarTiposPersonal(modelBuilder);
        ConfigurarPersonal(modelBuilder);
        ConfigurarDatosEscuela(modelBuilder);
    }

    private static void ConfigurarEstados(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Estado>(entity =>
        {
            entity.ToTable("TableEstados");

            entity.HasKey(e => e.IdEstado);

            entity.Property(e => e.IdEstado)
                .HasColumnName("IdEstado");

            entity.Property(e => e.Nombre)
                .HasColumnName("Nombre")
                .HasMaxLength(50)
                .IsRequired();

            entity.HasIndex(e => e.Nombre)
                .IsUnique();
        });
    }

    private static void ConfigurarMunicipios(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Municipio>(entity =>
        {
            entity.ToTable("TableMunicipio");

            entity.HasKey(e => e.IdMunicipio);

            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsRequired();

            entity.HasOne(e => e.Estado)
                .WithMany(e => e.Municipios)
                .HasForeignKey(e => e.IdEstado)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigurarLocalidades(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Localidad>(entity =>
        {
            entity.ToTable("TableLocalidad");

            entity.HasKey(e => e.IdLocalidad);

            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsRequired();

            entity.HasOne(e => e.Municipio)
                .WithMany(e => e.Localidades)
                .HasForeignKey(e => e.IdMunicipio)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigurarGeneros(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Genero>(entity =>
        {
            entity.ToTable("TableGenero");

            entity.HasKey(e => e.IdGenero);

            entity.Property(e => e.Nombre)
                .HasColumnName("Genero")
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(e => e.Nombre)
                .IsUnique();
        });
    }

    private static void ConfigurarCarreras(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Carrera>(entity =>
        {
            entity.ToTable("TableCarreras");

            entity.HasKey(e => e.IdCarrera);

            entity.Property(e => e.Nombre)
                .HasColumnName("NombreCarrera")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.Estatus)
                .HasDefaultValue(true);

            entity.HasIndex(e => e.Nombre)
                .IsUnique();

            // --- DATOS INICIALES (SEED DATA) ---
            entity.HasData(
                new Carrera { IdCarrera = 1, Nombre = "Desarrollo de Software Multiplataforma", Estatus = true },
                new Carrera { IdCarrera = 2, Nombre = "Mecatrónica", Estatus = true },
                new Carrera { IdCarrera = 3, Nombre = "Tecnologías de la Información", Estatus = true }
            );
        });
    }

    private static void ConfigurarDatosPersonales(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DatosPersonales>(entity =>
        {
            entity.ToTable("TableDatosPersonales");

            entity.HasKey(e => e.IdDatosPersonales);

            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(e => e.ApellidoPaterno)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(e => e.ApellidoMaterno)
                .HasMaxLength(50);

            entity.Property(e => e.FechaNacimiento)
                .HasColumnType("date");

            entity.Property(e => e.Curp)
                .HasColumnName("CURP")
                .HasMaxLength(20);

            entity.Property(e => e.Email)
                .HasMaxLength(100);

            entity.Property(e => e.Telefono)
                .HasMaxLength(15);

            entity.Property(e => e.Calle)
                .HasMaxLength(80);

            entity.Property(e => e.NumeroExterior)
                .HasMaxLength(10);

            entity.Property(e => e.NumeroInterior)
                .HasMaxLength(10);

            entity.Property(e => e.CodigoPostal)
                .HasMaxLength(10);

            entity.HasOne(e => e.Localidad)
                .WithMany(e => e.DatosPersonales)
                .HasForeignKey(e => e.IdLocalidad)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Genero)
                .WithMany()
                .HasForeignKey(e => e.IdGenero)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.Curp)
                .IsUnique()
                .HasFilter("[CURP] IS NOT NULL");
        });
    }

    private static void ConfigurarAlumnos(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Alumno>(entity =>
        {
            entity.ToTable("TableAlumnos");

            entity.HasKey(e => e.IdAlumno);

            entity.Property(e => e.Matricula)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(e => e.Estatus)
                .HasDefaultValue(true);

            entity.HasIndex(e => e.Matricula)
                .IsUnique();

            entity.HasIndex(e => e.IdDatosPersonales)
                .IsUnique();

            entity.HasOne(e => e.Carrera)
                .WithMany(e => e.Alumnos)
                .HasForeignKey(e => e.IdCarrera)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.DatosPersonales)
                .WithOne(e => e.Alumno)
                .HasForeignKey<Alumno>(e => e.IdDatosPersonales)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigurarTiposPersonal(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TipoPersonal>(entity =>
        {
            entity.ToTable("TableTipoPersonal");

            entity.HasKey(e => e.IdTipo);

            entity.Property(e => e.Nombre)
                .HasColumnName("Personal")
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(e => e.Nombre)
                .IsUnique();
        });
    }

    private static void ConfigurarPersonal(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Personal>(entity =>
        {
            entity.ToTable("TablePersonal");

            entity.HasKey(e => e.IdPersonal);

            entity.Property(e => e.ClaveEmpleado)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(e => e.Estatus)
                .HasDefaultValue(true);

            entity.HasIndex(e => e.ClaveEmpleado)
                .IsUnique();

            entity.HasIndex(e => e.IdDatosPersonales)
                .IsUnique();

            entity.HasOne(e => e.DatosPersonales)
                .WithOne(e => e.Personal)
                .HasForeignKey<Personal>(e => e.IdDatosPersonales)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.TipoPersonal)
                .WithMany(e => e.Personal)
                .HasForeignKey(e => e.IdTipo)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigurarDatosEscuela(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DatosEscuela>(entity =>
        {
            entity.ToTable("TableDatosEscuela");

            entity.HasKey(e => e.IdDatosEscuela);

            entity.Property(e => e.Cct)
                .HasColumnName("CCT")
                .HasMaxLength(10)
                .IsRequired();

            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.Telefono)
                .HasMaxLength(15);

            entity.Property(e => e.Email)
                .HasMaxLength(100);

            entity.Property(e => e.Calle)
                .HasMaxLength(80);

            entity.Property(e => e.NumeroExterior)
                .HasMaxLength(10);

            entity.Property(e => e.NumeroInterior)
                .HasMaxLength(10);

            entity.Property(e => e.CodigoPostal)
                .HasMaxLength(10);

            entity.HasIndex(e => e.Cct)
                .IsUnique();

            entity.HasOne(e => e.Localidad)
                .WithMany(e => e.Escuelas)
                .HasForeignKey(e => e.IdLocalidad)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}