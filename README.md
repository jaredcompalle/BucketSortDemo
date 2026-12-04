# BucketSortDemo

Demostración interactiva del algoritmo **Bucket Sort** en C# con Windows Forms. Permite comparar las dos formas de repartir los datos en cubetas, **claves uniformes** (*uniform keys*) y **claves enteras** (*integer keys*), con enteros, decimales y palabras, y ver el algoritmo funcionar de tres maneras:

- Ordenando y mostrando el resultado y las cubetas.
- Con una **animación paso a paso** de velocidad ajustable.
- Con **mediciones de rendimiento** de 1,000 a 2,000,000 de datos, comparadas contra `Array.Sort`.

El proyecto parte de la función `BucketSortUniformKeys` y la generaliza a varios tipos de dato y a los dos modos de clave.

---

## Contenido

1. [Requisitos y ejecución](#requisitos-y-ejecución)
2. [Cómo funciona el algoritmo](#cómo-funciona-el-algoritmo)
3. [Claves uniformes y claves enteras](#claves-uniformes-y-claves-enteras)
4. [Guía de la interfaz](#guía-de-la-interfaz)
5. [Casos: mejor, promedio y peor](#casos-mejor-promedio-y-peor)
6. [Animación](#animación)
7. [Mediciones de rendimiento](#mediciones-de-rendimiento)
8. [Estructura del código](#estructura-del-código)
9. [Límites y detalles importantes](#límites-y-detalles-importantes)
10. [Solución de problemas](#solución-de-problemas)

---

## Requisitos y ejecución

| Requisito | Detalle |
|---|---|
| Sistema operativo | Windows (Windows Forms) |
| SDK | .NET 8 SDK o superior |
| Editor (opcional) | Visual Studio 2022 con la carga de trabajo «Desarrollo de escritorio con .NET» |

**Con Visual Studio:** abre `BucketSortDemo.csproj`, compila con `Ctrl + Mayús + B` y ejecuta con `F5`.

**Con la terminal**, dentro de la carpeta del proyecto:

```
dotnet run
```

El archivo `.csproj` desactiva la compilación por niveles (`TieredCompilation`) y la recolección de basura concurrente (`ConcurrentGarbageCollection`). Es a propósito: hace que las mediciones sean más estables.

---

## Cómo funciona el algoritmo

Bucket Sort reparte los datos en «cubetas», ordena cada cubeta por separado y luego junta las cubetas en orden. La implementación está en `BucketSorter<T>` (`BucketSorter.cs`) y usa conteo, por lo que **no crea una lista por cubeta**. Estos son sus pasos:

| # | Paso | Código |
|---|---|---|
| 1 | Calcular la clave numérica de cada dato, y el mínimo y el máximo | `_keys[i] = key(array[i]);` |
| 2 | Calcular la cantidad de cubetas según el modo de claves | `bucketCount = ...` |
| 3 | Calcular el índice de cubeta de cada dato | `b = ...` |
| 4 | Contar cuántos datos van a cada cubeta | `_idx[i] = b; _start[b + 1]++;` |
| 5 | Sumar los conteos: posición inicial de cada cubeta | `_start[b + 1] += _start[b];` |
| 6 | Colocar cada dato en su cubeta, dentro del arreglo auxiliar | `_tmp[_pos[_idx[i]]++] = array[i];` |
| 7 | Ordenar cada cubeta que tenga más de un dato | `Array.Sort(_tmp, s, len, comparer);` |
| 8 | Si es descendente, invertir; copiar el resultado al arreglo original | `Array.Reverse(...)`, `Array.Copy(...)` |

Otras características de la implementación:

- **Genérica:** funciona con cualquier tipo `T`. Recibe una función que convierte cada dato en una clave numérica (`Func<T, double>`) y un comparador (`IComparer<T>`) para ordenar dentro de cada cubeta.
- **Buffers reutilizables:** una misma instancia de `BucketSorter<T>` reutiliza sus arreglos de trabajo entre llamadas. Así, al medir, no se cuenta el costo de reservar memoria.
- **Estadísticas:** cada ejecución devuelve cuántas cubetas se crearon, cuántas tienen datos, el tamaño de la mayor y un costo estimado.

### Ejemplo con 5 datos: `29, 3, 17, 8, 22`

El mínimo es 3, el máximo es 29 y el rango es 26.

| | Claves uniformes | Claves enteras |
|---|---|---|
| Cubetas | n = 5 | ⌊29⌋ − ⌊3⌋ + 1 = 27 |
| Índice de cada dato | ⌊(x − 3) / 26 × 4⌋ → 4, 0, 2, 0, 2 | x − 3 → 26, 0, 14, 5, 19 |
| Cubetas con datos | 0: `3, 8` · 2: `17, 22` · 4: `29` | 0: `3` · 5: `8` · 14: `17` · 19: `22` · 26: `29` |
| Resultado | `3, 8, 17, 22, 29` | `3, 8, 17, 22, 29` |

---

## Claves uniformes y claves enteras

| | Claves uniformes | Claves enteras |
|---|---|---|
| Cantidad de cubetas | `n` (cantidad de datos); 1 si todos son iguales | `⌊max⌋ − ⌊min⌋ + 1` |
| Índice | `⌊(x − min) / (max − min) × (n − 1)⌋` | `⌊x⌋ − ⌊min⌋` |
| Idea | Reparte según la posición del dato dentro del rango | Una cubeta por cada valor entero |
| Ideal cuando | Los datos están repartidos de forma pareja | El rango de valores es pequeño |
| Riesgo | Un valor muy lejano amontona a los demás en una cubeta | Un rango enorme crea millones de cubetas vacías |

El símbolo `⌊ ⌋` es la función piso: el entero más cercano hacia abajo, igual que `Math.Floor`. Por ejemplo, ⌊2.7⌋ = 2.

### La clave de cada tipo de dato

| Tipo | Clave en modo uniforme | Clave en modo entero | Comparador dentro de la cubeta |
|---|---|---|---|
| Enteros | El propio número | El propio número (se toma su parte entera) | `Comparer<long>.Default` |
| Decimales | El propio número | El propio número (se toma su parte entera) | `Comparer<double>.Default` |
| Palabras | Las 3 primeras letras, sin distinguir mayúsculas, como fracción en base 65536 (`KeyHelpers.WordKey`) | Código de la primera letra, sin distinguir mayúsculas (`KeyHelpers.WordFirstCharKey`) | `StringComparer.OrdinalIgnoreCase` |

La clave de las palabras solo decide **a qué cubeta** va cada una. El orden final dentro de la cubeta lo da la palabra completa, por eso el resultado es correcto aunque varias palabras compartan inicio.

---

## Guía de la interfaz

Todo está en una sola ventana. Si la ventana es pequeña, aparece una barra de desplazamiento vertical.

### Fila de controles principal

| Control | Función |
|---|---|
| **Datos** | Tipo de dato: Enteros, Decimales o Palabras. Al cambiarlo se generan datos nuevos. |
| **Claves** | Modo de claves: Uniformes o Enteras. Debajo se muestra su fórmula. |
| **Ascendente / Descendente** | Dirección del orden. |
| **Cantidad aleatoria** | Cuántos datos genera «Generar aleatorio» (de 2 a 20,000). |
| **Ordenar** | Ordena lo que hay en el cuadro de entrada, sin animar. |
| **Generar aleatorio** | Rellena el cuadro de entrada con datos aleatorios. |
| **Limpiar** | Borra entrada, resultado y textos. |

### Cuadros de texto

- **Datos de entrada:** puedes escribir los tuyos. Se separan con comas, punto y coma, espacios o saltos de línea. Los decimales se escriben **con punto** (`3.14`).
- **Resultado ordenado:** muestra el arreglo ya ordenado.
- **Cubetas con datos:** lista de las cubetas con datos y su contenido, producida por el botón **Ordenar**.

### Línea de información

Tras ordenar, aparece una línea con: cantidad de elementos, modo de claves, cubetas totales y con datos, tamaño de la cubeta mayor, operaciones estimadas, orden y tiempo en milisegundos.

### Generación de datos aleatorios

| Tipo | Valores generados |
|---|---|
| Enteros | De −cantidad a 2 × cantidad |
| Decimales | De −cantidad a 2 × cantidad, con 2 decimales |
| Palabras | Una lista de 30 palabras en español si la cantidad es 30 o menos; con más datos, palabras de letras aleatorias |

---

## Casos: mejor, promedio y peor

Los botones **Mejor caso**, **Caso promedio** y **Peor caso** generan 20 datos que provocan ese caso para el tipo y el modo de claves elegidos, los ordenan y muestran una explicación debajo. Estos mismos casos se usan en las mediciones, con el tamaño que elijas.

| Modo | Mejor caso | Peor caso |
|---|---|---|
| **Uniformes** | Datos equiespaciados: cerca de 1 por cubeta, O(n) | Datos juntos y un valor atípico muy lejano: casi todo cae en una cubeta, O(n log n) |
| **Enteras** | Rango parecido a n: cerca de 1 por cubeta, O(n) | Enteros: rango enorme con millones de cubetas casi vacías, O(n + rango). Decimales: todos con la misma parte entera. Palabras: casi todas con la misma inicial. |

Si el rango del modo enteras supera 2,000,000 de cubetas, el programa avisa y sugiere usar claves uniformes.

---

## Animación

Muestra cómo se ordenan los datos, operación por operación, con las mismas fórmulas del algoritmo real.

| Control | Función |
|---|---|
| **▶ Animar** | Construye la animación con los datos del cuadro de entrada y la inicia. |
| **Pausa / Continuar** | Detiene y reanuda la animación. |
| **Paso ▶\|** | Avanza un solo paso (pausa la animación). |
| **■ Detener** | Cancela la animación y limpia el panel. |
| **Velocidad** | De 1 (2 segundos por paso) a 10 (8 milisegundos por paso). Se puede cambiar mientras corre. |

El panel tiene tres franjas:

1. **Datos:** cada dato se escanea para calcular su clave, el mínimo y el máximo. Los datos ya colocados se atenúan.
2. **Cubetas:** cada dato vuela a su cubeta. Un texto sobre el panel muestra la cuenta de su índice y la casilla `tmp[...]` donde cae.
3. **Salida:** primero se ordenan las cubetas con más de un dato (se resaltan mientras cambia su orden), y luego los datos pasan uno por uno a la salida.

Notas:

- Se animan **hasta 200 datos**. Con más, el programa avisa; usa «Ordenar» o baja la cantidad. Para leer bien el panel, conviene usar unos 40 datos o menos.
- Si hay más de 40 cubetas (por ejemplo, claves enteras con un rango amplio), solo se dibujan las que reciben datos y el título indica cuántas hay en total.
- Al terminar, el resultado queda en el cuadro «Resultado ordenado».

---

## Mediciones de rendimiento

Compara el tiempo de Bucket Sort con el de `Array.Sort` para cada caso.

1. Elige el tipo de dato, el modo de claves y el orden.
2. Elige **N** en «Medición con N =» (de 1,000 a 2,000,000; empieza en 50,000).
3. Pulsa **Medir mejor**, **Medir promedio**, **Medir peor** o **Medir los 3 casos**.
4. Cada medición agrega una fila a la tabla. Las filas son verdes (mejor), amarillas (promedio) o rojas (peor). **Limpiar tabla** la vacía.

La medición corre en segundo plano, así que la ventana no se congela.

### Columnas de la tabla

| Columna | Significado |
|---|---|
| Datos / Claves / Caso / N / Orden | Configuración de la medición |
| Bucket Sort (ms) | Tiempo de Bucket Sort |
| Array.Sort (ms) | Tiempo de `Array.Sort` con los mismos datos |
| Cubetas | Cubetas creadas |
| Con datos | Cubetas que recibieron al menos un dato |
| Cubeta mayor | Tamaño de la cubeta más grande. Es la mejor pista de qué caso es: cercano a 1 en el mejor, cercano a N en el peor. |
| Operaciones (est.) | Costo teórico: `n + cubetas + Σ len · log₂(len)`. No depende de la máquina ni del ruido de medición. |
| Ordenado | «Sí» si el resultado coincide con el de `Array.Sort` (se invierte si es descendente) |

### Cómo se mide

- Antes de medir se hace un calentamiento (3 corridas si N ≤ 100,000; 1 si es mayor) para que el compilador JIT ya haya optimizado el código y los buffers estén reservados.
- Se toma el **mejor tiempo** de varias repeticiones: 10 si N ≤ 100,000, 5 si N ≤ 500,000 y 3 si es mayor.
- La copia de los datos y la limpieza de memoria (`GC.Collect`) quedan **fuera** del cronómetro.

### Qué esperar

- **`Array.Sort` puede ser más rápido que Bucket Sort** en milisegundos. Es normal: está muy optimizado y en una demostración como esta Bucket Sort paga pasadas extra sobre los datos. Lo que sí debe verse es cómo cambia el costo entre el mejor, el promedio y el peor caso.
- Con N muy pequeño (por ejemplo, 1,000) los tiempos son de microsegundos y pueden tener ruido. Para esos casos fíjate en «Cubeta mayor» y «Operaciones (est.)».
- Con N cercano a 2,000,000 el consumo de memoria puede llegar a cientos de MB.

---

## Estructura del código

```
BucketSortDemo/
├── BucketSortDemo.csproj     Proyecto .NET 8 (Windows Forms)
├── Program.cs                Punto de entrada
├── MainForm.cs               Lógica de la ventana: eventos, ordenar, casos, animación, mediciones
├── MainForm.Designer.cs      Controles de la ventana (visibles en el diseñador de Visual Studio)
├── BucketSorter.cs           Algoritmo: BucketSorter<T>, KeyMode, KeyHelpers, Config, resultados
├── Generador.cs              Generadores de mejor/promedio/peor caso y la clase Medicion
└── Animacion.cs              Pasos de la animación (AnimBuilder) y el panel que los dibuja (VizPanel)
```

### Clases principales

| Clase | Archivo | Función |
|---|---|---|
| `BucketSorter<T>` | `BucketSorter.cs` | Algoritmo de ordenamiento por conteo, genérico y con buffers reutilizables |
| `KeyMode` | `BucketSorter.cs` | Enumeración `Uniform` / `Integer` |
| `KeyHelpers` | `BucketSorter.cs` | Claves de las palabras (`WordKey` y `WordFirstCharKey`) |
| `Config` | `BucketSorter.cs` | Constante `MaxBuckets` = 2,000,000 |
| `SortResult<T>` | `BucketSorter.cs` | Estadísticas de una ejecución: cubetas, cubeta mayor, costo estimado |
| `Generador` | `Generador.cs` | Genera datos para cada caso, tipo y modo |
| `Caso`, `Medicion` | `Generador.cs` | El caso (mejor, promedio, peor) y una fila de la tabla de mediciones |
| `AnimBuilder`, `AnimPlan`, `AnimStep` | `Animacion.cs` | Recorre el algoritmo y registra cada operación para reproducirla |
| `VizPanel` | `Animacion.cs` | Control que dibuja datos, cubetas, salida y el dato en vuelo |

### Usar el algoritmo en otro proyecto

Copia `BucketSorter.cs` y llámalo así:

```csharp
long[] datos = { 29, 3, 17, 8, 22 };

var sorter = new BucketSorter<long>();
SortResult<long> r = sorter.Sort(
    datos,
    x => (double)x,              // clave numérica de cada dato
    Comparer<long>.Default,      // comparador dentro de cada cubeta
    descending: false,
    mode: KeyMode.Uniform);      // o KeyMode.Integer

// 'datos' queda ordenado en el mismo arreglo
```

El parámetro opcional `collectBuckets` en `false` evita guardar el contenido de las cubetas, útil si solo quieres ordenar o medir.

---

## Límites y detalles importantes

- **Claves enteras:** el máximo es 2,000,000 de cubetas (`Config.MaxBuckets`). Con un rango mayor se lanza un aviso.
- **Decimales:** se leen con punto y cultura invariante. Se rechazan `NaN` e infinitos.
- **Palabras:**
  - Se comparan sin distinguir mayúsculas y por código Unicode (`OrdinalIgnoreCase`). Una palabra con acento, como «Árbol», queda después de «zorro».
  - En modo uniforme solo se usan las 3 primeras letras para repartir, y en modo entero solo la inicial.
- **Animación:** hasta 200 datos.
- **Cantidad aleatoria:** hasta 20,000 datos.
- **Mediciones:** de 1,000 a 2,000,000 de datos.
- **Peor caso:** como cada cubeta se ordena con `Array.Sort`, el peor caso de Bucket Sort es O(n log n), no O(n²).
- **Complejidad:** el mejor caso es O(n). El espacio extra es O(n + cubetas).

---

## Solución de problemas

| Problema | Qué hacer |
|---|---|
| El diseñador aparece en blanco o marca error en `VizPanel` | Compila primero la solución (`Ctrl + Mayús + B`), cierra la pestaña del diseñador y vuelve a abrirla |
| Errores de «definición duplicada» al compilar | Verifica que no haya dos copias de `MainForm.Designer.cs` ni de otro archivo con nombres como `MainForm.Designer (1).cs` |
| Cambios que no se reflejan o errores raros después de reemplazar archivos | Borra las carpetas `bin` y `obj` y compila de nuevo |
| «El rango de claves enteras necesita ... cubetas» | Usa claves uniformes para esos datos, o reduce el rango |
| «Dato inválido» al ordenar | Revisa los datos de entrada: los decimales llevan punto y no se aceptan letras en enteros o decimales |
| La animación no inicia | Revisa que haya datos en el cuadro de entrada y que no pasen de 200 |
| Out of memory al medir | Baja el N en «Medición con N =» |
