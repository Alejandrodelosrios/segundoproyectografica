# Simulacro de incendio en la FICCT (Unity)

Segundo parcial de Computación Gráfica. Simulacro de evacuación en primera persona ambientado en un edificio inspirado en la FICCT, con fuego, humo, personas con NavMesh, misiones y pantalla de resultados.

- **Motor:** Unity 6000.4.9f1 (Unity 6.4), URP
- **Plataforma del ejecutable:** Windows 64-bit
- **Autor:** Alejandro de los rios arancibia
- **Descargas:**
  - Ejecutable (Windows): https://drive.google.com/drive/u/1/my-drive
  - Video de la partida: https://drive.google.com/file/d/1A4e1V8Fy5_os3LCukgQ0VyDZyCUojx4t/view?usp=drive_link

## Cómo ejecutar

**Con el ejecutable:** descomprime el ZIP completo (no muevas el `.exe` solo) y abre `SimulacroFICCT.exe`. Para cerrarlo usa `Alt + F4`.

**Desde Unity:** clona el repositorio, ábrelo con Unity Hub usando la versión 6000.4.9f1, abre la escena `Assets/Scenes/Escenario` y pulsa Play. La primera apertura tarda varios minutos porque Unity reimporta todo.

## Controles

| Acción | Tecla |
|---|---|
| Moverse | `W` `A` `S` `D` |
| Mirar | Ratón |
| Correr | `Shift` |
| Agacharse (mantener) | `Ctrl` o `C` |
| Interactuar (guiar a un herido, recoger extintor, activar alarma) | `E` |
| Rociar el extintor (mantener) | Clic izquierdo |
| Reiniciar tras el resultado | `R` |

## Cómo se juega

1. Empiezas en el **piso 2**. A los pocos segundos suena la alarma y comienza la emergencia.
2. Debes **llegar al patio** (punto de encuentro) antes de que el fuego o el humo acaben con tu vida.
3. Mientras evacúas puedes cumplir misiones y apagar fuegos pequeños.
4. Al terminar aparece la pantalla de resultados. Con `R` se reinicia.

## Misiones

- **Rescatar a 3 personas heridas.** Hay personas desorientadas que se quedan quietas hasta que el jugador las guía. Míralas a corta distancia y pulsa `E`: te siguen y, al acercarse al patio, evacúan solas.
- **Activar un pulsador de alarma.** Hay un pulsador en cada piso (1 a 4). Acércate, míralo y pulsa `E`.
- **Opcional:** recoger un extintor (`E` cerca de él) y apagar fuegos pequeños.

El simulacro es **exitoso** si llegas al patio con vida y rescataste a los 3 heridos. Si mueres, o llegas sin haberlos rescatado, es un **fracaso**. La pantalla final muestra el tiempo de evacuación, las personas salvadas, los heridos rescatados y las misiones cumplidas.

## Dónde está cada requerimiento

> Los scripts del juego están en `Assets/Scripts/Emergencia/`. Los scripts que arman la escena están en `Assets/Editor/` y se usan desde el menú **FICCT** de Unity.

### 1. Ambiente de la FICCT

| Requisito | Dónde está |
|---|---|
| Edificio de 4 pisos más planta baja, aulas, laboratorio, escaleras y patio | Escena `Escenario`, objeto `EdificioFICCT`. Generado con `Assets/Editor/GeneradorEdificio.cs` (menú **FICCT → Generar edificio**) y completado con `ColocadorInterior.cs` y `AjustadorEdificio.cs` |
| Dos salidas, una de emergencia | La salida principal de planta baja y la escalera de emergencia exterior; la escalera interior es la segunda ruta |
| Colisiones coherentes | Colliders de los prefabs de pared y piso; `Assets/Scripts/LimiteEscenario.cs` devuelve al jugador al inicio si sale del escenario |
| NavMesh del edificio | Componente NavMesh Surface en `EdificioFICCT` (paquete AI Navigation) |

### 2. Personas en movimiento

| Requisito | Dónde está |
|---|---|
| 20 personas con NavMesh, repartidas por pisos | Objeto `Personas` (5 por piso del 1 al 4), creado con `ColocadorEmergencia.cs` (menú **FICCT → Crear 20 personas**) |
| Actividad antes de la alarma | `PersonaEvacuando.cs` (estado Actividad: caminan entre los puntos de `PuntoRuta.cs` de su piso y esperan) |
| Evacuación al sonar la alarma | `GestorEmergencia.cs` llama a `PersonaEvacuando.Evacuar()` en todas |
| Variación de velocidad y ruta | `PersonaEvacuando.cs`: velocidades sorteadas por persona y puntos de paso aleatorios |
| Persona desorientada | `PersonaEvacuando.cs` (estado Quieta) hasta que el jugador la guía con `E` |

### 3. Misiones extra

| Requisito | Dónde está |
|---|---|
| Salvar 3 personas con `E` | `InteractuarJugador.cs` llama a `PersonaEvacuando.Guiar()`; la persona sigue al jugador (estado Siguiendo) y luego evacúa |
| Misión extra: pulsador de alarma | `Pulsador.cs` (objetos `Marcador_Alarma*`) |
| Pantalla de resultados con reinicio | `GestorResultados.cs`: tiempo, personas salvadas, heridos rescatados, misiones y éxito o fracaso; `R` reinicia |

### 4. Nuevas implementaciones

| Requisito | Dónde está |
|---|---|
| 4.1 Extintor con raycast y partículas | `Extintor.cs` (raycast desde la cámara y partículas del objeto `Chorro`), `ExtintorRecogible.cs`, `Fuego.cs` (fuegos pequeños se apagan; los grandes no) |
| 4.2 Propagación de fuego y humo | `PropagadorFuego.cs` (corrutinas: enciende fuegos nuevos y hace crecer los que no se apagan), `HumoAmbiente.cs` y `ZonaHumo.cs` (el humo baja de piso con el tiempo), `SaludJugador.cs` (pierde vida más rápido de pie que agachado), `ControladorPrimeraPersona.cs` (agacharse) |
| 4.3 Ruta bloqueada con NavMeshObstacle | `RutaBloqueada.cs`: un derrumbe con `NavMeshObstacle` con **Carve** cae sobre la escalera interior, caen escombros menores en otros pisos y `PersonaEvacuando.Recalcular()` rehace las rutas |
| 4.4 Señalización e iluminación de emergencia | Shader Graph `Assets/Materiales/SG_SenalSalida` y material `SenalSalida` (estados normal, emergencia y bloqueada), `SenalSalida.cs`, `SenalizacionEmergencia.cs` (apaga las luces normales, enciende las rojas y pone los carteles en emergencia) |

## Estructura del repositorio

```
Assets/
  Editor/              Scripts de editor (menú FICCT) que arman la escena
  Materiales/          Materiales y Shader Graph de las señales
  Prefabs/             Paredes, pisos, persona, fuego, marcadores
  Scenes/Escenario     Escena principal
  Scripts/             Controlador del jugador y límite del escenario
  Scripts/Emergencia/  Lógica de la emergencia
```

## Base del proyecto

El proyecto parte de la base construida en clase (jugador en primera persona, fuego, humo ambiental, luces de alarma y una persona con NavMesh). Sobre esa base se añadió todo lo descrito arriba.
