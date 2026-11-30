# Nivel 1: La Bocamina (guía de armado en Unity)

Unity 6 (6000.3), URP, Input System. Un solo escenario fijo: la imagen cabe en una pantalla, así que **la cámara no se mueve**.

## 1. Importar la imagen
1. Crea la carpeta `Assets/_Project/Art/` y mete el PNG del nivel 1 (el que muestra el altar del Tío, el túnel, el generador y la jaula). Renómbralo `Nivel1_Bocamina.png`.
2. Selecciónalo en Unity y en el Inspector:
   - Texture Type: **Sprite (2D and UI)**
   - Pixels Per Unit: **100**
   - Mesh Type: **Full Rect**
   - Compression: **None**
   - Clic en **Apply**.

> Los nombres de tus 3 archivos no coinciden con los niveles. Renómbralos: el del altar con generador = Nivel1, el del campamento = Nivel2, el del trono = Nivel3.

## 2. Escena
1. File > New Scene > **Basic (URP)**. Guárdala como `Assets/_Project/Scenes/Nivel1.unity`.
2. **Main Camera**: Position `(0, 0, -10)`, Projection **Orthographic**, Size **4.705**, Background negro.
3. Arrastra el sprite a la escena. Position `(0, 0, 0)`. Nómbralo `Fondo`.
4. **Directional Light**: Rotation `(30, 0, 0)`, Intensity 1.2, color cálido. Sirve para iluminar el modelo 3D (el fondo no la necesita).

Con Size 4.705 y PPU 100, la imagen llena la pantalla y 1 unidad de Unity = 100 píxeles. Todas las coordenadas de abajo están en unidades.

## 3. Jugador (modelo 3D escaneado)
Jerarquía:

```
Jugador            (Position 1, -3.3, -1)  + Rigidbody2D + CircleCollider2D + PlayerController2D
└─ Inclinacion     (Rotation X = -55)
   └─ Giro         (el script lo rota; Rotation 0,0,0)
      └─ Modelo3D  (tu modelo escaneado)
```

- **Rigidbody2D**: Body Type Dynamic, Gravity Scale 0 (el script también lo fuerza).
- **CircleCollider2D**: Radius 0.25, Offset `(0, -0.3)` (a la altura de los pies).
- **PlayerController2D**: arrastra `Giro` al campo *Giro*.
- Escala del modelo: que mida unas **1.4 unidades** de alto. Ajusta a ojo.
- La inclinación de -55° hace que el modelo se vea "desde arriba" como el fondo. Si se ve muy parado o muy plano, prueba entre -45 y -65.
- Si el modelo camina de espaldas, pon `Correccion Giro = 180` en el script.
- Z = -1 hace que el modelo se dibuje delante del fondo.

Controles: **WASD / flechas** para moverse, **E** para interactuar, **H** quita 10 de vida (solo para probar; bórralo al final).

## 4. Colisiones (paredes y objetos)
Crea un vacío `Colisiones` y dentro hijos con **BoxCollider2D** (Is Trigger **desactivado**). Valores aproximados, ajústalos viendo la ventana Scene:

| Objeto | Centro (x, y) | Tamaño |
|---|---|---|
| Rocas superiores / techo | (0, 3.2) | (17, 3.0) |
| Altar del Tío | (-3.15, 1.3) | (1.7, 1.2) |
| Barril + palet (arriba izq.) | (-5.1, 1.05) | (1.5, 1.5) |
| Generador | (-1.5, -1.4) | (1.1, 1.3) |
| Cobertizo de chapa | (-6.5, -1.6) | (3.0, 2.9) |
| Caja izquierda | (-4.6, -2.0) | (0.9, 0.9) |
| Caja abajo izq. | (-4.1, -3.3) | (1.1, 1.1) |
| Rocas abajo izq. | (-6.3, -3.8) | (2.2, 2.0) |
| Rocas derecha arriba | (3.3, 1.2) | (2.0, 1.8) |
| Caja derecha | (2.95, -0.15) | (0.8, 0.9) |
| Caja derecha abajo | (3.94, -3.9) | (0.9, 1.0) |
| Borde izquierdo | (-8.8, 0) | (1, 10) |
| Borde derecho | (8.8, 0) | (1, 10) |
| Borde inferior | (0, -5.2) | (18, 1) |

El jugador puede caminar sobre los rieles y la jaula (no los bloquees).

## 5. Objetos interactivos
Cada uno es un vacío con **BoxCollider2D con Is Trigger activado** + su script. El trigger es un poco más grande que el objeto sólido para poder activarlo desde cerca.

| Objeto | Script | Centro | Tamaño trigger | Configuración |
|---|---|---|---|---|
| Bidón (el rojo junto al generador) | `Recogible` | (-2.2, -1.85) | (0.8, 0.8) | Tipo: Bidon, Aviso: "E - Recoger bidón" |
| Generador | `Generador` | (-1.5, -1.4) | (1.8, 2.0) | Aviso: "E - Arrancar generador". En *Activar al encender* pon un objeto de luz (ver abajo) |
| Jaula | `Jaula` | (5.9, -0.6) | (2.6, 2.4) | Aviso: "E - Usar la jaula", Escena siguiente: `Nivel2` |
| Altar del Tío | `PuntoMensaje` | (-3.15, 1.1) | (2.4, 1.8) | Texto: "Un cigarro encendido. Se supone que nadie ha entrado en años." |
| Coca | `Recogible` | (-3.4, 0.1) | (0.8, 0.8) | Tipo: Coca |
| Alcohol | `Recogible` | (2.95, -1.0) | (0.8, 0.8) | Tipo: Alcohol |
| Cigarros | `Recogible` | (3.0, -3.4) | (0.8, 0.8) | Tipo: Cigarros |

Los recogibles son invisibles (solo trigger). Si quieres que se vean, agrégales un Sprite pequeño o un círculo brillante.

**Luz del generador (cambio en tiempo real):** crea un objeto con un **Sprite** circular naranja semitransparente (GameObject > 2D Object > Sprites > Circle) sobre la jaula, con Z = -0.5, y déjalo **desactivado**. Arrástralo al campo *Activar al encender* del Generador. Al arrancar el generador se enciende solo.

## 6. HUD (vida, ofrendas, mensajes)
1. GameObject > UI > **Canvas** (Screen Space Overlay). Si Unity pide *Import TMP Essentials*, acepta.
2. Dentro crea 4 textos **TextMeshPro - Text**:
   - `TextoVida` (arriba izquierda)
   - `TextoOfrendas` (debajo de la vida)
   - `TextoAviso` (centro abajo, para "E - Interactuar")
   - `TextoMensaje` (centro, tamaño grande)
3. Agrega el script `HudNivel` al Canvas y arrastra los 4 textos a sus campos.

## 7. Cambio de pantalla
1. Crea una escena vacía `Nivel2` (File > New Scene > Basic (URP)) y guárdala en `Assets/_Project/Scenes/`. Por ahora es solo para probar.
2. File > Build Profiles > Scene List: agrega `Nivel1` y `Nivel2` (arrástralas).
3. `Transicion` no hay que ponerla en la escena: se crea sola al llamar `Transicion.Ir("Nivel2")`.

## 8. Cómo probar (orden del nivel)
1. Camina hasta el altar y presiona E: lee el mensaje.
2. Intenta usar el generador sin bidón: avisa que no hay combustible.
3. Recoge el bidón, arranca el generador: se enciende la luz.
4. Recoge las 3 ofrendas (el contador sube).
5. Presiona H un par de veces: la vida baja en vivo.
6. Camina a la jaula, presiona E: fundido a negro y carga `Nivel2`.

## Pendiente de este nivel
- Linterna con cono de luz (la dejamos para el nivel 2, donde aparece la Sombra).
- Daniel como acompañante que te sigue.
- Sonidos: generador, pasos, ambiente.
