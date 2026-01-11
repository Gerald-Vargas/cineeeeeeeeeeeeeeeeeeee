
using Cine.Core;

namespace Cine.Persistencia.Dapper.Repos;

private PeliculaDTO MapToDTO(Pelicula p)

{
    return new PeliculaDTO (
        p.idPelicula,
        p.idProduccion,
        p.nombre,
        p.estreno,
        p.descripcion,
        p.calificacion,
        p.duracion,
        p.restrincion,
        p.recaudado != null ? new ProduccionDTO(p.Produccion.IdProduccion, p.Produccion.Nombre) : null
    );
}


/*
public class RepoPelicula : RepoBase, IRepoPelicula
{
    public RepoPelicula(IDbConnection conexion) : base(conexion) { }

    public async Task AltaAsync(Pelicula pelicula)
    {
        var parametros = new DynamicParameters();
        parametros.Add("unidPelicula", direction: ParameterDirection.Output);
        parametros.Add("unidProduccion", pelicula.IdProduccion);
        parametros.Add("unnombre", pelicula.Nombre);
        parametros.Add("unestreno", pelicula.Estreno);
        parametros.Add("unadescripcion", pelicula.Descripcion);
        parametros.Add("unacalificacion", pelicula.Calificacion);
        parametros.Add("unaduracion", pelicula.Duracion);
        parametros.Add("unarestrincion", pelicula.Restriccion);
        parametros.Add("unrecaudado", pelicula.Recaudado);

        await Conexion.ExecuteAsync("InsPelicula", parametros);

        pelicula.IdPelicula = parametros.Get<byte>("unidPelicula");
    }

    public async Task<IEnumerable<Pelicula>> TraerElementosAsync() // 
    {
        var pelicula = await Conexion.QueryAsync<Pelicula>(queryProduccion);
        return pelicula;
    }

    private static readonly string queryProduccion
    = @"Select Pelicula.idPelicula, Pelicula.idProduccion, Pelicula.nombre, Pelicula.estreno, Pelicula.descripcion, Pelicula.calificacion, Pelicula.duracion, Pelicula.restrincion, Pelicula.recaudado
        From Pelicula
        join Produccion using (idProduccion)
        ";

    public async Task<List<Pelicula>> TraerPeliProduAsync()
    {
        var pelicula = await Conexion.QueryAsync<Pelicula, Produccion, Pelicula>
        (queryProduccion,
        (pelicula, produccion) =>
        {
            pelicula.Produccion = produccion;
            return pelicula;
        },
        splitOn: "idProduccion");

        return pelicula.ToList();
    }

    private static readonly string queryActorPelicula
    = @"
        SELECT  Actor.idActor, Actor.Nombre, Actor.Apellido, Actor.fecha_nacimiento, Actor.Sexo, Actor.Nacionalidad, Actor.Rol
        FROM    Actor_Pelicula
        JOIN    Actor USING (idActor)
        JOIN    Pelicula USING (idPelicula)
        WHERE   idPelicula = @idPelicula;
        ";

    public async Task<IEnumerable<Actor>> ActoresPeliculaAsync(byte idPelicula)
    {
        var ActoresPelicula = await Conexion.QueryAsync<Actor>(queryActorPelicula, new { idPelicula = idPelicula });
        return ActoresPelicula;
    }

    public void Alta(Pelicula elemento)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Pelicula> TraerElementos()
    {
        throw new NotImplementedException();
    }
}
*/