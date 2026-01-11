
public record SagaDTO(
    byte IdSaga,
    byte NSaga,
    byte IdPelicula,
    string NombreSaga
);

public async Task <SagaDTO> AltaAsync (SagaDTO sagaDto)
{
    var parametros = new DynamicParameters();
    parametros.Add("unidSaga", direction: ParameterDirection.Output);
    parametros.Add("unNumeroSaga", sagaDto.NSaga);
    parametros.Add("unidPelicula", sagaDto.IdPelicula);
    parametros.Add("unNombreSaga", sagaDto.NombreSaga);

    await Conexion.ExecuteAsync("InsSaga", parametros);

    var idGenerado = parametros.Get<byte>("unidSaga");

    return sagaDto with { IdSaga = idGenerado };
}
