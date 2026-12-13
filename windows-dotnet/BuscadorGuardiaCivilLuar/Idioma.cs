namespace BuscadorGuardiaCivilLuar;

/// <summary>
/// Textos de la interfaz en español, inglés, euskera y asturiano (bable).
/// Los datos (denominaciones oficiales y cargos) permanecen en castellano.
/// Misma tabla que Idioma.java: las dos versiones se comportan igual.
/// </summary>
public sealed class Idioma
{
    private readonly Dictionary<string, string> _t;
    public string Codigo { get; }
    private Idioma(string codigo, Dictionary<string, string> t) { Codigo = codigo; _t = t; }
    public string Get(string clave) => _t.TryGetValue(clave, out var v) ? v : clave;

    public static Idioma De(string? codigo) => codigo?.ToLowerInvariant() switch
    {
        "en" or "english" => new Idioma("en", En),
        "eu" or "euskera" or "basque" => new Idioma("eu", Eu),
        "ast" or "bable" or "asturiano" or "asturian" => new Idioma("ast", Ast),
        _ => new Idioma("es", Es),
    };

    private static readonly Dictionary<string, string> Es = new()
    {
        ["titulo"] = "Páginas Amarillas de la Guardia Civil de Luarca",
        ["fuente"] = "Fuentes: directorio oficial de unidades de la Guardia Civil (https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/) y portal oficial (web.guardiacivil.es / sede.guardiacivil.gob.es) (consultado 2026-12-12). Comprueba siempre el dato en la fuente antes de usarlo.",
        ["resultados"] = "resultados",
        ["sinResultados"] = "Sin resultados para esa búsqueda. Prueba con menos palabras o con --listar.",
        ["prompt"] = "buscar> ",
        ["ayudaInter"] = "Escribe un término (ej: luarca, trafico, armas, 062), 'listar', 'servicios', 'personas', 'ayuda' o 'salir'.",
        ["exportado"] = "Exportado a",
        ["cargados"] = "contactos cargados",
        ["uso"] = """
            Uso:
              BuscadorGuardiaCivilLuar.exe [--idioma es|en|eu|ast] [--datos ruta\contactos.csv]
              BuscadorGuardiaCivilLuar.exe --listar [--tipo servicio|persona]
              BuscadorGuardiaCivilLuar.exe --buscar <texto...> [--tipo servicio|persona]
              BuscadorGuardiaCivilLuar.exe --exportar <fichero.csv> [consulta...]
              BuscadorGuardiaCivilLuar.exe --pruebas     (pruebas automáticas)
              BuscadorGuardiaCivilLuar.exe --ayuda
            Sin argumentos arranca el modo interactivo. La búsqueda ignora
            acentos y mayúsculas: «luarca» encuentra a «Luarca» y
            «trafico» encuentra a «Tráfico».
            """,
    };

    private static readonly Dictionary<string, string> En = new()
    {
        ["titulo"] = "Yellow Pages of the Guardia Civil of Luarca",
        ["fuente"] = "Sources: the official Guardia Civil units directory (https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/) and official portal (web.guardiacivil.es / sede.guardiacivil.gob.es) (checked 2026-12-12). Always verify the data at the source before use.",
        ["resultados"] = "results",
        ["sinResultados"] = "No results for that search. Try fewer words or --listar.",
        ["prompt"] = "search> ",
        ["ayudaInter"] = "Type a term (e.g. luarca, trafico, armas, 062), 'listar', 'servicios', 'personas', 'ayuda' or 'salir'.",
        ["exportado"] = "Exported to",
        ["cargados"] = "contacts loaded",
        ["uso"] = """
            Usage:
              BuscadorGuardiaCivilLuar.exe [--idioma es|en|eu|ast] [--datos path\contactos.csv]
              BuscadorGuardiaCivilLuar.exe --listar [--tipo servicio|persona]
              BuscadorGuardiaCivilLuar.exe --buscar <text...> [--tipo servicio|persona]
              BuscadorGuardiaCivilLuar.exe --exportar <file.csv> [query...]
              BuscadorGuardiaCivilLuar.exe --pruebas     (automated tests)
              BuscadorGuardiaCivilLuar.exe --ayuda
            With no arguments it starts interactive mode. Search ignores
            accents and case: "luarca" finds "Luarca" and
            "trafico" finds "Tráfico".
            """,
    };

    private static readonly Dictionary<string, string> Eu = new()
    {
        ["titulo"] = "Luarcako Guardia Zibilaren Orri Horiak",
        ["fuente"] = "Iturriak: Guardia Zibilaren unitateen direktorio ofiziala (https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/) eta ataria ofiziala (web.guardiacivil.es / sede.guardiacivil.gob.es) (2026-12-12ean kontsultatuta). Erabili aurretik beti egiaztatu datua iturrian.",
        ["resultados"] = "emaitza",
        ["sinResultados"] = "Ez dago emaitzarik bilaketa horretarako. Saiatu hitz gutxiagorekin edo --listar aukerarekin.",
        ["prompt"] = "bilatu> ",
        ["ayudaInter"] = "Idatzi termino bat (adib. luarca, trafico, armas, 062), 'listar', 'servicios', 'personas', 'ayuda' edo 'salir'.",
        ["exportado"] = "Esportatua hona",
        ["cargados"] = "kontaktu kargatuak",
        ["uso"] = """
            Erabilera:
              BuscadorGuardiaCivilLuar.exe [--idioma es|en|eu|ast] [--datos bidea\contactos.csv]
              BuscadorGuardiaCivilLuar.exe --listar [--tipo servicio|persona]
              BuscadorGuardiaCivilLuar.exe --buscar <testua...> [--tipo servicio|persona]
              BuscadorGuardiaCivilLuar.exe --exportar <fitxategia.csv> [kontsulta...]
              BuscadorGuardiaCivilLuar.exe --pruebas     (proba automatikoak)
              BuscadorGuardiaCivilLuar.exe --ayuda
            Argumenturik gabe modu interaktiboa irekitzen da. Bilaketak
            azentuak eta maiuskulak alde batera uzten ditu: «luarca»
            hitzak «Luarca» aurkitzen du.
            """,
    };

    private static readonly Dictionary<string, string> Ast = new()
    {
        ["titulo"] = "Páxines Marielles de la Guardia Civil de Luarca",
        ["fuente"] = "Fontes: direutoriu oficial d'unidaes de la Guardia Civil (https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/) y portal oficial (web.guardiacivil.es / sede.guardiacivil.gob.es) (consultáu'l 2026-12-12). Comprueba siempre'l datu na fonte enantes d'usalu.",
        ["resultados"] = "resultaos",
        ["sinResultados"] = "Ensin resultaos pa esa busqueda. Prueba con menos pallabres o con --listar.",
        ["prompt"] = "buscar> ",
        ["ayudaInter"] = "Escribi un términu (ex: luarca, trafico, armas, 062), 'listar', 'servicios', 'personas', 'ayuda' o 'salir'.",
        ["exportado"] = "Exportáu a",
        ["cargados"] = "contactos cargaos",
        ["uso"] = """
            Usu:
              BuscadorGuardiaCivilLuar.exe [--idioma es|en|eu|ast] [--datos ruta\contactos.csv]
              BuscadorGuardiaCivilLuar.exe --listar [--tipo servicio|persona]
              BuscadorGuardiaCivilLuar.exe --buscar <testu...> [--tipo servicio|persona]
              BuscadorGuardiaCivilLuar.exe --exportar <ficheru.csv> [consulta...]
              BuscadorGuardiaCivilLuar.exe --pruebas     (pruebes automátiques)
              BuscadorGuardiaCivilLuar.exe --ayuda
            Ensin argumentos arranca'l mou interactivu. La busqueda
            ignora acentos y mayuscules: «luarca» atopa a «Luarca».
            """,
    };
}
