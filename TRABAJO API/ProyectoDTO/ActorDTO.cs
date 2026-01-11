using Dapper;
using System.Data;

namespace Cine.Persistencia.Dapper.Repos;

public class RepoActor : RepoBase
{
    public RepoActor(IDbConnection conexion) : base(conexion) { }

    public async Task AltaAsync(ActorDTO actorDto)
    {
        var parametros = new DynamicParameters();
        parametros.Add("xidActor", dbType: DbType.Byte, direction: ParameterDirection.Output);
        parametros.Add("xNombre", actorDto.Nombre);
        parametros.Add("xApellido", actorDto.Apellido);
        parametros.Add("xfecha_nacimiento", actorDto.FNacimiento);
        parametros.Add("xsexo", actorDto.Sexo);
        parametros.Add("xnacionalidad", actorDto.Nacionalidad);
        parametros.Add("xrol", actorDto.Rol);

        await Conexion.ExecuteAsync("InsActor", parametros);

        var idGenerado = parametros.Get<byte>("xidActor");
        // Si querés reflejar el id generado, deberías devolver el ActorDTO actualizado

        
    }

    public IEnumerable<ActorDTO> TraerElementos()
    {
        var query = @"SELECT * FROM Actor";
        var actores = Conexion.Query<Actor>(query);
        return actores.Select(a => MapToDTO(a));
    }

    public async Task<IEnumerable<ActorDTO>> TraerElementosAsync()
    {
        var query = @"SELECT * FROM Actor";
        var actores = await Conexion.QueryAsync<Actor>(query);
        return actores.Select(a => MapToDTO(a));
    }

    private ActorDTO MapToDTO(Actor a)
    {
        return new ActorDTO(
            a.IdActor,
            a.Nombre,
            a.Apellido,
            a.FNacimiento,
            a.Sexo,
            a.Nacionalidad,
            a.Rol
        );
    }

    public record ActorDTO(
    byte IdActor,
    string Nombre,
    string Apellido,
    DateTime FNacimiento,
    string Sexo,
    string Nacionalidad,
    string Rol
);
}
