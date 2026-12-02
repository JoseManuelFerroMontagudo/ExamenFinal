using System.Collections.Generic;
using UnityEngine;

public enum NewsTrigger
{
    Ambient, MeteorDrop, FirstReach, FirewallActivated, BonoLaunched, BonoResisted,
    ECNPhase, ECNPlane, AirportBlockade, AIClusterAttacked, AIClusterBreach, PassiveMutation,
    RadioAudit, VidalvideosLeak, MiningHalt, EcoRecovery, Victory, Defeat
}

public struct NatureEventData
{
    public string id;
    public string title;
    public string body;
    public bool isContainment;

    public NatureEventData(string id, string title, string body, bool isContainment = false)
    {
        this.id = id;
        this.title = title;
        this.body = body;
        this.isContainment = isContainment;
    }
}

/// <summary>Titulares dinámicos (80% recuperación ecológica del Perú, 20% contención secundaria) y banco de eventos.</summary>
public static class NewsHeadlines
{
    static readonly Dictionary<NewsTrigger, string[]> table = new Dictionary<NewsTrigger, string[]>
    {
        { NewsTrigger.Ambient, new[] {
            "El despertar de las Lomas Costeras: neblinas cargadas de esporas reverdecen cerros en Lima e Ica",
            "Claridad en el Rímac y el Santa: los sedimentos precipitan y reaparecen peces nativos",
            "Bosques de Queñua en expansión estabilizan suelos erosionados en Cusco, Puno y Apurímac",
            "Retorno del Cóndor y la Vizcacha: la fauna silvestre vuelve a quebradas de Arequipa y Ayacucho",
            "Deshielo contenido y lagunas vivas: bofedales de Junín y Pasco recuperan su nivel natural",
            "Muralla verde en la Amazonía: corredores biológicos cubren trochas en Loreto, Ucayali y Madre de Dios",
            "Floración del bosque seco: algarrobos nativos brotan con fuerza en Piura, Tumbes y Lambayeque",
            "Suelos descontaminados: microorganismos biodegradan metales pesados en Cajamarca y Huancavelica" } },
        { NewsTrigger.MeteorDrop, new[] {
            "Bio-código QUIPU-0 germina en {0}: primeros brotes tecno-orgánicos detectados en la humedad local",
            "Impacto en {0}: esporas luminiscentes comienzan a regenerar el suelo y despertar la conciencia" } },
        { NewsTrigger.FirstReach, new[] {
            "Ecosistema de {0} responde al bio-código: brotes nativos cubren antiguas zonas grises",
            "Cuencas y quebradas de {0} muestran una rápida recuperación biológica",
            "{0}: comunidades celebran el retorno del agua limpia y la vegetación silvestre" } },
        { NewsTrigger.FirewallActivated, new[] {
            "Seguridad Corporativa levanta firewall regional en {0} intentando frenar la difusión",
            "Red digital de {0} restringida temporalmente por Auditoría de Red" } },
        { NewsTrigger.BonoLaunched, new[] {
            "Consorcio Tecno-Industrial lanza Compensación Corporativa en {0} para distraer la atención local",
            "Campaña de Greenwashing activa en {0}; la población prioriza la recuperación del agua" } },
        { NewsTrigger.BonoResisted, new[] {
            "Pobladores de {0} rechazan la Compensación Corporativa: 'Preferimos nuestras lagunas vivas'",
            "Comunidades de {0} ignoran la campaña de greenwashing y protegen los corredores verdes" } },
        { NewsTrigger.ECNPhase, new[] {
            "La Directiva Extractiva activa el Protocolo de Contención Industrial ante el avance ecológico",
            "El Consorcio Externo prepara vuelos logísticos de contención" } },
        { NewsTrigger.ECNPlane, new[] {
            "Vuelos del Consorcio Externo se dirigen hacia {0} con equipos de contención",
            "Aeronaves corporativas intentan aterrizar en {0}" } },
        { NewsTrigger.AirportBlockade, new[] {
            "Comunidades y redes locales de {0} inhabilitan pistas logísticas de contención",
            "Habitantes de {0} impiden el aterrizaje del Consorcio Externo en defensa del territorio" } },
        { NewsTrigger.AIClusterAttacked, new[] {
            "Raíces orgánicas y humedad invaden los sistemas de refrigeración del Clúster IA en {0}",
            "Servidores de {0} pierden potencia mientras las lagunas cercanas recuperan su caudal" } },
        { NewsTrigger.AIClusterBreach, new[] {
            "Techo de Mega-Clúster en {0} amanece cubierto de musgo y helechos nativos",
            "Clúster de IA en {0} desconectado por filtración biológica natural" } },
        { NewsTrigger.PassiveMutation, new[] {
            "El bio-código evoluciona espontáneamente adaptándose a los microclimas del Perú",
            "Cepa de QUIPU-0 muta de forma natural acelerando la restauración ecológica" } },
        { NewsTrigger.RadioAudit, new[] {
            "Radios comunitarias del sur difunden técnicas de biorremediación y cuidado de cuencas",
            "Voces locales en {0} coordinan jornadas de reforestación con especies nativas" } },
        { NewsTrigger.VidalvideosLeak, new[] {
            "Registros de lagunas recuperadas en {0} se vuelven virales en todo el país",
            "Imágenes del renacer natural en {0} inspiran a regiones vecinas" } },
        { NewsTrigger.MiningHalt, new[] {
            "Maquinaria minera en {0} queda inmovilizada por óxido biológico y maleza",
            "Socavones de {0} quedan en silencio; la vegetación comienza a cubrir los relaves" } },
        { NewsTrigger.EcoRecovery, new[] {
            "Laguna de {0} recupera su espejo de agua cristalina y aves migratorias",
            "Bosques nativos regresan con vigor a las laderas de {0}" } },
        { NewsTrigger.Victory, new[] {
            "Perú 2030: la infraestructura extractiva cae y la naturaleza nacional renace en las 25 regiones" } },
        { NewsTrigger.Defeat, new[] {
            "El Protocolo de Contención Industrial toma el control del territorio; el proceso de restauración es detenido" } },
    };

    // Banco narrativo de 20 eventos (16 ecológicos = 80%, 4 contención = 20%)
    public static readonly NatureEventData[] NatureEvents =
    {
        new NatureEventData("lomas_costeras", "El despertar de las Lomas Costeras",
            "Neblinas cargadas de esporas reverdecen los cerros áridos de Lima e Ica. Flores de amancaes vuelven a brotar entre el cemento."),
        new NatureEventData("rimac_santa", "Claridad en el Rímac y el Santa",
            "Los sedimentos pesados precipitan; peces nativos y camarones de río reaparecen en las cuencas costeras."),
        new NatureEventData("quenua_expansion", "Bosques de Queñua en expansión",
            "Brotes altoandinos estabilizan suelos erosionados en Cusco, Puno y Apurímac, reteniendo la humedad de las lluvias."),
        new NatureEventData("condor_vizcacha", "Retorno del Cóndor y la Vizcacha",
            "La fauna silvestre vuelve a ocupar quebradas abandonadas por la maquinaria en Arequipa y Ayacucho."),
        new NatureEventData("bofedales_vivos", "Deshielo contenido y lagunas vivas",
            "Al reducirse el drenaje industrial de agua, los bofedales de Junín y Pasco recuperan su nivel y regulan el clima."),
        new NatureEventData("muralla_amazonia", "Muralla verde en la Amazonía",
            "Corredores biológicos se cierran naturalmente sobre trochas y zonas deforestadas en Loreto, Ucayali y Madre de Dios."),
        new NatureEventData("bosque_seco", "Floración del bosque seco",
            "Algarrobos, zapotes y vegetación nativa se regeneran con fuerza en Piura, Tumbes y Lambayeque."),
        new NatureEventData("suelos_descontaminados", "Suelos descontaminados",
            "Microorganismos biodegradan metales pesados y devuelven fertilidad agrícola en Cajamarca y Huancavelica."),
        new NatureEventData("niebla_atrapanieblas", "Cosecha biológica de neblina",
            "Las copas de los árboles costeros condensan la garúa del Pacífico, recargando acuíferos subterráneos."),
        new NatureEventData("manglares_tumbes", "Renacer de los manglares del norte",
            "Raíces de mangle rojo consolidan el litoral norteño, protegiendo las costas y multiplicando la vida marina."),
        new NatureEventData("polinizadores_andinos", "Regreso de los polinizadores",
            "Colibríes gigantes y abejas nativas recolonizan los valles interandinos tras la caída de pesticidas."),
        new NatureEventData("glaciares_cordillera", "Microclima en la Cordillera Blanca",
            "La cobertura vegetal en Ancash reduce el polvo sobre la nieve y desacelera el retroceso glaciar."),
        new NatureEventData("humedales_costa", "Humedales costeros enlazados",
            "Aves migratorias vuelven a descansar en pantanos limpios a lo largo de toda la franja litoral."),
        new NatureEventData("acuiferos_ica", "Recuperación del acuífero sur",
            "La infiltración natural en las cuencas medias comienza a revertir décadas de sobreexplotación hídrica."),
        new NatureEventData("selva_alta", "Selva alta y bosques de neblina",
            "Orquídeas, helechos arborescentes y osos de anteojos recuperan territorio en Amazonas y San Martín."),
        new NatureEventData("equilibrio_nacional", "Pulso verde en todo el Perú",
            "Las cuencas del Pacífico, los Andes y el Amazonas forman un tejido vivo continuo de restauración."),

        new NatureEventData("cont_firewall", "Primer Firewall de Seguridad Corporativa",
            "Seguridad Corporativa levanta bloqueos digitales en zonas activas. La propagación comunitaria y la Red Mesh siguen funcionando.", true),
        new NatureEventData("cont_bono", "Campaña de Greenwashing Corporativo",
            "El Consorcio Tecno-Industrial intenta frenar la conciencia local con compensaciones temporales. Haz clic en la burbuja azul para neutralizarlas.", true),
        new NatureEventData("cont_ecn50", "Alerta 50%: Protocolo de Contención",
            "La Directiva Extractiva solicita apoyo al Consorcio Externo. Vigila las burbujas rojas de vuelos logísticos entrantes.", true),
        new NatureEventData("cont_blockade", "Inhabilitación de Pistas Logísticas",
            "Con más del 75% de conciencia, las comunidades y redes locales inhabilitan las pistas e impiden que aterricen los vuelos del Consorcio Externo.", true),
    };

    public static string Get(NewsTrigger trigger, string regionName = null)
    {
        if (!table.TryGetValue(trigger, out var options) || options.Length == 0) return string.Empty;
        string h = options[Random.Range(0, options.Length)];
        return h.Contains("{0}") ? string.Format(h, string.IsNullOrEmpty(regionName) ? "el país" : regionName) : h;
    }
}
