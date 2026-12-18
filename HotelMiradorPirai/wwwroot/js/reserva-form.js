(function () {
    'use strict';

    const form = document.getElementById('reservaForm');
    if (!form) {
        return;
    }

    const statusBox = document.getElementById('formStatus');
    const roomSelect = form.querySelector('[data-room-select]');
    const roomHelp = form.querySelector('[data-room-help]');
    const summary = document.getElementById('staySummary');
    const nochesEl = summary ? summary.querySelector('[data-noches]') : null;
    const totalEl = summary ? summary.querySelector('[data-total]') : null;
    const detalleEl = summary ? summary.querySelector('[data-detalle]') : null;

    const campos = [
        'Huesped',
        'TipoDocumento',
        'NumeroDocumento',
        'Correo',
        'TipoHabitacion',
        'CantidadPersonas',
        'FechaEntrada',
        'FechaSalida'
    ];

    const tocados = new Set();
    let intentoEnvio = false;

    const MSJ = {
        huespedRequerido: 'Ingresa el nombre del huésped.',
        huespedCorto: 'El nombre del huésped debe tener al menos 3 caracteres.',
        huespedLargo: 'El nombre del huésped no puede superar los 60 caracteres.',
        tipoDocumento: 'Selecciona si el documento es Cédula o Pasaporte.',
        numeroRequerido: 'Ingresa el número de documento.',
        numeroLargo: 'El número de documento no puede superar los 30 caracteres.',
        correoRequerido: 'Ingresa el correo electrónico.',
        correoLargo: 'El correo electrónico no puede superar los 120 caracteres.',
        correoInvalido: 'Ingresa un correo válido, por ejemplo nombre@correo.com.',
        habitacionRequerida: 'Selecciona el tipo de habitación.',
        habitacionInvalida: 'Selecciona un tipo de habitación válido.',
        personasRequerida: 'Ingresa la cantidad de personas.',
        personasRango: 'La cantidad de personas debe estar entre 1 y 5.',
        entradaRequerida: 'Selecciona la fecha de entrada.',
        entradaPasada: 'La fecha de entrada debe ser hoy o una fecha posterior.',
        salidaRequerida: 'Selecciona la fecha de salida.',
        salidaPosterior: 'La fecha de salida debe ser posterior a la fecha de entrada.',
        salidaMaxima: 'La estadía no puede superar las 30 noches.'
    };

    function campo(nombre) {
        return form.elements.namedItem(nombre);
    }

    function errorDe(nombre) {
        return document.getElementById(nombre + '-error');
    }

    function mostrarError(nombre, mensaje) {
        const control = campo(nombre);
        const error = errorDe(nombre);
        const contenedor = control ? control.closest('.field') : null;

        if (error) {
            error.textContent = mensaje || '';
            error.classList.toggle('field-validation-error', Boolean(mensaje));
            error.classList.toggle('field-validation-valid', !mensaje);
        }

        if (control) {
            control.setAttribute('aria-invalid', mensaje ? 'true' : 'false');
        }

        if (contenedor) {
            contenedor.classList.toggle('has-error', Boolean(mensaje));
        }
    }

    // Fechas: se trabaja con marcas UTC calculadas a partir de año, mes y día para evitar
    // problemas de zona horaria o cambios de horario.
    function parsearFecha(valor) {
        if (!valor || !/^\d{4}-\d{2}-\d{2}$/.test(valor)) {
            return null;
        }

        const partes = valor.split('-').map(Number);
        const fecha = new Date(Date.UTC(partes[0], partes[1] - 1, partes[2]));

        if (fecha.getUTCFullYear() !== partes[0] ||
            fecha.getUTCMonth() !== partes[1] - 1 ||
            fecha.getUTCDate() !== partes[2]) {
            return null;
        }

        return fecha.getTime();
    }

    function hoyUTC() {
        const ahora = new Date();
        return Date.UTC(ahora.getFullYear(), ahora.getMonth(), ahora.getDate());
    }

    function aISO(marcaUTC) {
        const fecha = new Date(marcaUTC);
        const anio = fecha.getUTCFullYear();
        const mes = String(fecha.getUTCMonth() + 1).padStart(2, '0');
        const dia = String(fecha.getUTCDate()).padStart(2, '0');
        return anio + '-' + mes + '-' + dia;
    }

    function sumarDias(marcaUTC, dias) {
        return marcaUTC + dias * 86400000;
    }

    function diferenciaDias(entradaUTC, salidaUTC) {
        return Math.round((salidaUTC - entradaUTC) / 86400000);
    }

    function formatoMoneda(monto) {
        return 'Bs ' + String(Math.round(monto)).replace(/\B(?=(\d{3})+(?!\d))/g, '.');
    }

    function opcionHabitacion() {
        if (!roomSelect || !roomSelect.value) {
            return null;
        }

        const opcion = roomSelect.options[roomSelect.selectedIndex];
        if (!opcion || !opcion.dataset.capacidad) {
            return null;
        }

        return {
            nombre: roomSelect.value,
            capacidad: Number(opcion.dataset.capacidad),
            precio: Number(opcion.dataset.precio),
            descripcion: opcion.dataset.descripcion || ''
        };
    }

    function mensajeCapacidad(habitacion, cantidad) {
        const capacidadTexto = habitacion.capacidad === 1
            ? '1 persona'
            : habitacion.capacidad + ' personas';

        return 'La cantidad de personas no puede superar la capacidad de la habitación ' +
            habitacion.nombre + ' (máximo ' + capacidadTexto + ').';
    }

    // ---- Validaciones por campo (las mismas reglas se comprueban en el servidor) ----

    function validarHuesped() {
        const valor = (campo('Huesped').value || '').trim();
        if (!valor) {
            return MSJ.huespedRequerido;
        }
        if (valor.length < 3) {
            return MSJ.huespedCorto;
        }
        if (valor.length > 60) {
            return MSJ.huespedLargo;
        }
        return '';
    }

    function validarTipoDocumento() {
        const valor = campo('TipoDocumento').value;
        return valor === 'Cedula' || valor === 'Pasaporte' ? '' : MSJ.tipoDocumento;
    }

    function validarNumeroDocumento() {
        const valor = (campo('NumeroDocumento').value || '').trim();
        if (!valor) {
            return MSJ.numeroRequerido;
        }
        if (valor.length > 30) {
            return MSJ.numeroLargo;
        }
        return '';
    }

    function validarCorreo() {
        const valor = (campo('Correo').value || '').trim();
        if (!valor) {
            return MSJ.correoRequerido;
        }
        if (valor.length > 120) {
            return MSJ.correoLargo;
        }
        if (!/^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(valor)) {
            return MSJ.correoInvalido;
        }
        return '';
    }

    function validarTipoHabitacion() {
        const valor = roomSelect ? roomSelect.value : '';
        if (!valor) {
            return MSJ.habitacionRequerida;
        }
        if (!opcionHabitacion()) {
            return MSJ.habitacionInvalida;
        }
        return '';
    }

    function validarCantidadPersonas() {
        const crudo = (campo('CantidadPersonas').value || '').trim();
        if (!crudo) {
            return MSJ.personasRequerida;
        }

        const cantidad = Number(crudo);
        if (!Number.isInteger(cantidad) || cantidad < 1 || cantidad > 5) {
            return MSJ.personasRango;
        }

        const habitacion = opcionHabitacion();
        if (habitacion && cantidad > habitacion.capacidad) {
            return mensajeCapacidad(habitacion, cantidad);
        }

        return '';
    }

    function validarFechaEntrada() {
        const valor = campo('FechaEntrada').value;
        const fecha = parsearFecha(valor);

        if (!valor || fecha === null) {
            return MSJ.entradaRequerida;
        }
        if (fecha < hoyUTC()) {
            return MSJ.entradaPasada;
        }
        return '';
    }

    function validarFechaSalida() {
        const valor = campo('FechaSalida').value;
        const salida = parsearFecha(valor);

        if (!valor || salida === null) {
            return MSJ.salidaRequerida;
        }

        const entrada = parsearFecha(campo('FechaEntrada').value);
        if (entrada !== null) {
            if (salida <= entrada) {
                return MSJ.salidaPosterior;
            }
            if (diferenciaDias(entrada, salida) > 30) {
                return MSJ.salidaMaxima;
            }
        }

        return '';
    }

    const validadores = {
        Huesped: validarHuesped,
        TipoDocumento: validarTipoDocumento,
        NumeroDocumento: validarNumeroDocumento,
        Correo: validarCorreo,
        TipoHabitacion: validarTipoHabitacion,
        CantidadPersonas: validarCantidadPersonas,
        FechaEntrada: validarFechaEntrada,
        FechaSalida: validarFechaSalida
    };

    function validarYMostrar(nombre) {
        const mensaje = validadores[nombre]();
        mostrarError(nombre, mensaje);
        return !mensaje;
    }

    function actualizarEstadoGeneral() {
        if (!statusBox) {
            return;
        }

        const hayErrores = campos.some(function (nombre) {
            const error = errorDe(nombre);
            return error && error.textContent.trim().length > 0;
        });

        statusBox.hidden = !(intentoEnvio && hayErrores);
    }

    // ---- Ayudas dinámicas de la interfaz ----

    function actualizarLimitesFechas() {
        const entrada = campo('FechaEntrada');
        const salida = campo('FechaSalida');
        const hoy = hoyUTC();
        const fechaEntrada = parsearFecha(entrada.value);

        entrada.min = aISO(hoy);
        const minimoSalida = fechaEntrada !== null
            ? Math.max(sumarDias(fechaEntrada, 1), hoy)
            : hoy;
        salida.min = aISO(minimoSalida);
    }

    function actualizarTecladoDocumento() {
        const tipo = campo('TipoDocumento').value;
        const numero = campo('NumeroDocumento');
        const ayuda = document.getElementById('NumeroDocumento-help');

        if (tipo === 'Cedula') {
            numero.setAttribute('inputmode', 'numeric');
            numero.setAttribute('autocapitalize', 'off');
            numero.placeholder = 'Ej.: 12345678';
            if (ayuda) {
                ayuda.textContent = 'Número de cédula sin puntos ni espacios. Ej.: 12345678.';
            }
        } else if (tipo === 'Pasaporte') {
            numero.setAttribute('inputmode', 'text');
            numero.setAttribute('autocapitalize', 'characters');
            numero.placeholder = 'Ej.: AB1234567';
            if (ayuda) {
                ayuda.textContent = 'Número de pasaporte sin espacios. Ej.: AB1234567.';
            }
        } else {
            numero.setAttribute('inputmode', 'text');
            numero.setAttribute('autocapitalize', 'characters');
            numero.placeholder = 'Ej.: 12345678';
            if (ayuda) {
                ayuda.textContent = 'Ej.: 12345678 para Cédula o AB1234567 para Pasaporte.';
            }
        }
    }

    function actualizarInfoHabitacion() {
        const personas = campo('CantidadPersonas');
        const habitacion = opcionHabitacion();

        if (habitacion) {
            if (roomHelp) {
                roomHelp.textContent = habitacion.descripcion;
            }
            personas.max = String(Math.min(5, habitacion.capacidad));
        } else {
            if (roomHelp) {
                roomHelp.textContent = 'Elige una habitación para ver su capacidad y precio por noche.';
            }
            personas.max = '5';
        }
    }

    function actualizarResumenEstadia() {
        if (!summary) {
            return;
        }

        const habitacion = opcionHabitacion();
        const entrada = parsearFecha(campo('FechaEntrada').value);
        const salida = parsearFecha(campo('FechaSalida').value);
        const hoy = hoyUTC();

        if (habitacion && entrada !== null && salida !== null && entrada >= hoy && salida > entrada) {
            const noches = diferenciaDias(entrada, salida);
            if (noches >= 1 && noches <= 30) {
                const total = noches * habitacion.precio;
                if (nochesEl) {
                    nochesEl.textContent = String(noches);
                }
                if (totalEl) {
                    totalEl.textContent = formatoMoneda(total);
                }
                if (detalleEl) {
                    detalleEl.textContent = noches + (noches === 1 ? ' noche' : ' noches') +
                        ' × ' + formatoMoneda(habitacion.precio);
                }
                summary.hidden = false;
                return;
            }
        }

        summary.hidden = true;
    }

    function revalidarDependientes(nombre) {
        // La fecha de salida depende de la fecha de entrada.
        if (nombre === 'FechaEntrada' && campo('FechaSalida').value) {
            if (tocados.has('FechaSalida') || intentoEnvio) {
                validarYMostrar('FechaSalida');
            }
        }

        // La cantidad de personas depende de la capacidad de la habitación.
        if (nombre === 'TipoHabitacion' && campo('CantidadPersonas').value) {
            if (tocados.has('CantidadPersonas') || intentoEnvio) {
                validarYMostrar('CantidadPersonas');
            }
        }
    }

    function refrescarInterfaz(nombre) {
        if (nombre === 'FechaEntrada') {
            actualizarLimitesFechas();
        }
        if (nombre === 'TipoDocumento') {
            actualizarTecladoDocumento();
        }
        if (nombre === 'TipoHabitacion') {
            actualizarInfoHabitacion();
        }
        actualizarResumenEstadia();
    }

    // ---- Eventos ----

    campos.forEach(function (nombre) {
        const control = campo(nombre);
        if (!control) {
            return;
        }

        control.addEventListener('input', function () {
            refrescarInterfaz(nombre);
            if (tocados.has(nombre) || intentoEnvio) {
                validarYMostrar(nombre);
                revalidarDependientes(nombre);
            }
            actualizarEstadoGeneral();
        });

        control.addEventListener('change', function () {
            tocados.add(nombre);
            refrescarInterfaz(nombre);
            validarYMostrar(nombre);
            revalidarDependientes(nombre);
            actualizarEstadoGeneral();
        });

        control.addEventListener('blur', function () {
            tocados.add(nombre);
            validarYMostrar(nombre);
            if (nombre === 'FechaEntrada') {
                revalidarDependientes(nombre);
            }
            actualizarEstadoGeneral();
        });
    });

    form.addEventListener('submit', function (evento) {
        intentoEnvio = true;
        actualizarLimitesFechas();

        let primerInvalido = null;

        campos.forEach(function (nombre) {
            tocados.add(nombre);
            const valido = validarYMostrar(nombre);
            if (!valido && !primerInvalido) {
                primerInvalido = campo(nombre);
            }
        });

        actualizarResumenEstadia();
        actualizarEstadoGeneral();

        if (primerInvalido) {
            evento.preventDefault();
            primerInvalido.focus();
        }
    });

    // ---- Inicialización (incluye errores devueltos por el servidor) ----

    function inicializar() {
        actualizarLimitesFechas();
        actualizarTecladoDocumento();
        actualizarInfoHabitacion();

        campos.forEach(function (nombre) {
            const error = errorDe(nombre);
            const control = campo(nombre);
            if (error && error.textContent.trim().length > 0) {
                tocados.add(nombre);
                if (control) {
                    control.setAttribute('aria-invalid', 'true');
                    const contenedor = control.closest('.field');
                    if (contenedor) {
                        contenedor.classList.add('has-error');
                    }
                }
            }
        });

        if (statusBox && !statusBox.hidden) {
            intentoEnvio = true;
        }

        actualizarResumenEstadia();
        actualizarEstadoGeneral();
    }

    inicializar();
})();
