
public void AltageneroOK()
{
    string nombre = "Terror";

    var altageneroterror = new RepoGenero.GeneroDTO(
        0,      // IdGenero (0 porque se genera en la DB)
        nombre  // Nombre
    );

    repo.Alta(altageneroterror);
}
