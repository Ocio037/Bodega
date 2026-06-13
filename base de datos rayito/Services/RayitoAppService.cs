using base_de_datos_rayito.Data;
using Microsoft.EntityFrameworkCore;

namespace base_de_datos_rayito.Services;

public class RayitoAppService(IDbContextFactory<ApplicationDbContext> dbFactory)
{
    private static bool databaseReady;
    private static int? currentUserId;
    private static event Action? SharedAuthenticationStateChanged;

    public int? CurrentUserId => currentUserId;
    public bool IsAuthenticated => currentUserId is not null;
    public event Action? AuthenticationStateChanged
    {
        add => SharedAuthenticationStateChanged += value;
        remove => SharedAuthenticationStateChanged -= value;
    }

    public async Task EnsureReadyAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();

        if (!databaseReady)
        {
            await db.Database.MigrateAsync();
            await SeedCatalogsAsync(db);
            await SeedDemoDataAsync(db);
            databaseReady = true;
        }

    }

    public async Task<AuthResult> RegisterAsync(RegisterInput input)
    {
        await EnsureReadyAsync();
        await using var db = await dbFactory.CreateDbContextAsync();

        if (string.IsNullOrWhiteSpace(input.Nombre) || string.IsNullOrWhiteSpace(input.Correo) || string.IsNullOrWhiteSpace(input.Contrasenia))
        {
            return new AuthResult(false, "Completa nombre, correo y contrasena.");
        }

        var code = string.IsNullOrWhiteSpace(input.Codigo_Usuario)
            ? GenerateUserCode(input.Nombre)
            : input.Codigo_Usuario.Trim();

        var exists = await db.Usuarios.AnyAsync(u => u.Correo == input.Correo.Trim() || u.Codigo_Usuario == code);
        if (exists)
        {
            return new AuthResult(false, "Ya existe un usuario con ese correo o codigo.");
        }

        var user = new Usuario
        {
            Codigo_Usuario = code,
            Correo = input.Correo.Trim(),
            Nombre = input.Nombre.Trim(),
            Fecha_Nacimiento = input.Fecha_Nacimiento,
            Contrasenia = input.Contrasenia,
            Anios_Coleccionista = input.Anios_Coleccionista,
            Descripcion_Perfil = input.Descripcion_Perfil?.Trim() ?? string.Empty,
            Foto_Perfil = input.Foto_Perfil?.Trim() ?? string.Empty
        };

        db.Usuarios.Add(user);
        await db.SaveChangesAsync();
        SetCurrentUser(user.ID_Usuario);
        return new AuthResult(true, $"Bienvenido, {user.Nombre}.");
    }

    public async Task<AuthResult> LoginAsync(string access, string password)
    {
        await EnsureReadyAsync();
        await using var db = await dbFactory.CreateDbContextAsync();

        var key = access.Trim();
        var user = await db.Usuarios.FirstOrDefaultAsync(u =>
            (u.Correo == key || u.Codigo_Usuario == key || u.Nombre == key) &&
            u.Contrasenia == password);

        if (user is null)
        {
            return new AuthResult(false, "No encontramos una cuenta con esos datos.");
        }

        SetCurrentUser(user.ID_Usuario);
        return new AuthResult(true, $"Sesion iniciada como {user.Nombre}.");
    }

    public void Logout()
    {
        SetCurrentUser(null);
    }

    public async Task<RayitoDashboard> GetDashboardAsync()
    {
        await EnsureReadyAsync();
        await using var db = await dbFactory.CreateDbContextAsync();
        var userId = await RequireUserIdAsync(db);
        var user = await db.Usuarios.FindAsync(userId);

        var collectionCount = await db.Colecciones.CountAsync(c => c.ID_Usuario == userId);
        var productCount = await db.Productos.CountAsync(p => p.Coleccion.ID_Usuario == userId);
        var likeCount = await db.LikesColecciones.CountAsync(l => l.Coleccion.ID_Usuario == userId);
        var followerCount = await db.Seguidores.CountAsync(s => s.ID_Seguido == userId);

        var collectionRows = await db.Colecciones
            .Where(c => c.ID_Usuario == userId)
            .Select(c => new
            {
                c.ID_Coleccion,
                c.Nombre_Coleccion,
                ProductCount = db.Productos.Count(p => p.ID_Coleccion == c.ID_Coleccion),
                Likes = db.LikesColecciones.Count(l => l.ID_Coleccion == c.ID_Coleccion)
            })
            .OrderByDescending(c => c.Likes)
            .Take(5)
            .ToListAsync();
        var dashboardTagMap = await GetTagMapAsync(db, collectionRows.Select(c => c.ID_Coleccion));
        var collections = collectionRows
            .Select(c => new CollectionSummary(c.ID_Coleccion, c.Nombre_Coleccion, c.ProductCount, c.Likes, dashboardTagMap.GetValueOrDefault(c.ID_Coleccion, string.Empty)))
            .ToList();

        var products = await db.Productos
            .Where(p => p.Coleccion.ID_Usuario == userId)
            .OrderByDescending(p => p.ID_Producto)
            .Take(6)
            .Select(p => new ProductSummary(
                p.ID_Producto,
                p.Nombre_Producto,
                p.Coleccion.Nombre_Coleccion,
                p.Marca.Nombre,
                p.Estado.Nombre,
                p.Costo))
            .ToListAsync();

        var notifications = await db.Notificaciones
            .Where(n => n.ID_Usuario == userId)
            .OrderByDescending(n => n.ID_Notificacion)
            .Take(5)
            .Select(n => new NotificationSummary(n.ID_Notificacion, n.Tipo_Notificacion, n.Mensaje, n.Estado_Lectura))
            .ToListAsync();

        return new RayitoDashboard(
            user?.Nombre ?? "Usuario",
            collectionCount,
            productCount,
            likeCount,
            followerCount,
            collections,
            products,
            notifications);
    }

    public async Task<AccessPageData> GetAccessPageDataAsync()
    {
        await EnsureReadyAsync();
        await using var db = await dbFactory.CreateDbContextAsync();
        var users = await db.Usuarios
            .OrderBy(u => u.Nombre)
            .Select(u => new UserSummary(u.ID_Usuario, u.Nombre, u.Codigo_Usuario, u.Foto_Perfil, u.Anios_Coleccionista))
            .ToListAsync();

        var current = currentUserId is null ? null : users.FirstOrDefault(u => u.Id == currentUserId.Value);
        return new AccessPageData(current, users);
    }

    public async Task<ProfilePageData> GetProfileAsync()
    {
        await EnsureReadyAsync();
        await using var db = await dbFactory.CreateDbContextAsync();
        var userId = await RequireUserIdAsync(db);
        var user = await db.Usuarios.FindAsync(userId) ?? throw new InvalidOperationException("Usuario no encontrado.");

        var collections = await db.Colecciones.CountAsync(c => c.ID_Usuario == userId);
        var products = await db.Productos.CountAsync(p => p.Coleccion.ID_Usuario == userId);
        var likes = await db.LikesColecciones.CountAsync(l => l.Coleccion.ID_Usuario == userId);
        var followers = await db.Seguidores.CountAsync(s => s.ID_Seguido == userId);
        var following = await db.Seguidores.CountAsync(s => s.ID_Seguidor == userId);

        var edit = new ProfileEditInput
        {
            Nombre = user.Nombre,
            Anios_Coleccionista = user.Anios_Coleccionista,
            Descripcion_Perfil = user.Descripcion_Perfil,
            Foto_Perfil = user.Foto_Perfil
        };

        return new ProfilePageData(
            new UserSummary(user.ID_Usuario, user.Nombre, user.Codigo_Usuario, user.Foto_Perfil, user.Anios_Coleccionista),
            user.Correo,
            user.Descripcion_Perfil,
            collections,
            products,
            likes,
            followers,
            following,
            edit);
    }

    public async Task<ActionResult> UpdateProfileAsync(ProfileEditInput input)
    {
        await EnsureReadyAsync();
        await using var db = await dbFactory.CreateDbContextAsync();
        var userId = await RequireUserIdAsync(db);
        var user = await db.Usuarios.FindAsync(userId);

        if (user is null)
        {
            return ActionResult.Fail("Usuario no encontrado.");
        }

        user.Nombre = input.Nombre.Trim();
        user.Anios_Coleccionista = input.Anios_Coleccionista;
        user.Descripcion_Perfil = input.Descripcion_Perfil?.Trim() ?? string.Empty;
        user.Foto_Perfil = input.Foto_Perfil?.Trim() ?? string.Empty;

        await db.SaveChangesAsync();
        return ActionResult.Ok("Perfil actualizado.");
    }

    public async Task<CollectionsPageData> GetCollectionsAsync(int? selectedCollectionId = null)
    {
        await EnsureReadyAsync();
        await using var db = await dbFactory.CreateDbContextAsync();
        var userId = await RequireUserIdAsync(db);

        var collectionRows = await db.Colecciones
            .Where(c => c.ID_Usuario == userId)
            .OrderBy(c => c.Nombre_Coleccion)
            .Select(c => new
            {
                c.ID_Coleccion,
                c.Nombre_Coleccion,
                ProductCount = db.Productos.Count(p => p.ID_Coleccion == c.ID_Coleccion),
                Likes = db.LikesColecciones.Count(l => l.ID_Coleccion == c.ID_Coleccion)
            })
            .ToListAsync();
        var collectionsTagMap = await GetTagMapAsync(db, collectionRows.Select(c => c.ID_Coleccion));
        var collections = collectionRows
            .Select(c => new CollectionSummary(c.ID_Coleccion, c.Nombre_Coleccion, c.ProductCount, c.Likes, collectionsTagMap.GetValueOrDefault(c.ID_Coleccion, string.Empty)))
            .ToList();

        var selectedId = selectedCollectionId ?? collections.FirstOrDefault()?.Id;
        List<ProductSummary> products = selectedId is null
            ? []
            : await db.Productos
                .Where(p => p.ID_Coleccion == selectedId)
                .OrderBy(p => p.Nombre_Producto)
                .Select(p => new ProductSummary(
                    p.ID_Producto,
                    p.Nombre_Producto,
                    p.Coleccion.Nombre_Coleccion,
                    p.Marca.Nombre,
                    p.Estado.Nombre,
                    p.Costo))
                .ToListAsync();

        return new CollectionsPageData(
            collections,
            selectedId,
            products,
            await GetCatalogsAsync(db),
            new CollectionInput(),
            ProductInput.CreateDefault());
    }

    public async Task<ActionResult> CreateCollectionAsync(CollectionInput input)
    {
        await EnsureReadyAsync();
        await using var db = await dbFactory.CreateDbContextAsync();
        var userId = await RequireUserIdAsync(db);

        if (await db.Colecciones.CountAsync(c => c.ID_Usuario == userId) >= 10)
        {
            return ActionResult.Fail("Solo puedes crear hasta 10 colecciones.");
        }

        if (string.IsNullOrWhiteSpace(input.Nombre_Coleccion))
        {
            return ActionResult.Fail("Escribe un nombre para la coleccion.");
        }

        var collection = new Coleccion
        {
            ID_Usuario = userId,
            Nombre_Coleccion = input.Nombre_Coleccion.Trim(),
            Musica_Fondo_URL = input.Musica_Fondo_URL?.Trim() ?? string.Empty
        };

        db.Colecciones.Add(collection);
        await db.SaveChangesAsync();
        await SetTagsAsync(db, collection.ID_Coleccion, input.Tags);
        await db.SaveChangesAsync();

        return ActionResult.Ok("Coleccion creada.");
    }

    public async Task<ActionResult> DeleteCollectionAsync(int collectionId)
    {
        await EnsureReadyAsync();
        await using var db = await dbFactory.CreateDbContextAsync();
        var userId = await RequireUserIdAsync(db);
        var collection = await db.Colecciones.FirstOrDefaultAsync(c => c.ID_Coleccion == collectionId && c.ID_Usuario == userId);

        if (collection is null)
        {
            return ActionResult.Fail("No se encontro la coleccion.");
        }

        db.Colecciones.Remove(collection);
        await db.SaveChangesAsync();
        return ActionResult.Ok("Coleccion eliminada.");
    }

    public async Task<ActionResult> AddProductAsync(ProductInput input)
    {
        await EnsureReadyAsync();
        await using var db = await dbFactory.CreateDbContextAsync();
        var userId = await RequireUserIdAsync(db);

        var ownsCollection = await db.Colecciones.AnyAsync(c => c.ID_Coleccion == input.ID_Coleccion && c.ID_Usuario == userId);
        if (!ownsCollection)
        {
            return ActionResult.Fail("Selecciona una coleccion propia.");
        }

        if (await db.Productos.CountAsync(p => p.ID_Coleccion == input.ID_Coleccion) >= 20)
        {
            return ActionResult.Fail("La coleccion ya tiene 20 productos.");
        }

        if (string.IsNullOrWhiteSpace(input.Nombre_Producto))
        {
            return ActionResult.Fail("Escribe el nombre del producto.");
        }

        db.Productos.Add(new Producto
        {
            Nombre_Producto = input.Nombre_Producto.Trim(),
            Anio = input.Anio,
            Costo = input.Costo,
            Descripcion = input.Descripcion?.Trim() ?? string.Empty,
            Imagen_Producto = input.Imagen_Producto?.Trim() ?? string.Empty,
            ID_Coleccion = input.ID_Coleccion,
            ID_Marca = input.ID_Marca,
            ID_Origen = input.ID_Origen,
            ID_Tipo = input.ID_Tipo,
            ID_Edicion = input.ID_Edicion,
            ID_Estado = input.ID_Estado,
            ID_Num_Piezas = input.ID_Num_Piezas,
            ID_Dificultad = input.ID_Dificultad
        });

        await db.SaveChangesAsync();
        return ActionResult.Ok("Producto guardado.");
    }

    public async Task<ActionResult> DeleteProductAsync(int productId)
    {
        await EnsureReadyAsync();
        await using var db = await dbFactory.CreateDbContextAsync();
        var userId = await RequireUserIdAsync(db);
        var product = await db.Productos.FirstOrDefaultAsync(p => p.ID_Producto == productId && p.Coleccion.ID_Usuario == userId);

        if (product is null)
        {
            return ActionResult.Fail("No se encontro el producto.");
        }

        db.Productos.Remove(product);
        await db.SaveChangesAsync();
        return ActionResult.Ok("Producto eliminado.");
    }

    public async Task<SearchPageData> SearchAsync(string query)
    {
        await EnsureReadyAsync();
        await using var db = await dbFactory.CreateDbContextAsync();
        var userId = await RequireUserIdAsync(db);
        var normalized = (query ?? string.Empty).Trim().TrimStart('#').ToLower();

        var collectionsQuery = db.Colecciones.AsQueryable();
        if (!string.IsNullOrWhiteSpace(normalized))
        {
            collectionsQuery = collectionsQuery.Where(c =>
                c.Nombre_Coleccion.ToLower().Contains(normalized) ||
                c.Creador.Nombre.ToLower().Contains(normalized) ||
                db.ColeccionTags.Any(ct => ct.ID_Coleccion == c.ID_Coleccion && ct.Tag.Palabra_Clave.ToLower().Contains(normalized)));
        }

        var collectionRows = await collectionsQuery
            .OrderBy(c => c.Nombre_Coleccion)
            .Take(30)
            .Select(c => new
            {
                c.ID_Coleccion,
                c.Nombre_Coleccion,
                Owner = c.Creador.Nombre,
                IsOwn = c.ID_Usuario == userId,
                ProductCount = db.Productos.Count(p => p.ID_Coleccion == c.ID_Coleccion),
                Likes = db.LikesColecciones.Count(l => l.ID_Coleccion == c.ID_Coleccion),
                LikedByMe = db.LikesColecciones.Any(l => l.ID_Coleccion == c.ID_Coleccion && l.ID_Usuario == userId)
            })
            .ToListAsync();
        var searchTagMap = await GetTagMapAsync(db, collectionRows.Select(c => c.ID_Coleccion));
        var collections = collectionRows
            .Select(c => new SearchCollectionResult(c.ID_Coleccion, c.Nombre_Coleccion, c.Owner, c.IsOwn, c.ProductCount, c.Likes, c.LikedByMe, searchTagMap.GetValueOrDefault(c.ID_Coleccion, string.Empty)))
            .ToList();

        var users = await db.Usuarios
            .Where(u => u.ID_Usuario != userId && (string.IsNullOrWhiteSpace(normalized) ||
                u.Nombre.ToLower().Contains(normalized) ||
                u.Codigo_Usuario.ToLower().Contains(normalized)))
            .OrderBy(u => u.Nombre)
            .Take(20)
            .Select(u => new UserConnectionResult(
                u.ID_Usuario,
                u.Nombre,
                u.Codigo_Usuario,
                db.Seguidores.Any(s => s.ID_Seguidor == userId && s.ID_Seguido == u.ID_Usuario),
                db.BloqueosUsuarios.Any(b => b.ID_Bloqueador == userId && b.ID_Bloqueado == u.ID_Usuario)))
            .ToListAsync();

        return new SearchPageData(query ?? string.Empty, collections, users);
    }

    public async Task<ActionResult> ToggleLikeAsync(int collectionId)
    {
        await EnsureReadyAsync();
        await using var db = await dbFactory.CreateDbContextAsync();
        var userId = await RequireUserIdAsync(db);
        var collection = await db.Colecciones.Include(c => c.Creador).FirstOrDefaultAsync(c => c.ID_Coleccion == collectionId);

        if (collection is null)
        {
            return ActionResult.Fail("No se encontro la coleccion.");
        }

        if (collection.ID_Usuario == userId)
        {
            return ActionResult.Fail("No puedes dar like a tu propia coleccion.");
        }

        var like = await db.LikesColecciones.FindAsync(userId, collectionId);
        if (like is null)
        {
            db.LikesColecciones.Add(new LikeColeccion { ID_Usuario = userId, ID_Coleccion = collectionId });
            await AddNotificationAsync(db, collection.ID_Usuario, "Like", $"Recibiste un like en {collection.Nombre_Coleccion}.");
            await db.SaveChangesAsync();
            return ActionResult.Ok("Like agregado.");
        }

        db.LikesColecciones.Remove(like);
        await db.SaveChangesAsync();
        return ActionResult.Ok("Like retirado.");
    }

    public async Task<ActionResult> ToggleFollowAsync(int userToFollowId)
    {
        await EnsureReadyAsync();
        await using var db = await dbFactory.CreateDbContextAsync();
        var userId = await RequireUserIdAsync(db);

        if (userId == userToFollowId)
        {
            return ActionResult.Fail("No puedes seguirte a ti mismo.");
        }

        var blocked = await db.BloqueosUsuarios.AnyAsync(b => b.ID_Bloqueador == userId && b.ID_Bloqueado == userToFollowId);
        if (blocked)
        {
            return ActionResult.Fail("Desbloquea al usuario antes de seguirlo.");
        }

        var follow = await db.Seguidores.FindAsync(userId, userToFollowId);
        if (follow is null)
        {
            db.Seguidores.Add(new SeguidorUsuario { ID_Seguidor = userId, ID_Seguido = userToFollowId });
            await AddNotificationAsync(db, userToFollowId, "Seguidor", "Tienes un nuevo seguidor.");
            await db.SaveChangesAsync();
            return ActionResult.Ok("Ahora sigues a este usuario.");
        }

        db.Seguidores.Remove(follow);
        await AddNotificationAsync(db, userToFollowId, "Seguidor", "Un usuario dejo de seguirte.");
        await db.SaveChangesAsync();
        return ActionResult.Ok("Dejaste de seguir al usuario.");
    }

    public async Task<ActionResult> ToggleBlockAsync(int blockedUserId)
    {
        await EnsureReadyAsync();
        await using var db = await dbFactory.CreateDbContextAsync();
        var userId = await RequireUserIdAsync(db);

        if (userId == blockedUserId)
        {
            return ActionResult.Fail("No puedes bloquearte a ti mismo.");
        }

        var block = await db.BloqueosUsuarios.FindAsync(userId, blockedUserId);
        if (block is null)
        {
            var follows = await db.Seguidores
                .Where(s => (s.ID_Seguidor == userId && s.ID_Seguido == blockedUserId) || (s.ID_Seguidor == blockedUserId && s.ID_Seguido == userId))
                .ToListAsync();
            db.Seguidores.RemoveRange(follows);
            db.BloqueosUsuarios.Add(new BloqueoUsuario { ID_Bloqueador = userId, ID_Bloqueado = blockedUserId });
            await db.SaveChangesAsync();
            return ActionResult.Ok("Usuario bloqueado.");
        }

        db.BloqueosUsuarios.Remove(block);
        await db.SaveChangesAsync();
        return ActionResult.Ok("Usuario desbloqueado.");
    }

    public async Task<SocialPageData> GetSocialAsync()
    {
        await EnsureReadyAsync();
        await using var db = await dbFactory.CreateDbContextAsync();
        var userId = await RequireUserIdAsync(db);

        var groups = await db.GruposChats
            .Where(g => g.ID_Creador == userId || db.MiembrosGrupos.Any(m => m.ID_Grupo == g.ID_Grupo && m.ID_Usuario == userId))
            .OrderBy(g => g.Nombre_Grupo)
            .Select(g => new GroupSummary(
                g.ID_Grupo,
                g.Nombre_Grupo,
                g.ID_Creador == userId,
                db.MiembrosGrupos.Count(m => m.ID_Grupo == g.ID_Grupo),
                db.MensajesGrupos.Count(m => m.ID_Grupo == g.ID_Grupo)))
            .ToListAsync();

        var invitations = await db.InvitacionesGrupos
            .Where(i => i.ID_Usuario_Invitado == userId)
            .OrderByDescending(i => i.ID_Invitacion)
            .Select(i => new InvitationSummary(i.ID_Invitacion, i.Grupo.Nombre_Grupo, i.Estado))
            .ToListAsync();

        var users = await db.Usuarios
            .Where(u => u.ID_Usuario != userId)
            .OrderBy(u => u.Nombre)
            .Select(u => new UserSummary(u.ID_Usuario, u.Nombre, u.Codigo_Usuario, u.Foto_Perfil, u.Anios_Coleccionista))
            .ToListAsync();

        var selectedGroupId = groups.FirstOrDefault()?.Id;
        List<MessageSummary> messages = selectedGroupId is null
            ? []
            : await GetGroupMessagesAsync(db, selectedGroupId.Value);

        return new SocialPageData(groups, invitations, users, selectedGroupId, messages, new GroupInput(), new InviteInput(), new MessageInput());
    }

    public async Task<List<MessageSummary>> GetGroupMessagesAsync(int groupId)
    {
        await EnsureReadyAsync();
        await using var db = await dbFactory.CreateDbContextAsync();
        return await GetGroupMessagesAsync(db, groupId);
    }

    public async Task<ActionResult> CreateGroupAsync(GroupInput input)
    {
        await EnsureReadyAsync();
        await using var db = await dbFactory.CreateDbContextAsync();
        var userId = await RequireUserIdAsync(db);

        if (await db.GruposChats.CountAsync(g => g.ID_Creador == userId) >= 3)
        {
            return ActionResult.Fail("Solo puedes crear hasta 3 grupos.");
        }

        if (string.IsNullOrWhiteSpace(input.Nombre_Grupo))
        {
            return ActionResult.Fail("Escribe el nombre del grupo.");
        }

        var group = new GrupoChat
        {
            ID_Creador = userId,
            Nombre_Grupo = input.Nombre_Grupo.Trim(),
            Foto_Grupo = input.Foto_Grupo?.Trim() ?? string.Empty
        };

        db.GruposChats.Add(group);
        await db.SaveChangesAsync();
        db.MiembrosGrupos.Add(new MiembroGrupo { ID_Grupo = group.ID_Grupo, ID_Usuario = userId });
        await db.SaveChangesAsync();
        return ActionResult.Ok("Grupo creado.");
    }

    public async Task<ActionResult> InviteToGroupAsync(InviteInput input)
    {
        await EnsureReadyAsync();
        await using var db = await dbFactory.CreateDbContextAsync();
        var userId = await RequireUserIdAsync(db);

        var group = await db.GruposChats.FirstOrDefaultAsync(g => g.ID_Grupo == input.ID_Grupo && g.ID_Creador == userId);
        if (group is null)
        {
            return ActionResult.Fail("Solo el administrador puede invitar.");
        }

        var members = await db.MiembrosGrupos.CountAsync(m => m.ID_Grupo == input.ID_Grupo);
        if (members >= 8)
        {
            return ActionResult.Fail("El grupo ya tiene 8 integrantes.");
        }

        var exists = await db.InvitacionesGrupos.AnyAsync(i => i.ID_Grupo == input.ID_Grupo && i.ID_Usuario_Invitado == input.ID_Usuario_Invitado && i.Estado == "Pendiente");
        if (exists)
        {
            return ActionResult.Fail("Ya hay una invitacion pendiente.");
        }

        db.InvitacionesGrupos.Add(new InvitacionGrupo
        {
            ID_Grupo = input.ID_Grupo,
            ID_Usuario_Invitado = input.ID_Usuario_Invitado,
            Estado = "Pendiente"
        });

        await AddNotificationAsync(db, input.ID_Usuario_Invitado, "Invitacion", $"Te invitaron al grupo {group.Nombre_Grupo}.");
        await db.SaveChangesAsync();
        return ActionResult.Ok("Invitacion enviada.");
    }

    public async Task<ActionResult> ResolveInvitationAsync(int invitationId, bool accept)
    {
        await EnsureReadyAsync();
        await using var db = await dbFactory.CreateDbContextAsync();
        var userId = await RequireUserIdAsync(db);
        var invitation = await db.InvitacionesGrupos.Include(i => i.Grupo).FirstOrDefaultAsync(i => i.ID_Invitacion == invitationId && i.ID_Usuario_Invitado == userId);

        if (invitation is null)
        {
            return ActionResult.Fail("No se encontro la invitacion.");
        }

        if (!accept)
        {
            invitation.Estado = "Rechazado";
            await db.SaveChangesAsync();
            return ActionResult.Ok("Invitacion rechazada.");
        }

        if (await db.MiembrosGrupos.CountAsync(m => m.ID_Usuario == userId) >= 5)
        {
            return ActionResult.Fail("Ya estas unido a 5 grupos.");
        }

        if (await db.MiembrosGrupos.CountAsync(m => m.ID_Grupo == invitation.ID_Grupo) >= 8)
        {
            return ActionResult.Fail("El grupo ya esta lleno.");
        }

        var alreadyMember = await db.MiembrosGrupos.AnyAsync(m => m.ID_Grupo == invitation.ID_Grupo && m.ID_Usuario == userId);
        if (!alreadyMember)
        {
            db.MiembrosGrupos.Add(new MiembroGrupo { ID_Grupo = invitation.ID_Grupo, ID_Usuario = userId });
        }

        invitation.Estado = "Aceptado";
        await db.SaveChangesAsync();
        return ActionResult.Ok($"Te uniste a {invitation.Grupo.Nombre_Grupo}.");
    }

    public async Task<ActionResult> SendMessageAsync(MessageInput input)
    {
        await EnsureReadyAsync();
        await using var db = await dbFactory.CreateDbContextAsync();
        var userId = await RequireUserIdAsync(db);

        if (string.IsNullOrWhiteSpace(input.Contenido_Texto))
        {
            return ActionResult.Fail("Escribe un mensaje.");
        }

        var member = await db.MiembrosGrupos.AnyAsync(m => m.ID_Grupo == input.ID_Grupo && m.ID_Usuario == userId);
        if (!member)
        {
            return ActionResult.Fail("Solo los miembros pueden enviar mensajes.");
        }

        db.MensajesGrupos.Add(new MensajeGrupo
        {
            ID_Grupo = input.ID_Grupo,
            ID_Usuario = userId,
            Contenido_Texto = input.Contenido_Texto.Trim(),
            Fecha_Hora = DateTime.Now
        });

        var group = await db.GruposChats.FindAsync(input.ID_Grupo);
        if (group is not null && group.ID_Creador != userId)
        {
            await AddNotificationAsync(db, group.ID_Creador, "Mensaje", $"Nuevo mensaje en {group.Nombre_Grupo}.");
        }

        await db.SaveChangesAsync();
        return ActionResult.Ok("Mensaje enviado.");
    }

    public async Task<NotificationsPageData> GetNotificationsAsync()
    {
        await EnsureReadyAsync();
        await using var db = await dbFactory.CreateDbContextAsync();
        var userId = await RequireUserIdAsync(db);
        var notifications = await db.Notificaciones
            .Where(n => n.ID_Usuario == userId)
            .OrderByDescending(n => n.ID_Notificacion)
            .Select(n => new NotificationSummary(n.ID_Notificacion, n.Tipo_Notificacion, n.Mensaje, n.Estado_Lectura))
            .ToListAsync();

        return new NotificationsPageData(notifications);
    }

    public async Task<ActionResult> MarkNotificationReadAsync(int notificationId)
    {
        await EnsureReadyAsync();
        await using var db = await dbFactory.CreateDbContextAsync();
        var userId = await RequireUserIdAsync(db);
        var notification = await db.Notificaciones.FirstOrDefaultAsync(n => n.ID_Notificacion == notificationId && n.ID_Usuario == userId);
        if (notification is null)
        {
            return ActionResult.Fail("No se encontro la notificacion.");
        }

        notification.Estado_Lectura = true;
        await db.SaveChangesAsync();
        return ActionResult.Ok("Notificacion marcada como leida.");
    }

    private static async Task<List<MessageSummary>> GetGroupMessagesAsync(ApplicationDbContext db, int groupId)
    {
        return await db.MensajesGrupos
            .Where(m => m.ID_Grupo == groupId)
            .OrderBy(m => m.Fecha_Hora)
            .Select(m => new MessageSummary(m.ID_Mensaje, m.Remitente.Nombre, m.Contenido_Texto, m.Fecha_Hora))
            .ToListAsync();
    }

    private static async Task<CatalogOptions> GetCatalogsAsync(ApplicationDbContext db)
    {
        return new CatalogOptions(
            await db.Catalogo_Marcas.OrderBy(c => c.Nombre).Select(c => new CatalogItem(c.ID_Marca, c.Nombre)).ToListAsync(),
            await db.Catalogo_Origenes.OrderBy(c => c.Nombre).Select(c => new CatalogItem(c.ID_Origen, c.Nombre)).ToListAsync(),
            await db.Catalogo_Tipos.OrderBy(c => c.Nombre).Select(c => new CatalogItem(c.ID_Tipo, c.Nombre)).ToListAsync(),
            await db.Catalogo_Ediciones.OrderBy(c => c.Nombre).Select(c => new CatalogItem(c.ID_Edicion, c.Nombre)).ToListAsync(),
            await db.Catalogo_Estados.OrderBy(c => c.Nombre).Select(c => new CatalogItem(c.ID_Estado, c.Nombre)).ToListAsync(),
            await db.Catalogo_NumPiezas.OrderBy(c => c.ID_NumPiezas).Select(c => new CatalogItem(c.ID_NumPiezas, c.Nombre)).ToListAsync(),
            await db.Catalogo_Dificultades.OrderBy(c => c.ID_Dificultad).Select(c => new CatalogItem(c.ID_Dificultad, c.Nombre)).ToListAsync());
    }

    private static async Task<Dictionary<int, string>> GetTagMapAsync(ApplicationDbContext db, IEnumerable<int> collectionIds)
    {
        var ids = collectionIds.Distinct().ToList();
        if (ids.Count == 0)
        {
            return [];
        }

        var rows = await db.ColeccionTags
            .Where(ct => ids.Contains(ct.ID_Coleccion))
            .Select(ct => new { ct.ID_Coleccion, ct.Tag.Palabra_Clave })
            .ToListAsync();

        return rows
            .GroupBy(row => row.ID_Coleccion)
            .ToDictionary(
                group => group.Key,
                group => string.Join(", ", group.Select(row => "#" + row.Palabra_Clave).OrderBy(tag => tag)));
    }

    private Task<int> RequireUserIdAsync(ApplicationDbContext db)
    {
        _ = db;

        if (currentUserId is not null)
        {
            return Task.FromResult(currentUserId.Value);
        }

        throw new InvalidOperationException("Registra o inicia sesion para usar Rayito.");
    }

    private void SetCurrentUser(int? userId)
    {
        if (currentUserId == userId)
        {
            return;
        }

        currentUserId = userId;
        SharedAuthenticationStateChanged?.Invoke();
    }

    private static async Task AddNotificationAsync(ApplicationDbContext db, int userId, string type, string message)
    {
        db.Notificaciones.Add(new Notificacion
        {
            ID_Usuario = userId,
            Tipo_Notificacion = type,
            Mensaje = message,
            Estado_Lectura = false
        });

        await Task.CompletedTask;
    }

    private static async Task SetTagsAsync(ApplicationDbContext db, int collectionId, string? rawTags)
    {
        if (string.IsNullOrWhiteSpace(rawTags))
        {
            return;
        }

        var tags = rawTags
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(t => t.Trim().TrimStart('#').ToLower())
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Distinct()
            .Take(8)
            .ToList();

        foreach (var tagText in tags)
        {
            var tag = await db.Tags.FirstOrDefaultAsync(t => t.Palabra_Clave == tagText);
            if (tag is null)
            {
                tag = new Tag { Palabra_Clave = tagText };
                db.Tags.Add(tag);
                await db.SaveChangesAsync();
            }

            var exists = await db.ColeccionTags.AnyAsync(ct => ct.ID_Coleccion == collectionId && ct.ID_Tag == tag.ID_Tag);
            if (!exists)
            {
                db.ColeccionTags.Add(new ColeccionTag { ID_Coleccion = collectionId, ID_Tag = tag.ID_Tag });
            }
        }
    }

    private static async Task SeedCatalogsAsync(ApplicationDbContext db)
    {
        if (!await db.Catalogo_Marcas.AnyAsync())
        {
            db.Catalogo_Marcas.AddRange(
                new CatalogoMarca { Nombre = "Mattel" },
                new CatalogoMarca { Nombre = "Bandai" },
                new CatalogoMarca { Nombre = "Sanrio" },
                new CatalogoMarca { Nombre = "Hasbro" },
                new CatalogoMarca { Nombre = "Funko" });
        }

        if (!await db.Catalogo_Origenes.AnyAsync())
        {
            db.Catalogo_Origenes.AddRange(
                new CatalogoOrigen { Nombre = "Mexico" },
                new CatalogoOrigen { Nombre = "Japon" },
                new CatalogoOrigen { Nombre = "Estados Unidos" },
                new CatalogoOrigen { Nombre = "China" },
                new CatalogoOrigen { Nombre = "Europa" });
        }

        if (!await db.Catalogo_Tipos.AnyAsync())
        {
            db.Catalogo_Tipos.AddRange(
                new CatalogoTipo { Nombre = "Figura" },
                new CatalogoTipo { Nombre = "Auto" },
                new CatalogoTipo { Nombre = "Peluche" },
                new CatalogoTipo { Nombre = "Set" },
                new CatalogoTipo { Nombre = "Carta" });
        }

        if (!await db.Catalogo_Ediciones.AnyAsync())
        {
            db.Catalogo_Ediciones.AddRange(
                new CatalogoEdicion { Nombre = "Normal" },
                new CatalogoEdicion { Nombre = "Especial" },
                new CatalogoEdicion { Nombre = "Limitada" },
                new CatalogoEdicion { Nombre = "Aniversario" });
        }

        if (!await db.Catalogo_Estados.AnyAsync())
        {
            db.Catalogo_Estados.AddRange(
                new CatalogoEstado { Nombre = "Nuevo" },
                new CatalogoEstado { Nombre = "Sellado" },
                new CatalogoEstado { Nombre = "Excelente" },
                new CatalogoEstado { Nombre = "Bueno" },
                new CatalogoEstado { Nombre = "Restauracion" });
        }

        if (!await db.Catalogo_NumPiezas.AnyAsync())
        {
            db.Catalogo_NumPiezas.AddRange(
                new CatalogoNumPiezas { Nombre = "1 pieza" },
                new CatalogoNumPiezas { Nombre = "2-5 piezas" },
                new CatalogoNumPiezas { Nombre = "6-10 piezas" },
                new CatalogoNumPiezas { Nombre = "11+ piezas" });
        }

        if (!await db.Catalogo_Dificultades.AnyAsync())
        {
            for (var i = 0; i <= 10; i++)
            {
                db.Catalogo_Dificultades.Add(new CatalogoDificultad { Nombre = i.ToString() });
            }
        }

        await db.SaveChangesAsync();
    }

    private static async Task SeedDemoDataAsync(ApplicationDbContext db)
    {
        if (await db.Usuarios.AnyAsync())
        {
            return;
        }

        var rayito = new Usuario
        {
            Codigo_Usuario = "RAYITO01",
            Correo = "rayito@demo.com",
            Nombre = "Rayito Demo",
            Fecha_Nacimiento = new DateTime(2002, 6, 10),
            Contrasenia = "1234",
            Anios_Coleccionista = 6,
            Descripcion_Perfil = "Coleccionista de figuras, autos y sets especiales.",
            Foto_Perfil = string.Empty
        };

        var mara = new Usuario
        {
            Codigo_Usuario = "MARA77",
            Correo = "mara@demo.com",
            Nombre = "Mara Colecciona",
            Fecha_Nacimiento = new DateTime(2001, 3, 22),
            Contrasenia = "1234",
            Anios_Coleccionista = 4,
            Descripcion_Perfil = "Fan de peluches y ediciones de temporada.",
            Foto_Perfil = string.Empty
        };

        var luis = new Usuario
        {
            Codigo_Usuario = "LUISMX",
            Correo = "luis@demo.com",
            Nombre = "Luis Garage",
            Fecha_Nacimiento = new DateTime(1999, 11, 7),
            Contrasenia = "1234",
            Anios_Coleccionista = 8,
            Descripcion_Perfil = "Busco autos escala y variantes raras.",
            Foto_Perfil = string.Empty
        };

        db.Usuarios.AddRange(rayito, mara, luis);
        await db.SaveChangesAsync();

        var marca = await db.Catalogo_Marcas.OrderBy(c => c.ID_Marca).FirstAsync();
        var origen = await db.Catalogo_Origenes.OrderBy(c => c.ID_Origen).FirstAsync();
        var tipo = await db.Catalogo_Tipos.OrderBy(c => c.ID_Tipo).FirstAsync();
        var edicion = await db.Catalogo_Ediciones.OrderBy(c => c.ID_Edicion).FirstAsync();
        var estado = await db.Catalogo_Estados.OrderBy(c => c.ID_Estado).FirstAsync();
        var piezas = await db.Catalogo_NumPiezas.OrderBy(c => c.ID_NumPiezas).FirstAsync();
        var dificultad = await db.Catalogo_Dificultades.OrderBy(c => c.ID_Dificultad).FirstAsync();

        var anime = new Coleccion { ID_Usuario = rayito.ID_Usuario, Nombre_Coleccion = "Figuras de anime", Musica_Fondo_URL = "lofi-anime.mp3" };
        var autos = new Coleccion { ID_Usuario = luis.ID_Usuario, Nombre_Coleccion = "Hot Wheels raros", Musica_Fondo_URL = "garage-night.mp3" };
        var peluches = new Coleccion { ID_Usuario = mara.ID_Usuario, Nombre_Coleccion = "Peluches edicion especial", Musica_Fondo_URL = "kawaii-room.mp3" };
        db.Colecciones.AddRange(anime, autos, peluches);
        await db.SaveChangesAsync();

        db.Productos.AddRange(
            new Producto
            {
                ID_Coleccion = anime.ID_Coleccion,
                Nombre_Producto = "Mazinger Z classic",
                Anio = 1998,
                Costo = 1250,
                Descripcion = "Figura articulada con caja original.",
                Imagen_Producto = string.Empty,
                ID_Marca = marca.ID_Marca,
                ID_Origen = origen.ID_Origen,
                ID_Tipo = tipo.ID_Tipo,
                ID_Edicion = edicion.ID_Edicion,
                ID_Estado = estado.ID_Estado,
                ID_Num_Piezas = piezas.ID_NumPiezas,
                ID_Dificultad = dificultad.ID_Dificultad
            },
            new Producto
            {
                ID_Coleccion = autos.ID_Coleccion,
                Nombre_Producto = "Twin Mill spectraflame",
                Anio = 2005,
                Costo = 480,
                Descripcion = "Variacion de color dificil de encontrar.",
                Imagen_Producto = string.Empty,
                ID_Marca = marca.ID_Marca,
                ID_Origen = origen.ID_Origen,
                ID_Tipo = tipo.ID_Tipo,
                ID_Edicion = edicion.ID_Edicion,
                ID_Estado = estado.ID_Estado,
                ID_Num_Piezas = piezas.ID_NumPiezas,
                ID_Dificultad = dificultad.ID_Dificultad
            });

        db.Tags.AddRange(new Tag { Palabra_Clave = "figuras" }, new Tag { Palabra_Clave = "autos" }, new Tag { Palabra_Clave = "peluches" });
        await db.SaveChangesAsync();

        var tags = await db.Tags.ToListAsync();
        db.ColeccionTags.AddRange(
            new ColeccionTag { ID_Coleccion = anime.ID_Coleccion, ID_Tag = tags.First(t => t.Palabra_Clave == "figuras").ID_Tag },
            new ColeccionTag { ID_Coleccion = autos.ID_Coleccion, ID_Tag = tags.First(t => t.Palabra_Clave == "autos").ID_Tag },
            new ColeccionTag { ID_Coleccion = peluches.ID_Coleccion, ID_Tag = tags.First(t => t.Palabra_Clave == "peluches").ID_Tag });

        db.Seguidores.AddRange(
            new SeguidorUsuario { ID_Seguidor = mara.ID_Usuario, ID_Seguido = rayito.ID_Usuario },
            new SeguidorUsuario { ID_Seguidor = luis.ID_Usuario, ID_Seguido = rayito.ID_Usuario });

        db.LikesColecciones.AddRange(
            new LikeColeccion { ID_Usuario = mara.ID_Usuario, ID_Coleccion = anime.ID_Coleccion },
            new LikeColeccion { ID_Usuario = rayito.ID_Usuario, ID_Coleccion = autos.ID_Coleccion });

        var group = new GrupoChat { ID_Creador = rayito.ID_Usuario, Nombre_Grupo = "Coleccionistas de Figuras", Foto_Grupo = string.Empty };
        db.GruposChats.Add(group);
        await db.SaveChangesAsync();

        db.MiembrosGrupos.AddRange(
            new MiembroGrupo { ID_Grupo = group.ID_Grupo, ID_Usuario = rayito.ID_Usuario },
            new MiembroGrupo { ID_Grupo = group.ID_Grupo, ID_Usuario = mara.ID_Usuario });

        db.MensajesGrupos.AddRange(
            new MensajeGrupo { ID_Grupo = group.ID_Grupo, ID_Usuario = rayito.ID_Usuario, Contenido_Texto = "Bienvenidos al grupo.", Fecha_Hora = DateTime.Now.AddMinutes(-30) },
            new MensajeGrupo { ID_Grupo = group.ID_Grupo, ID_Usuario = mara.ID_Usuario, Contenido_Texto = "Tengo una figura nueva para mostrar.", Fecha_Hora = DateTime.Now.AddMinutes(-12) });

        db.Notificaciones.AddRange(
            new Notificacion { ID_Usuario = rayito.ID_Usuario, Tipo_Notificacion = "Like", Mensaje = "Mara dio like a Figuras de anime.", Estado_Lectura = false },
            new Notificacion { ID_Usuario = rayito.ID_Usuario, Tipo_Notificacion = "Seguidor", Mensaje = "Luis empezo a seguirte.", Estado_Lectura = false });

        await db.SaveChangesAsync();
    }

    private static string GenerateUserCode(string name)
    {
        var clean = new string(name.Where(char.IsLetterOrDigit).Take(6).ToArray()).ToUpperInvariant();
        return $"{(string.IsNullOrWhiteSpace(clean) ? "USER" : clean)}{Random.Shared.Next(100, 999)}";
    }
}

public record ActionResult(bool Success, string Message)
{
    public static ActionResult Ok(string message) => new(true, message);
    public static ActionResult Fail(string message) => new(false, message);
}

public record AuthResult(bool Success, string Message);

public class RegisterInput
{
    public string Codigo_Usuario { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public DateTime Fecha_Nacimiento { get; set; } = DateTime.Today.AddYears(-18);
    public string Contrasenia { get; set; } = string.Empty;
    public int Anios_Coleccionista { get; set; }
    public string Descripcion_Perfil { get; set; } = string.Empty;
    public string Foto_Perfil { get; set; } = string.Empty;
}

public class ProfileEditInput
{
    public string Nombre { get; set; } = string.Empty;
    public int Anios_Coleccionista { get; set; }
    public string Descripcion_Perfil { get; set; } = string.Empty;
    public string Foto_Perfil { get; set; } = string.Empty;
}

public class CollectionInput
{
    public string Nombre_Coleccion { get; set; } = string.Empty;
    public string Musica_Fondo_URL { get; set; } = string.Empty;
    public string Tags { get; set; } = string.Empty;
}

public class ProductInput
{
    public int ID_Coleccion { get; set; }
    public string Nombre_Producto { get; set; } = string.Empty;
    public int Anio { get; set; } = DateTime.Today.Year;
    public decimal? Costo { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public string Imagen_Producto { get; set; } = string.Empty;
    public int ID_Marca { get; set; }
    public int ID_Origen { get; set; }
    public int ID_Tipo { get; set; }
    public int ID_Edicion { get; set; }
    public int ID_Estado { get; set; }
    public int ID_Num_Piezas { get; set; }
    public int ID_Dificultad { get; set; }

    public static ProductInput CreateDefault() => new();
}

public class GroupInput
{
    public string Nombre_Grupo { get; set; } = string.Empty;
    public string Foto_Grupo { get; set; } = string.Empty;
}

public class InviteInput
{
    public int ID_Grupo { get; set; }
    public int ID_Usuario_Invitado { get; set; }
}

public class MessageInput
{
    public int ID_Grupo { get; set; }
    public string Contenido_Texto { get; set; } = string.Empty;
}

public record RayitoDashboard(
    string UserName,
    int Collections,
    int Products,
    int Likes,
    int Followers,
    List<CollectionSummary> CollectionSummaries,
    List<ProductSummary> ProductSummaries,
    List<NotificationSummary> Notifications);

public record AccessPageData(UserSummary? CurrentUser, List<UserSummary> Users);
public record ProfilePageData(UserSummary User, string Email, string Description, int Collections, int Products, int Likes, int Followers, int Following, ProfileEditInput Edit);
public record CollectionsPageData(List<CollectionSummary> Collections, int? SelectedCollectionId, List<ProductSummary> Products, CatalogOptions Catalogs, CollectionInput NewCollection, ProductInput NewProduct);
public record SearchPageData(string Query, List<SearchCollectionResult> Collections, List<UserConnectionResult> Users);
public record SocialPageData(List<GroupSummary> Groups, List<InvitationSummary> Invitations, List<UserSummary> Users, int? SelectedGroupId, List<MessageSummary> Messages, GroupInput NewGroup, InviteInput Invite, MessageInput Message);
public record NotificationsPageData(List<NotificationSummary> Notifications);

public record UserSummary(int Id, string Name, string Code, string Photo, int Years);
public record CollectionSummary(int Id, string Name, int ProductCount, int Likes, string Tags);
public record ProductSummary(int Id, string Name, string CollectionName, string Brand, string State, decimal? Cost);
public record NotificationSummary(int Id, string Type, string Message, bool IsRead);
public record SearchCollectionResult(int Id, string Name, string Owner, bool IsOwn, int ProductCount, int Likes, bool LikedByMe, string Tags);
public record UserConnectionResult(int Id, string Name, string Code, bool IsFollowing, bool IsBlocked);
public record GroupSummary(int Id, string Name, bool IsOwner, int Members, int Messages);
public record InvitationSummary(int Id, string GroupName, string State);
public record MessageSummary(int Id, string Sender, string Text, DateTime SentAt);
public record CatalogItem(int Id, string Name);
public record CatalogOptions(
    List<CatalogItem> Marcas,
    List<CatalogItem> Origenes,
    List<CatalogItem> Tipos,
    List<CatalogItem> Ediciones,
    List<CatalogItem> Estados,
    List<CatalogItem> NumPiezas,
    List<CatalogItem> Dificultades);
