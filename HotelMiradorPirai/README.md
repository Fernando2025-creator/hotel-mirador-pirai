# Hotel Mirador del Piraí — Reserva de habitaciones

Aplicación web ASP.NET Core MVC para registrar y consultar reservas de habitaciones del **Hotel Mirador del Piraí**. Fue desarrollada como solución de la **Valoración 01 · Caso 5** de Programación IV (UPDS).

## Funcionalidades

- Formulario de nueva reserva con todos los campos solicitados:
  - Huésped (3 a 60 caracteres).
  - Tipo de documento (Cédula o Pasaporte) y número de documento.
  - Correo electrónico con formato válido.
  - Tipo de habitación: Simple (1 persona, Bs 180), Doble (2 personas, Bs 260) o Familiar (5 personas, Bs 420).
  - Cantidad de personas (1 a 5, sin superar la capacidad de la habitación).
  - Fecha de entrada (desde hoy) y fecha de salida (posterior, máximo 30 noches).
- Validaciones en el navegador y en el servidor. Los mensajes aparecen junto a cada campo y, si hay errores, se conserva lo escrito.
- Listado con huésped, habitación, entrada, salida, noches y total.
- Las reservas cuya entrada es el día de hoy se identifican con el texto e ícono **“Entra hoy”**, además del resaltado.
- Filtro por tipo de habitación y totales al pie del listado.
- Diseño adaptable: formulario en una sola columna en celular (375 px), botones grandes y teclados adecuados (numérico, correo, fecha). En escritorio el listado se muestra como tabla y en móvil como tarjetas.
- Patrón PRG (Post-Redirect-Get) para evitar reservas duplicadas al recargar.

## Tecnologías

- ASP.NET Core MVC (.NET 11)
- C#, Razor y CSS propio (sin dependencias externas ni CDN)
- JavaScript sin librerías para las validaciones dinámicas del formulario
- Repositorio en memoria (singleton)

## Cómo ejecutar

Requisitos: [.NET SDK 11](https://dotnet.microsoft.com/download).

```bash
cd HotelMiradorPirai
dotnet run
```

Luego abre la dirección que muestre la terminal (por ejemplo `http://localhost:5131`).

## Almacenamiento

La consigna permite guardar los datos en memoria, en sesión o en una base de datos. Esta solución usa un **repositorio en memoria registrado como singleton**:

- Todas las personas que acceden a la misma aplicación ven las mismas reservas.
- Las reservas se pierden cuando se detiene o reinicia la aplicación.
- No requiere configurar bases de datos ni motores externos.

## Estructura del proyecto

```text
HotelMiradorPirai/
├── Controllers/ReservasController.cs   # Listado, filtro, formulario y guardado
├── Models/
│   ├── Reserva.cs                      # Modelo y validaciones básicas
│   ├── ReservaValidador.cs             # Reglas de servidor entre campos
│   ├── HabitacionCatalogo.cs           # Precios y capacidades oficiales
│   ├── DocumentosCatalogo.cs           # Tipos de documento
│   ├── Formato.cs                      # Fechas y montos en bolivianos
│   └── ListadoReservasViewModel.cs     # Datos del listado
├── Repositories/
│   ├── IReservaRepository.cs
│   └── ReservaRepository.cs            # Almacenamiento en memoria
├── Views/Reservas/
│   ├── Index.cshtml                    # Listado adaptable
│   └── Crear.cshtml                    # Formulario de reserva
├── wwwroot/css/site.css                # Estilos adaptables
└── wwwroot/js/reserva-form.js          # Validaciones y ayudas en el navegador
```

## Decisiones de usabilidad

1. Los campos se agruparon en **Datos del huésped** y **Datos de la estadía**, siguiendo el orden natural de una reserva.
2. Los mensajes de error indican qué ocurrió y cómo corregirlo, por ejemplo: “La cantidad de personas no puede superar la capacidad de la habitación Simple (máximo 1 persona).”
3. En celular todos los campos quedan en una columna, los botones ocupan todo el ancho y miden al menos 48 px, y cada campo usa el teclado correspondiente.
4. Al pasar de escritorio a celular, las filas dobles del formulario se apilan, los botones se vuelven verticales y el listado cambia de tabla a tarjetas.
