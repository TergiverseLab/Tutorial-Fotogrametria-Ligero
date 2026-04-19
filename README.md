# Tutorial Fotogrametría — Unity 2022.3

Proyecto Unity ultraligero preparado para trabajar con modelos de fotogrametría de Polycam.

## Requisitos

- Unity **2022.3.62f3** (instalar exactamente esta versión desde Unity Hub)
- Para Gaussian Splatting (PLY):
  - Windows: GPU compatible con **DirectX 12**
  - Mac: GPU compatible con **Metal** (cualquier Mac desde 2015 aprox)

## Contenido

- **FirstPersonKit** — Player de Molleindustria (caminar en primera persona)
- **GLTFUtility** — Importador de archivos .GLB y .GLTF
- **Gaussian Splatting** (package) — Renderizador de archivos .PLY
- **SimpleZoneTrigger.cs** — Script para crear zonas con subtítulos + audio

## Cómo abrirlo

1. Descarga/clona este repositorio
2. Unity Hub → **Add → Add project from disk** → selecciona esta carpeta
3. La primera apertura tarda 3-5 minutos (descarga Newtonsoft.Json y compila)
4. NO cierres Unity aunque parezca colgado

## Workflow Fotogrametría con Polycam

### Para modelos GLB
1. En Polycam exporta tu escaneo como **GLB**, calidad **Medium**, texture size **2048**
2. Arrastra el archivo `.glb` a `Assets/Fotogrametria_Modelos/`
3. Se crea un **prefab** (cubo azul)
4. Arrastra el prefab a la escena
5. Clic derecho en el objeto → **Prefab → Unpack Completely** (para poder editarlo)
6. Ajusta tamaño en el Inspector (Scale)

### Para PLY (Gaussian Splatting)
1. En Polycam exporta como **PLY** (Gaussian Splat)
2. Arrastra el `.ply` a `Assets/Fotogrametria_Modelos/`
3. Menú **Tools → Gaussian Splats → Create GaussianSplatAsset**
4. Selecciona tu `.ply` como Input File
5. Calidad: **Very Low** o **Low** (suficiente para clase)
6. Pulsa **Create Asset**
7. Crea un GameObject vacío → Add Component → **Gaussian Splat Renderer**
8. Asigna el asset creado al campo **Asset**

## Zona con subtítulo + audio

1. Crea un GameObject vacío en la escena
2. Add Component → **Box Collider** → marca **Is Trigger**
3. Add Component → **Simple Zone Trigger**
4. Configura:
   - **Subtitle UI**: arrastra un Text (UI Legacy) de tu Canvas
   - **Subtitle Lines**: añade líneas con el botón + (cada una con texto, duración y fades)
   - **Audio Clip**: arrastra tu archivo de audio
5. El jugador debe llamarse `player` o tener tag `Player` (el FirstPersonKit ya lo cumple)

## Problemas comunes

| Problema | Solución |
|---|---|
| Errores "wavebasic/waveballot" en Gaussian Splat | Player Settings → Graphics APIs → DirectX 12 primero (Windows) |
| GLB tarda 10+ minutos importando | Re-exporta con Texture Size 2048, no 4K |
| Sin texturas en GLB | Usa GLB, no GLTF separado |
| Error Mac al abrir | Ejecuta `xcode-select --install` en Terminal primero |
| 200+ errores de compilación | Newtonsoft.Json no se descargó, necesitas internet primera apertura |

## Créditos

- **FirstPersonKit**: Molleindustria / Expressive Environment
- **GLTFUtility**: Siccity (MIT License)
- **Gaussian Splatting**: Aras Pranckevičius (MIT License)
