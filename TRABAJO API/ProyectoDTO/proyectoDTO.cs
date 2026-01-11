// PeliculaDTO.cs
public record struct PeliculaDTO(int Id, string Titulo, int Año, string Genero, string Estudio);

// GeneroDTO.cs
public record struct GeneroDTO(int Id, string Nombre);

// ActorDTO.cs
public record struct ActorDTO(int Id, string Nombre);

// SagaDTO.cs
public record struct SagaDTO(int Id, string Nombre);