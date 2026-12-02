# Perú 2030 — Restauración Ecológica Nacional (`QUIPU-0`)

## 1. Ficha Técnica

| Atributo | Detalle |
| :--- | :--- |
| **Título** | **Perú 2030** (*Operación QUIPU-0*) |
| **Género** | Estrategia en tiempo real (RTS) / Simulación sistémica 2D (inspirado en *Plague Inc.*) |
| **Motor y Versión** | Unity 6 (`6000.5.4f1`, Universal Render Pipeline 2D) |
| **Lenguaje y APIs** | C#, Unity uGUI, New Input System (`UnityEngine.InputSystem`), `ScriptableObjects`, `PlayerPrefs` |
| **Enfoque Temático** | Videojuego de conciencia ecológica, biorremediación y gestión territorial |

---

## 2. Premisa y Narrativa

Ambientado en **noviembre de 2030**, el territorio peruano atraviesa una crisis socioambiental severa provocada por el extractivismo intensivo (minería a gran escala y explotación de hidrocarburos) y por la operación de mega-clústeres de procesamiento de Inteligencia Artificial instalados en la sierra que consumen y drenan recursos hídricos altoandinos.

El jugador asume el control de **QUIPU-0**, un bio-código tecno-orgánico enviado desde el futuro en un meteorito. Su propósito es germinar en un departamento inicial del Perú y propagarse simultáneamente a través de redes digitales y vínculos comunitarios/naturales para despertar la conciencia ciudadana, biorremediar suelos y cuencas hidrográficas, y desmantelar la infraestructura contaminante antes de que la **Directiva Extractiva** y el **Consorcio Externo** activen el **Protocolo de Contención Industrial** sobre todo el país.

---

## 3. Mecánicas de Juego

### 3.1. Mapa Territorial del Perú (25 Departamentos)
Cada departamento está modelado mediante un `ScriptableObject` (`RegionData`) con atributos reales:
- **Biomas:** `Costa`, `Sierra` y `Selva` (`BiomeType`).
- **Conectividad y Población:** Población real aproximada y factor `digitalConnectivity` (`0.1` a `1.0`), alto en zonas urbanas costeras (Lima, Callao, Arequipa) y bajo en zonas rurales altoandinas o amazónicas.
- **Fronteras Reales:** Lista simétrica `neighborRegionIds` que define los saltos terrestres y fluviales posibles entre departamentos vecinos.
- **Infraestructura:** Indicadores `hasMine`, `hasOil`, `hasAICluster` y `hasAirport` (Lima, Callao, Cuzco, Arequipa, Piura, Loreto).

### 3.2. Doble Vector de Propagación
El motor de simulación (`QuipuSimulationManager`, donde 1 tick equivale a 1 día) calcula la expansión interna y el salto entre vecinos combinando dos vectores:
1. **Vector Digital:** Proporcional a `digitalConnectivity`. Permite una difusión rápida en urbes, pero puede ser bloqueado temporalmente por **Firewalls** de Seguridad Corporativa.
2. **Vector Comunitario y Natural:** Basado en el boca a boca (`wordOfMouthBonus`), transporte interprovincial y esporas en cuencas hidrográficas (`riverSpreadBonus`). Tiene mayor peso en zonas rurales de baja conectividad y es inmune a los Firewalls digitales.

### 3.3. Árbol de Evolución `QUIPU-0` (`EvolutionTreeUI`)
Consta de **21 mejoras** (`UpgradeNodeData`) distribuidas en **3 ramas** de 7 nodos cada una:
- **Propagación:** Videos Virales Cortos, Cadenas de Mensajería, Inyección en Servidores IA, Boca a Boca en Mercados, Buses Interprovinciales, Radios FM Comunitarias y Esporas en Cuencas Hidrográficas.
- **Impacto Ecológico:** Purificación de Relaves, Biorremediación de Suelos, Reforestación Acelerada, Óxido Inteligente (Excavadoras), Paro de Socavones y Pozos, Glitch de Refrigeración IA y Cortocircuito Total de Clústeres IA.
  - **Mutaciones Pasivas Espontáneas:** Todos los nodos de Impacto tienen `canMutatePassively = true`, pudiendo mutar aleatoriamente durante la partida para potenciar su efecto (`mutationBoost`).
  - **Reprimir / Devolve:** Exclusivamente en la rama de Impacto, el jugador puede desactivar un nodo adquirido (`DevolveUpgrade`) para reducir su visibilidad/alerta y recuperar parte de los Puntos de Código (`devolveRefund`).
- **Resiliencia:** Red Mesh Clandestina (contrarresta Firewalls), Encriptación Quipu, Transparencia de Informes Ambientales (contrarresta campañas de Greenwashing), Expositor de Tarifas IA, Cepa Altoandina, Cepa Amazónica y Cepa Desértica Costera.

### 3.4. Sistema de Burbujas Interactivas (`MapBubble` y `BubbleSpawner`)
Sobre los departamentos aparecen burbujas interactivas desde hojas cortadas en cuadrícula 2x3 (`IconRegistry`) con estados visuales dinámicos (**idle**, **hover con halo**, **alerta roja pulsante** cuando restan `< 3.5 s` y **animación de estallido de 3 frames** al hacer clic):
- **Propagación (`Spread`):** Otorga `+4` Puntos de Código al hacer clic.
- **Hito de Cuenca / Infraestructura (`RiverMilestone` / `InfraMilestone`):** Otorga `+8` Puntos de Código al alcanzar hitos ecológicos o de desmantelamiento.
- **Mutación (`Mutation`):** Otorga `+6` Puntos de Código al producirse una mutación espontánea.
- **Campaña de Greenwashing (`BonoSINI`):** Al clicarla reduce `3%` la barra de Contención Industrial y cancela el freno en esa región. Si expira sin clic, frena la conciencia regional y suma `+1.5%` de Contención.
- **Vuelo Logístico de Contención (`ECNPlane`):** Si la región tiene `>= 75%` de conciencia, al clicarla inhabilita permanentemente la pista logística (`airportBlockaded = true`) y reduce `4%` la Contención; si es menor al 75%, solo reduce `1%`. Si expira sin clic, el vuelo aterriza, reduce la conciencia/restauración local y suma `+5%` de Contención.

### 3.5. Condiciones de Victoria y Derrota
- **Victoria:** Llevar los **25 departamentos del Perú** al `100%` de restauración ecológica / infraestructura desmantelada (`dismantledPercent >= 100%`) antes de que la Contención Industrial llegue al 100%.
- **Derrota:** Ocurre si la barra de **Contención Industrial** (`ecnInterventionPercent`) alcanza el `100%`. Atacar Clústeres de IA prematuramente (cuando la conciencia de la región es inferior al `40%`) multiplica `x3` la velocidad de esta barra.

---

## 4. Sistemas Visuales, Partículas, Interfaz y Audio

- **Renderizado del Mapa y Cámara 2D (`RegionView`, `CameraController2D`, `MapInteractionController`):** El mapa satelital base (`Peru_Blue_Marble.png`) se superpone con los 25 sprites departamentales provistos de `PolygonCollider2D`. `RegionView` interpola su color desde invisible hasta verde lima (conciencia), verde esmeralda/dorado (100% restaurado), azul cian (Firewall) o ámbar (Greenwashing). `CameraController2D` permite zoom suave con la rueda del mouse (`2.5` a `12.0` de tamaño ortográfico) y paneo acotado con botón derecho o central.
- **Pines Dinámicos en Mapa (`RegionMapIcons`):** Muestra íconos compactos sobre cada departamento para minas, pozos petroleros, clústeres de IA, aeropuertos, firewalls activos y un radar rojo pulsante ante actividad de contención; cambia a verde esmeralda al neutralizar el 80% de la infraestructura o inhabilitar pistas.
- **Esporas, Partículas y Rutas Bézier (`RegionSporeField`, `MapTrafficVisuals`):**
  - `RegionSporeField` pre-calcula puntos válidos estrictamente dentro de cada `PolygonCollider2D` (`OverlapPoint`) que se encienden progresivamente con `awarenessPercent`, y activa un `ParticleSystem` ascendente al superar el 50% de recuperación.
  - `MapTrafficVisuals` genera ondas expansivas circulares y estallido de partículas al impactar el meteorito inicial, curvas Bézier verde/cian entre regiones contagiadas y trayectorias animadas de vuelos rojos de contención (que rebotan con un destello verde si el aeropuerto está inhabilitado).
- **Interfaz de Usuario (HUD, Menú y Popups):**
  - `GameHUD` gestiona el *News Ticker* (`● BIO-RED`), fecha (`NOV 2030`), controles de velocidad (`PAUSA`, `1x`, `2x`, `3x`), botón de silencio, inspector departamental compacto (`120 px` de altura) y barras globales enfrentadas.
  - `RegionHoverTooltip` muestra estadísticas instantáneas bajo el cursor.
  - `EventPopupUI` presenta una cola (`Queue`) de **20 eventos narrativos** (80% centrados en la restauración de ecosistemas peruanos como lomas costeras, ríos Rímac y Santa, bosques de queñua, retorno del cóndor y vizcacha, bofedales altoandinos, Amazonía y bosque seco; 20% hitos secundarios de contención), pausando automáticamente la simulación hasta pulsar **CONTINUAR**.
  - `MainMenuUI` y `PlayerProgress` gestionan la pantalla de inicio **PERÚ 2030**, la Guía Táctica, el cálculo persistente de **Experiencia (XP)**, nivel, rango y récords en `PlayerPrefs`.
- **Sistema de Audio (`AudioManager`, `UIButtonAudio`):** Dos fuentes musicales dedicadas con *crossfade* suave de `1.2 s` usando `Time.unscaledDeltaTime` (música de menú y música de partida en `Streaming`), y una fuente de efectos (`DecompressOnLoad`) con variación de *pitch* (`0.94f..1.06f`) conectada automáticamente a botones, hover, mapa, burbujas, árbol de evolución y pantallas finales.

---

## 5. Arquitectura Técnica y Estructura del Proyecto

La arquitectura sigue un diseño **desacoplado basado en eventos C#** (`OnTick`, `OnGameStateChanged`, `OnRegionUpdated`, `OnRegionFirstReached`, `OnMilestoneReached`, `OnBonoAttempt`, `OnECNPlaneIncoming`, `OnPassiveMutation`, `OnNewsHeadline`, `OnUpgradesChanged`), donde `QuipuSimulationManager` (patrón Singleton) concentra las reglas de negocio y los sistemas visuales/UI reaccionan sin acoplamiento directo. Los datos estáticos y recursos se gestionan mediante `ScriptableObjects` (`RegionData`, `UpgradeNodeData`, `IconRegistry`, `UISpriteSet`).

```text
Assets/
├── Audios/                  # Pistas musicales (.mp3) y efectos de sonido (.ogg)
├── Data/
│   ├── Regions/             # 25 RegionData.asset
│   ├── Upgrades/            # 21 UpgradeNodeData.asset
│   ├── IconRegistry.asset   # Registro central de burbujas e íconos de mapa
│   └── UISpriteSet.asset    # Paleta de sprites de interfaz
├── Prefabs/
│   └── MapBubble.prefab     # Prefab de burbuja interactiva
├── Scenes/
│   └── Main.unity           # Escena principal del juego
├── Scripts/
│   ├── Core/                # QuipuSimulationManager, RegionRuntimeState, AudioManager, PlayerProgress
│   ├── Data/                # RegionData, UpgradeNodeData, IconRegistry, UISpriteSet, NewsHeadlines
│   ├── Map/                 # RegionView, MapInteractionController, CameraController2D, BubbleSpawner,
│   │                        # MapBubble, FloatingFeedbackText, RegionMapIcons, RegionSporeField, MapTrafficVisuals
│   ├── UI/                  # GameHUD, EvolutionTreeUI, EventPopupUI, GameFlowUI, MainMenuUI,
│   │                        # RegionHoverTooltip, UIBar, UIButtonAudio, UIButtonPolish, UIKit
│   └── Editor/              # QuipuDataGenerator, PeruMapSceneBuilder, BubbleSystemBuilder,
│                            # BubbleSheetProcessor, FacilityIconProcessor, GameHUDBuilder,
│                            # UIAssetPreparer, AudioSetupTool
└── Sprites/
    ├── map/                 # Peru_Blue_Marble.png y 25 siluetas departamentales
    └── UI/                  # Paquetes de interfaz, hojas de burbujas e íconos
```

---

## 6. Controles y Flujo de Partida

1. **Menú Principal:** Revisa tu nivel/XP y récords en el expediente lateral, ajusta el volumen desde el botón de sonido o abre la **Guía Táctica**. Pulsa **INICIAR PARTIDA**.
2. **Impacto Inicial:** Haz **clic izquierdo** sobre cualquier departamento del Perú para liberar el meteorito `QUIPU-0`.
3. **Gestión en Tiempo Real:**
   - **Clic izquierdo** sobre un departamento para inspeccionar su conciencia, restauración e infraestructura en la barra inferior.
   - **Clic izquierdo** sobre las burbujas en el mapa antes de que expiren.
   - **Rueda del mouse** para hacer zoom; **clic derecho o central arrastrando** para mover la cámara por todo el país.
   - **Botones superiores (`PAUSA`, `1x`, `2x`, `3x`)** para controlar la velocidad, botón de **Opciones** (o tecla `Esc`) y botón **ÁRBOL QUIPU-0** para evolucionar o reprimir habilidades.
4. **Fin de Partida:** Al alcanzar el 100% de recuperación nacional o si la Contención Industrial llega al 100%, se muestra el resumen estadístico con la XP obtenida y la opción de jugar nuevamente.

