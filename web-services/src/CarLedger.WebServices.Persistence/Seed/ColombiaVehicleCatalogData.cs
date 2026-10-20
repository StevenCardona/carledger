namespace CarLedger.WebServices.Persistence.Seed;

/// <summary>
/// Curated Colombian-market makes and five well-known models each (static seed data).
/// </summary>
internal static class ColombiaVehicleCatalogData
{
    internal readonly record struct ModelRow(string Code, string Name);

    internal readonly record struct MakeRow(string Code, string Name, ModelRow[] Models);

    internal static readonly MakeRow[] Makes =
    [
        Make("chevrolet", "Chevrolet",
            ("spark", "Spark"), ("onix", "Onix"), ("tracker", "Tracker"), ("d-max", "D-Max"), ("n300", "N300")),
        Make("renault", "Renault",
            ("sandero", "Sandero"), ("duster", "Duster"), ("logan", "Logan"), ("kwid", "Kwid"), ("koleos", "Koleos")),
        Make("mazda", "Mazda",
            ("2", "2"), ("3", "3"), ("cx-30", "CX-30"), ("cx-5", "CX-5"), ("bt-50", "BT-50")),
        Make("toyota", "Toyota",
            ("corolla", "Corolla"), ("yaris", "Yaris"), ("fortuner", "Fortuner"), ("hilux", "Hilux"), ("rav4", "RAV4")),
        Make("kia", "Kia",
            ("picanto", "Picanto"), ("rio", "Rio"), ("sportage", "Sportage"), ("seltos", "Seltos"), ("carnival", "Carnival")),
        Make("hyundai", "Hyundai",
            ("i10", "i10"), ("accent", "Accent"), ("tucson", "Tucson"), ("creta", "Creta"), ("santa-fe", "Santa Fe")),
        Make("nissan", "Nissan",
            ("march", "March"), ("versa", "Versa"), ("kicks", "Kicks"), ("frontier", "Frontier"), ("x-trail", "X-Trail")),
        Make("suzuki", "Suzuki",
            ("swift", "Swift"), ("vitara", "Vitara"), ("jimny", "Jimny"), ("s-presso", "S-Presso"), ("dzire", "Dzire")),
        Make("volkswagen", "Volkswagen",
            ("gol", "Gol"), ("voyage", "Voyage"), ("t-cross", "T-Cross"), ("nivus", "Nivus"), ("amarok", "Amarok")),
        Make("ford", "Ford",
            ("fiesta", "Fiesta"), ("escape", "Escape"), ("ranger", "Ranger"), ("explorer", "Explorer"), ("territory", "Territory")),
        Make("honda", "Honda",
            ("civic", "Civic"), ("cr-v", "CR-V"), ("hr-v", "HR-V"), ("city", "City"), ("cb", "CB")),
        Make("yamaha", "Yamaha",
            ("nmax", "NMAX"), ("fz", "FZ"), ("mt-03", "MT-03"), ("xtz", "XTZ"), ("crypton", "Crypton")),
        Make("bmw", "BMW",
            ("serie-1", "Serie 1"), ("serie-3", "Serie 3"), ("x1", "X1"), ("x3", "X3"), ("x5", "X5")),
        Make("mercedes-benz", "Mercedes-Benz",
            ("clase-a", "Clase A"), ("clase-c", "Clase C"), ("gla", "GLA"), ("glb", "GLB"), ("clase-e", "Clase E")),
        Make("mitsubishi", "Mitsubishi",
            ("l200", "L200"), ("montero-sport", "Montero Sport"), ("asx", "ASX"), ("outlander", "Outlander"), ("xpander", "Xpander")),
        Make("jeep", "Jeep",
            ("renegade", "Renegade"), ("compass", "Compass"), ("wrangler", "Wrangler"), ("grand-cherokee", "Grand Cherokee"), ("gladiator", "Gladiator")),
        Make("peugeot", "Peugeot",
            ("208", "208"), ("2008", "2008"), ("3008", "3008"), ("landtrek", "Landtrek"), ("partner", "Partner")),
        Make("fiat", "Fiat",
            ("argo", "Argo"), ("cronos", "Cronos"), ("pulse", "Pulse"), ("strada", "Strada"), ("mobi", "Mobi")),
        Make("byd", "BYD",
            ("dolphin", "Dolphin"), ("yuan-plus", "Yuan Plus"), ("song-plus", "Song Plus"), ("han", "Han"), ("tang", "Tang")),
        Make("chery", "Chery",
            ("tiggo-2", "Tiggo 2"), ("tiggo-3", "Tiggo 3"), ("tiggo-4", "Tiggo 4"), ("tiggo-7", "Tiggo 7"), ("arrizo-5", "Arrizo 5")),
        Make("mg", "MG",
            ("3", "3"), ("5", "5"), ("zs", "ZS"), ("hs", "HS"), ("rx5", "RX5")),
        Make("jac", "JAC",
            ("t8", "T8"), ("t6", "T6"), ("js4", "JS4"), ("s3", "S3"), ("e10x", "E10X")),
        Make("akt", "AKT",
            ("nkd", "NKD"), ("ttx", "TTX"), ("cr4", "CR4"), ("dynamic", "Dynamic"), ("special", "Special")),
        Make("bajaj", "Bajaj",
            ("pulsar", "Pulsar"), ("dominar", "Dominar"), ("avenger", "Avenger"), ("ct", "CT"), ("discover", "Discover")),
        Make("foton", "Foton",
            ("tunland", "Tunland"), ("tm", "TM"), ("view", "View"), ("auiark", "Auiark"), ("toano", "Toano")),
        Make("subaru", "Subaru",
            ("forester", "Forester"), ("xv", "XV"), ("outback", "Outback"), ("impreza", "Impreza"), ("wrx", "WRX")),
        Make("audi", "Audi",
            ("a3", "A3"), ("a4", "A4"), ("q3", "Q3"), ("q5", "Q5"), ("a1", "A1")),
        Make("citroen", "Citroën",
            ("c3", "C3"), ("c4-cactus", "C4 Cactus"), ("berlingo", "Berlingo"), ("c5-aircross", "C5 Aircross"), ("jumpy", "Jumpy")),
        Make("great-wall", "Great Wall",
            ("wingle", "Wingle"), ("poer", "Poer"), ("haval-h6", "Haval H6"), ("ora", "Ora"), ("canyon", "Canyon")),
        Make("dfsk", "DFSK",
            ("glory", "Glory"), ("rich", "Rich"), ("c37", "C37"), ("k01", "K01"), ("ix5", "IX5")),
        Make("victory", "Victory",
            ("mr150", "MR150"), ("advance", "Advance"), ("bomber", "Bomber"), ("life", "Life"), ("matrix", "Matrix")),
        Make("kawasaki", "Kawasaki",
            ("ninja", "Ninja"), ("z", "Z"), ("versys", "Versys"), ("klx", "KLX"), ("vulcan", "Vulcan")),
        Make("seat", "SEAT",
            ("ibiza", "Ibiza"), ("leon", "León"), ("arona", "Arona"), ("ateca", "Ateca"), ("tarraco", "Tarraco")),
        Make("volvo", "Volvo",
            ("xc40", "XC40"), ("xc60", "XC60"), ("s60", "S60"), ("xc90", "XC90"), ("c40", "C40")),
        Make("land-rover", "Land Rover",
            ("defender", "Defender"), ("discovery", "Discovery"), ("range-rover-evoque", "Range Rover Evoque"), ("range-rover-sport", "Range Rover Sport"), ("discovery-sport", "Discovery Sport")),
    ];

    private static MakeRow Make(string code, string name, params (string Code, string Name)[] models) =>
        new(code, name, models.Select(m => new ModelRow(m.Code, m.Name)).ToArray());
}
