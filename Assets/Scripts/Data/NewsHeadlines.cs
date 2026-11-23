using System.Collections.Generic;
using UnityEngine;

public enum NewsTrigger
{
    Ambient, MeteorDrop, FirstReach, FirewallActivated, BonoLaunched, BonoResisted,
    ECNPhase, ECNPlane, AirportBlockade, AIClusterAttacked, AIClusterBreach, PassiveMutation,
    RadioAudit, VidalvideosLeak, MiningHalt, EcoRecovery, Victory, Defeat
}

/// <summary>Titulares satíricos dinámicos ligados a mecánicas. "{0}" se reemplaza por el nombre de región.</summary>
public static class NewsHeadlines
{
    static readonly Dictionary<NewsTrigger, string[]> table = new Dictionary<NewsTrigger, string[]>
    {
        { NewsTrigger.Ambient, new[] {
            "Ministerio de la Verdad Productiva: 'El Perú nunca estuvo mejor, según el Ministerio'",
            "Suscripción mensual para respirar aire de la sierra sube a S/ 89.90",
            "Presidenta Keka Fujimura inaugura su estatua número 300",
            "Lagunas altoandinas 'se toman unas vacaciones', explica el SINI",
            "Encuesta oficial: 112% de aprobación presidencial" } },
        { NewsTrigger.MeteorDrop, new[] {
            "Meteorito cae en {0}; el SINI asegura que es 'un fenómeno publicitario'",
            "Objeto no identificado impacta {0}: 'Fuegos artificiales no autorizados', dice el Gobierno" } },
        { NewsTrigger.FirstReach, new[] {
            "Extrañas señales digitales brotan en {0}",
            "Vecinos de {0} reportan videos que 'se reproducen solos' y cantan quipus",
            "{0}: la gente empieza a hacer preguntas incómodas" } },
        { NewsTrigger.FirewallActivated, new[] {
            "SINI levanta firewall regional en {0} por 'seguridad emocional'",
            "Internet de {0} 'en mantenimiento indefinido', informa el Ministerio" } },
        { NewsTrigger.BonoLaunched, new[] {
            "Ministerio de la Reconciliación lanza Bono Progreso en {0}",
            "Bono Progreso llega a {0}: S/ 50 a cambio de no mirar el celular" } },
        { NewsTrigger.BonoResisted, new[] {
            "Pobladores de {0} rechazan el Bono Progreso: 'Preferimos el agua'",
            "Bono Progreso fracasa en {0}; el Ministerio culpa al clima" } },
        { NewsTrigger.ECNPhase, new[] {
            "Keka Fujimura invoca pacto de seguridad con los ECN",
            "Estados Corporativos del Norte 'ofrecen ayuda' ante el brote orgánico" } },
        { NewsTrigger.ECNPlane, new[] {
            "Vuelos de los ECN aterrizan en {0} con 'equipos de estabilización'",
            "Drones corporativos sobrevuelan {0} en misión 'humanitaria'" } },
        { NewsTrigger.AirportBlockade, new[] {
            "Población bloquea pistas aéreas ante vuelos de los ECN en {0}",
            "Ciudadanos de {0} se sientan en la pista: los ECN no aterrizan" } },
        { NewsTrigger.AIClusterAttacked, new[] {
            "Clúster de IA en {0} reporta 'anomalías térmicas inexplicables'",
            "Servidores de {0} huelen a 'tierra mojada', alarma a la gerencia" } },
        { NewsTrigger.AIClusterBreach, new[] {
            "Clúster de IA en {0} reporta filtración orgánica",
            "Techo de un Mega-Clúster de {0} amanece cubierto de musgo" } },
        { NewsTrigger.PassiveMutation, new[] {
            "Científicos independientes: 'Algo en el suelo está aprendiendo'",
            "Laboratorio clandestino detecta mutación espontánea en el bio-código" } },
        { NewsTrigger.RadioAudit, new[] {
            "SUNAC audita radios comunitarias en el sur",
            "SUNAC multa a radio de {0} por 'emitir esperanza sin licencia'" } },
        { NewsTrigger.VidalvideosLeak, new[] {
            "Vidalvideos 2.0 se filtran en cadenas locales",
            "Vidalvideos 2.0 llegan a {0} por WhatsApp: 'No lo veas solo'" } },
        { NewsTrigger.MiningHalt, new[] {
            "Socavones de {0} se detienen: 'las máquinas se oxidaron solas'",
            "Empresa minera denuncia 'sabotaje biológico' en {0}" } },
        { NewsTrigger.EcoRecovery, new[] {
            "Laguna seca de {0} amanece con agua; el SINI lo llama 'espejismo'",
            "Bosques regresan a {0}; el Ministerio pide 'no tomarse fotos'" } },
        { NewsTrigger.Victory, new[] {
            "Perú despierta: la infraestructura extractiva cae y los ecosistemas renacen" } },
        { NewsTrigger.Defeat, new[] {
            "Los ECN toman el control del Perú; el bio-código es neutralizado" } },
    };

    public static string Get(NewsTrigger trigger, string regionName = null)
    {
        if (!table.TryGetValue(trigger, out var options) || options.Length == 0) return string.Empty;
        string h = options[Random.Range(0, options.Length)];
        return h.Contains("{0}") ? string.Format(h, string.IsNullOrEmpty(regionName) ? "el país" : regionName) : h;
    }
}

