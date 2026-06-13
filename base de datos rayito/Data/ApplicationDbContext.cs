using Microsoft.EntityFrameworkCore;

namespace base_de_datos_rayito.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        // ==========================================================
        // MÓDULO 1: PERFIL, CONEXIONES Y NOTIFICACIONES
        // ==========================================================
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<SeguidorUsuario> Seguidores { get; set; }
        public DbSet<BloqueoUsuario> BloqueosUsuarios { get; set; }
        public DbSet<Notificacion> Notificaciones { get; set; }

        // ==========================================================
        // MÓDULO 2: COLECCIONES, CATÁLOGO Y PRODUCTOS
        // ==========================================================
        public DbSet<Coleccion> Colecciones { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<LikeColeccion> LikesColecciones { get; set; }

        // TABLAS DE CATÁLOGO (Listas predefinidas del sistema)
        public DbSet<CatalogoMarca> Catalogo_Marcas { get; set; }
        public DbSet<CatalogoOrigen> Catalogo_Origenes { get; set; }
        public DbSet<CatalogoTipo> Catalogo_Tipos { get; set; }
        public DbSet<CatalogoEdicion> Catalogo_Ediciones { get; set; }
        public DbSet<CatalogoEstado> Catalogo_Estados { get; set; }
        public DbSet<CatalogoNumPiezas> Catalogo_NumPiezas { get; set; }
        public DbSet<CatalogoDificultad> Catalogo_Dificultades { get; set; }

        // ==========================================================
        // MÓDULO 3: SOCIEDAD (CHAT Y GRUPOS)
        // ==========================================================
        public DbSet<GrupoChat> GruposChats { get; set; }
        public DbSet<MiembroGrupo> MiembrosGrupos { get; set; }
        public DbSet<InvitacionGrupo> InvitacionesGrupos { get; set; }
        public DbSet<MensajeGrupo> MensajesGrupos { get; set; }

        // ==========================================================
        // MÓDULO 4: BÚSQUEDA Y TAGS
        // ==========================================================
        public DbSet<Tag> Tags { get; set; }
        public DbSet<ColeccionTag> ColeccionTags { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ------------------------------------------------------
            // 1. EVITAR ERRORES DE ELIMINACIÓN EN CASCADA MÚLTIPLE (SQL SERVER)
            // ------------------------------------------------------

            modelBuilder.Entity<Producto>()
                .Property(p => p.Costo)
                .HasPrecision(18, 2);

            // Reglas para Bloqueos de Usuarios
            modelBuilder.Entity<BloqueoUsuario>()
                .HasOne(b => b.Bloqueador)
                .WithMany()
                .HasForeignKey(b => b.ID_Bloqueador)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<BloqueoUsuario>()
                .HasOne(b => b.Bloqueado)
                .WithMany()
                .HasForeignKey(b => b.ID_Bloqueado)
                .OnDelete(DeleteBehavior.NoAction);

            // Reglas para Seguidores de Usuarios
            modelBuilder.Entity<SeguidorUsuario>()
                .HasOne(s => s.Seguidor)
                .WithMany()
                .HasForeignKey(s => s.ID_Seguidor)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SeguidorUsuario>()
                .HasOne(s => s.Seguido)
                .WithMany()
                .HasForeignKey(s => s.ID_Seguido)
                .OnDelete(DeleteBehavior.NoAction);

            // Reglas para Likes de Colecciones
            modelBuilder.Entity<LikeColeccion>()
                .HasOne(lc => lc.Usuario)
                .WithMany()
                .HasForeignKey(lc => lc.ID_Usuario)
                .OnDelete(DeleteBehavior.NoAction);

            // Reglas para relaciones de Usuarios dentro de Grupos
            modelBuilder.Entity<InvitacionGrupo>()
                .HasOne(i => i.UsuarioInvitado)
                .WithMany()
                .HasForeignKey(i => i.ID_Usuario_Invitado)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<MiembroGrupo>()
                .HasOne(mg => mg.Usuario)
                .WithMany()
                .HasForeignKey(mg => mg.ID_Usuario)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<MensajeGrupo>()
                .HasOne(m => m.Remitente)
                .WithMany()
                .HasForeignKey(m => m.ID_Usuario)
                .OnDelete(DeleteBehavior.NoAction);

            // ------------------------------------------------------
            // 2. CONFIGURACIÓN DE LLAVES PRIMARIAS COMPUESTAS
            // ------------------------------------------------------

            // Seguidores (ID_Seguidor e ID_Seguido forman la llave)
            modelBuilder.Entity<SeguidorUsuario>()
                .HasKey(s => new { s.ID_Seguidor, s.ID_Seguido });

            // Bloqueos de Usuario (ID_Bloqueador e ID_Bloqueado forman la llave)
            modelBuilder.Entity<BloqueoUsuario>()
                .HasKey(b => new { b.ID_Bloqueador, b.ID_Bloqueado });

            // Likes de Colección (ID_Usuario e ID_Coleccion forman la llave)
            modelBuilder.Entity<LikeColeccion>()
                .HasKey(lc => new { lc.ID_Usuario, lc.ID_Coleccion });

            // Miembros de Grupo (ID_Grupo e ID_Usuario forman la llave)
            modelBuilder.Entity<MiembroGrupo>()
                .HasKey(mg => new { mg.ID_Grupo, mg.ID_Usuario });

            // Colección Tags (ID_Coleccion e ID_Tag forman la llave)
            modelBuilder.Entity<ColeccionTag>()
                .HasKey(ct => new { ct.ID_Coleccion, ct.ID_Tag });
        }
    }
}
