using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace base_de_datos_rayito.Migrations
{
    /// <inheritdoc />
    public partial class InicializacionBaseDatos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Catalogo_Dificultades",
                columns: table => new
                {
                    ID_Dificultad = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Catalogo_Dificultades", x => x.ID_Dificultad);
                });

            migrationBuilder.CreateTable(
                name: "Catalogo_Ediciones",
                columns: table => new
                {
                    ID_Edicion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Catalogo_Ediciones", x => x.ID_Edicion);
                });

            migrationBuilder.CreateTable(
                name: "Catalogo_Estados",
                columns: table => new
                {
                    ID_Estado = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Catalogo_Estados", x => x.ID_Estado);
                });

            migrationBuilder.CreateTable(
                name: "Catalogo_Marcas",
                columns: table => new
                {
                    ID_Marca = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Catalogo_Marcas", x => x.ID_Marca);
                });

            migrationBuilder.CreateTable(
                name: "Catalogo_NumPiezas",
                columns: table => new
                {
                    ID_NumPiezas = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Catalogo_NumPiezas", x => x.ID_NumPiezas);
                });

            migrationBuilder.CreateTable(
                name: "Catalogo_Origenes",
                columns: table => new
                {
                    ID_Origen = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Catalogo_Origenes", x => x.ID_Origen);
                });

            migrationBuilder.CreateTable(
                name: "Catalogo_Tipos",
                columns: table => new
                {
                    ID_Tipo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Catalogo_Tipos", x => x.ID_Tipo);
                });

            migrationBuilder.CreateTable(
                name: "Tags",
                columns: table => new
                {
                    ID_Tag = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Palabra_Clave = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tags", x => x.ID_Tag);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    ID_Usuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo_Usuario = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Fecha_Nacimiento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Contrasenia = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Anios_Coleccionista = table.Column<int>(type: "int", nullable: false),
                    Descripcion_Perfil = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Foto_Perfil = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.ID_Usuario);
                });

            migrationBuilder.CreateTable(
                name: "BloqueosUsuarios",
                columns: table => new
                {
                    ID_Bloqueador = table.Column<int>(type: "int", nullable: false),
                    ID_Bloqueado = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BloqueosUsuarios", x => new { x.ID_Bloqueador, x.ID_Bloqueado });
                    table.ForeignKey(
                        name: "FK_BloqueosUsuarios_Usuarios_ID_Bloqueado",
                        column: x => x.ID_Bloqueado,
                        principalTable: "Usuarios",
                        principalColumn: "ID_Usuario");
                    table.ForeignKey(
                        name: "FK_BloqueosUsuarios_Usuarios_ID_Bloqueador",
                        column: x => x.ID_Bloqueador,
                        principalTable: "Usuarios",
                        principalColumn: "ID_Usuario");
                });

            migrationBuilder.CreateTable(
                name: "Colecciones",
                columns: table => new
                {
                    ID_Coleccion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_Usuario = table.Column<int>(type: "int", nullable: false),
                    Nombre_Coleccion = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Musica_Fondo_URL = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Colecciones", x => x.ID_Coleccion);
                    table.ForeignKey(
                        name: "FK_Colecciones_Usuarios_ID_Usuario",
                        column: x => x.ID_Usuario,
                        principalTable: "Usuarios",
                        principalColumn: "ID_Usuario",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GruposChats",
                columns: table => new
                {
                    ID_Grupo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_Creador = table.Column<int>(type: "int", nullable: false),
                    Nombre_Grupo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Foto_Grupo = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GruposChats", x => x.ID_Grupo);
                    table.ForeignKey(
                        name: "FK_GruposChats_Usuarios_ID_Creador",
                        column: x => x.ID_Creador,
                        principalTable: "Usuarios",
                        principalColumn: "ID_Usuario",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Notificaciones",
                columns: table => new
                {
                    ID_Notificacion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_Usuario = table.Column<int>(type: "int", nullable: false),
                    Tipo_Notificacion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mensaje = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Estado_Lectura = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notificaciones", x => x.ID_Notificacion);
                    table.ForeignKey(
                        name: "FK_Notificaciones_Usuarios_ID_Usuario",
                        column: x => x.ID_Usuario,
                        principalTable: "Usuarios",
                        principalColumn: "ID_Usuario",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Seguidores",
                columns: table => new
                {
                    ID_Seguidor = table.Column<int>(type: "int", nullable: false),
                    ID_Seguido = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Seguidores", x => new { x.ID_Seguidor, x.ID_Seguido });
                    table.ForeignKey(
                        name: "FK_Seguidores_Usuarios_ID_Seguido",
                        column: x => x.ID_Seguido,
                        principalTable: "Usuarios",
                        principalColumn: "ID_Usuario");
                    table.ForeignKey(
                        name: "FK_Seguidores_Usuarios_ID_Seguidor",
                        column: x => x.ID_Seguidor,
                        principalTable: "Usuarios",
                        principalColumn: "ID_Usuario");
                });

            migrationBuilder.CreateTable(
                name: "ColeccionTags",
                columns: table => new
                {
                    ID_Coleccion = table.Column<int>(type: "int", nullable: false),
                    ID_Tag = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ColeccionTags", x => new { x.ID_Coleccion, x.ID_Tag });
                    table.ForeignKey(
                        name: "FK_ColeccionTags_Colecciones_ID_Coleccion",
                        column: x => x.ID_Coleccion,
                        principalTable: "Colecciones",
                        principalColumn: "ID_Coleccion",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ColeccionTags_Tags_ID_Tag",
                        column: x => x.ID_Tag,
                        principalTable: "Tags",
                        principalColumn: "ID_Tag",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LikesColecciones",
                columns: table => new
                {
                    ID_Usuario = table.Column<int>(type: "int", nullable: false),
                    ID_Coleccion = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LikesColecciones", x => new { x.ID_Usuario, x.ID_Coleccion });
                    table.ForeignKey(
                        name: "FK_LikesColecciones_Colecciones_ID_Coleccion",
                        column: x => x.ID_Coleccion,
                        principalTable: "Colecciones",
                        principalColumn: "ID_Coleccion",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LikesColecciones_Usuarios_ID_Usuario",
                        column: x => x.ID_Usuario,
                        principalTable: "Usuarios",
                        principalColumn: "ID_Usuario");
                });

            migrationBuilder.CreateTable(
                name: "Productos",
                columns: table => new
                {
                    ID_Producto = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre_Producto = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Anio = table.Column<int>(type: "int", nullable: false),
                    Costo = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Imagen_Producto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ID_Coleccion = table.Column<int>(type: "int", nullable: false),
                    ID_Marca = table.Column<int>(type: "int", nullable: false),
                    ID_Origen = table.Column<int>(type: "int", nullable: false),
                    ID_Tipo = table.Column<int>(type: "int", nullable: false),
                    ID_Edicion = table.Column<int>(type: "int", nullable: false),
                    ID_Estado = table.Column<int>(type: "int", nullable: false),
                    ID_Num_Piezas = table.Column<int>(type: "int", nullable: false),
                    ID_Dificultad = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Productos", x => x.ID_Producto);
                    table.ForeignKey(
                        name: "FK_Productos_Catalogo_Dificultades_ID_Dificultad",
                        column: x => x.ID_Dificultad,
                        principalTable: "Catalogo_Dificultades",
                        principalColumn: "ID_Dificultad",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Productos_Catalogo_Ediciones_ID_Edicion",
                        column: x => x.ID_Edicion,
                        principalTable: "Catalogo_Ediciones",
                        principalColumn: "ID_Edicion",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Productos_Catalogo_Estados_ID_Estado",
                        column: x => x.ID_Estado,
                        principalTable: "Catalogo_Estados",
                        principalColumn: "ID_Estado",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Productos_Catalogo_Marcas_ID_Marca",
                        column: x => x.ID_Marca,
                        principalTable: "Catalogo_Marcas",
                        principalColumn: "ID_Marca",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Productos_Catalogo_NumPiezas_ID_Num_Piezas",
                        column: x => x.ID_Num_Piezas,
                        principalTable: "Catalogo_NumPiezas",
                        principalColumn: "ID_NumPiezas",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Productos_Catalogo_Origenes_ID_Origen",
                        column: x => x.ID_Origen,
                        principalTable: "Catalogo_Origenes",
                        principalColumn: "ID_Origen",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Productos_Catalogo_Tipos_ID_Tipo",
                        column: x => x.ID_Tipo,
                        principalTable: "Catalogo_Tipos",
                        principalColumn: "ID_Tipo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Productos_Colecciones_ID_Coleccion",
                        column: x => x.ID_Coleccion,
                        principalTable: "Colecciones",
                        principalColumn: "ID_Coleccion",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InvitacionesGrupos",
                columns: table => new
                {
                    ID_Invitacion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_Grupo = table.Column<int>(type: "int", nullable: false),
                    ID_Usuario_Invitado = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvitacionesGrupos", x => x.ID_Invitacion);
                    table.ForeignKey(
                        name: "FK_InvitacionesGrupos_GruposChats_ID_Grupo",
                        column: x => x.ID_Grupo,
                        principalTable: "GruposChats",
                        principalColumn: "ID_Grupo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InvitacionesGrupos_Usuarios_ID_Usuario_Invitado",
                        column: x => x.ID_Usuario_Invitado,
                        principalTable: "Usuarios",
                        principalColumn: "ID_Usuario");
                });

            migrationBuilder.CreateTable(
                name: "MensajesGrupos",
                columns: table => new
                {
                    ID_Mensaje = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_Grupo = table.Column<int>(type: "int", nullable: false),
                    ID_Usuario = table.Column<int>(type: "int", nullable: false),
                    Contenido_Texto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Fecha_Hora = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MensajesGrupos", x => x.ID_Mensaje);
                    table.ForeignKey(
                        name: "FK_MensajesGrupos_GruposChats_ID_Grupo",
                        column: x => x.ID_Grupo,
                        principalTable: "GruposChats",
                        principalColumn: "ID_Grupo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MensajesGrupos_Usuarios_ID_Usuario",
                        column: x => x.ID_Usuario,
                        principalTable: "Usuarios",
                        principalColumn: "ID_Usuario");
                });

            migrationBuilder.CreateTable(
                name: "MiembrosGrupos",
                columns: table => new
                {
                    ID_Grupo = table.Column<int>(type: "int", nullable: false),
                    ID_Usuario = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MiembrosGrupos", x => new { x.ID_Grupo, x.ID_Usuario });
                    table.ForeignKey(
                        name: "FK_MiembrosGrupos_GruposChats_ID_Grupo",
                        column: x => x.ID_Grupo,
                        principalTable: "GruposChats",
                        principalColumn: "ID_Grupo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MiembrosGrupos_Usuarios_ID_Usuario",
                        column: x => x.ID_Usuario,
                        principalTable: "Usuarios",
                        principalColumn: "ID_Usuario");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BloqueosUsuarios_ID_Bloqueado",
                table: "BloqueosUsuarios",
                column: "ID_Bloqueado");

            migrationBuilder.CreateIndex(
                name: "IX_Colecciones_ID_Usuario",
                table: "Colecciones",
                column: "ID_Usuario");

            migrationBuilder.CreateIndex(
                name: "IX_ColeccionTags_ID_Tag",
                table: "ColeccionTags",
                column: "ID_Tag");

            migrationBuilder.CreateIndex(
                name: "IX_GruposChats_ID_Creador",
                table: "GruposChats",
                column: "ID_Creador");

            migrationBuilder.CreateIndex(
                name: "IX_InvitacionesGrupos_ID_Grupo",
                table: "InvitacionesGrupos",
                column: "ID_Grupo");

            migrationBuilder.CreateIndex(
                name: "IX_InvitacionesGrupos_ID_Usuario_Invitado",
                table: "InvitacionesGrupos",
                column: "ID_Usuario_Invitado");

            migrationBuilder.CreateIndex(
                name: "IX_LikesColecciones_ID_Coleccion",
                table: "LikesColecciones",
                column: "ID_Coleccion");

            migrationBuilder.CreateIndex(
                name: "IX_MensajesGrupos_ID_Grupo",
                table: "MensajesGrupos",
                column: "ID_Grupo");

            migrationBuilder.CreateIndex(
                name: "IX_MensajesGrupos_ID_Usuario",
                table: "MensajesGrupos",
                column: "ID_Usuario");

            migrationBuilder.CreateIndex(
                name: "IX_MiembrosGrupos_ID_Usuario",
                table: "MiembrosGrupos",
                column: "ID_Usuario");

            migrationBuilder.CreateIndex(
                name: "IX_Notificaciones_ID_Usuario",
                table: "Notificaciones",
                column: "ID_Usuario");

            migrationBuilder.CreateIndex(
                name: "IX_Productos_ID_Coleccion",
                table: "Productos",
                column: "ID_Coleccion");

            migrationBuilder.CreateIndex(
                name: "IX_Productos_ID_Dificultad",
                table: "Productos",
                column: "ID_Dificultad");

            migrationBuilder.CreateIndex(
                name: "IX_Productos_ID_Edicion",
                table: "Productos",
                column: "ID_Edicion");

            migrationBuilder.CreateIndex(
                name: "IX_Productos_ID_Estado",
                table: "Productos",
                column: "ID_Estado");

            migrationBuilder.CreateIndex(
                name: "IX_Productos_ID_Marca",
                table: "Productos",
                column: "ID_Marca");

            migrationBuilder.CreateIndex(
                name: "IX_Productos_ID_Num_Piezas",
                table: "Productos",
                column: "ID_Num_Piezas");

            migrationBuilder.CreateIndex(
                name: "IX_Productos_ID_Origen",
                table: "Productos",
                column: "ID_Origen");

            migrationBuilder.CreateIndex(
                name: "IX_Productos_ID_Tipo",
                table: "Productos",
                column: "ID_Tipo");

            migrationBuilder.CreateIndex(
                name: "IX_Seguidores_ID_Seguido",
                table: "Seguidores",
                column: "ID_Seguido");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BloqueosUsuarios");

            migrationBuilder.DropTable(
                name: "ColeccionTags");

            migrationBuilder.DropTable(
                name: "InvitacionesGrupos");

            migrationBuilder.DropTable(
                name: "LikesColecciones");

            migrationBuilder.DropTable(
                name: "MensajesGrupos");

            migrationBuilder.DropTable(
                name: "MiembrosGrupos");

            migrationBuilder.DropTable(
                name: "Notificaciones");

            migrationBuilder.DropTable(
                name: "Productos");

            migrationBuilder.DropTable(
                name: "Seguidores");

            migrationBuilder.DropTable(
                name: "Tags");

            migrationBuilder.DropTable(
                name: "GruposChats");

            migrationBuilder.DropTable(
                name: "Catalogo_Dificultades");

            migrationBuilder.DropTable(
                name: "Catalogo_Ediciones");

            migrationBuilder.DropTable(
                name: "Catalogo_Estados");

            migrationBuilder.DropTable(
                name: "Catalogo_Marcas");

            migrationBuilder.DropTable(
                name: "Catalogo_NumPiezas");

            migrationBuilder.DropTable(
                name: "Catalogo_Origenes");

            migrationBuilder.DropTable(
                name: "Catalogo_Tipos");

            migrationBuilder.DropTable(
                name: "Colecciones");

            migrationBuilder.DropTable(
                name: "Usuarios");
        }
    }
}
