(() => {
    'use strict';
    
    const TELEFONO_REGEX = /^\+?[0-9\s\-()]{7,20}$/;

    const REGLAS = {
        nombre: { requerido: 'El nombre es obligatorio.', max: 120 },
        telefono: {
            requerido: 'El teléfono es obligatorio.', max: 20,
            patron: TELEFONO_REGEX,
            mensajePatron: "El teléfono solo puede contener dígitos, espacios, guiones, paréntesis y un '+' inicial (mínimo 7 caracteres)."
        },
        puesto: { requerido: 'El puesto es obligatorio.', max: 80 },
        fechaIngreso: { requerido: 'La fecha de ingreso es obligatoria.' }
    };
    
    const tabla = document.getElementById('tablaEmpleados');
    const alertContainer = document.getElementById('alertContainer');
    const form = document.getElementById('formEmpleado');
    const formError = document.getElementById('formError');
    const tituloModal = document.getElementById('modalEmpleadoTitulo');
    const inputId = document.getElementById('empleadoId');
    const btnGuardar = document.getElementById('btnGuardar');
    const btnConfirmarEliminar = document.getElementById('btnConfirmarEliminar');
    const eliminarNombre = document.getElementById('eliminarNombre');

    const modalEmpleado = new bootstrap.Modal(document.getElementById('modalEmpleado'));
    const modalEliminar = new bootstrap.Modal(document.getElementById('modalEliminar'));

    const campos = Object.fromEntries(Object.keys(REGLAS).map(c => [c, document.getElementById(c)]));

    let empleados = [];
    let idPorEliminar = null;
    
    const escapeHtml = (texto) => String(texto).replace(/[&<>"']/g, ch =>
        ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[ch]));

    
    const formatearFecha = (iso) => {
        const [anio, mes, dia] = iso.split('-');
        return `${dia}/${mes}/${anio}`;
    };

    function mostrarAlerta(mensaje, tipo = 'success') {
        alertContainer.innerHTML = `
            <div class="alert alert-${tipo} alert-dismissible fade show" role="alert">
                ${escapeHtml(mensaje)}
                <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Cerrar"></button>
            </div>`;
    }

    function setCargando(boton, cargando) {
        boton.disabled = cargando;
        if (cargando) {
            boton.dataset.texto = boton.textContent;
            boton.innerHTML = '<span class="spinner-border spinner-border-sm" aria-hidden="true"></span> Procesando…';
        } else if (boton.dataset.texto) {
            boton.textContent = boton.dataset.texto;
        }
    }

    function renderTabla() {
        if (empleados.length === 0) {
            tabla.innerHTML = '<tr><td colspan="6" class="text-center text-muted py-4">No hay empleados registrados.</td></tr>';
            return;
        }

        tabla.innerHTML = empleados.map(e => `
            <tr>
                <td>${e.id}</td>
                <td>${escapeHtml(e.nombre)}</td>
                <td>${escapeHtml(e.telefono)}</td>
                <td>${escapeHtml(e.puesto)}</td>
                <td>${formatearFecha(e.fechaIngreso)}</td>
                <td class="text-end text-nowrap">
                    <button type="button" class="btn btn-sm btn-outline-primary" data-accion="editar" data-id="${e.id}">Editar</button>
                    <button type="button" class="btn btn-sm btn-outline-danger" data-accion="eliminar" data-id="${e.id}">Eliminar</button>
                </td>
            </tr>`).join('');
    }

    async function cargarEmpleados() {
        try {
            empleados = await EmpleadosApi.listar();
            renderTabla();
        } catch (error) {
            tabla.innerHTML = '<tr><td colspan="6" class="text-center text-danger py-4">No se pudo cargar el listado.</td></tr>';
            mostrarAlerta(error.message, 'danger');
        }
    }
    
    function limpiarErrores() {
        formError.classList.add('d-none');
        formError.textContent = '';
        Object.keys(campos).forEach(c => setErrorCampo(c, null));
    }

    function setErrorCampo(campo, mensaje) {
        const input = campos[campo];
        if (!input) return;
        input.classList.toggle('is-invalid', Boolean(mensaje));
        form.querySelector(`[data-error-for="${campo}"]`).textContent = mensaje ?? '';
    }
    
    function validarFormulario(datos) {
        let valido = true;

        for (const [campo, regla] of Object.entries(REGLAS)) {
            const valor = datos[campo];
            let mensaje = null;

            if (!valor) mensaje = regla.requerido;
            else if (regla.max && valor.length > regla.max) mensaje = `No puede exceder ${regla.max} caracteres.`;
            else if (regla.patron && !regla.patron.test(valor)) mensaje = regla.mensajePatron;

            setErrorCampo(campo, mensaje);
            if (mensaje) valido = false;
        }
        return valido;
    }
    
    function mostrarErroresServidor(error) {
        let asignados = 0;
        for (const [clave, mensajes] of Object.entries(error.errors)) {
            const nombre = clave.replace(/^\$\./, '');
            const campo = Object.keys(campos).find(c => c.toLowerCase() === nombre.toLowerCase());
            if (campo) {
                setErrorCampo(campo, mensajes.join(' '));
                asignados++;
            }
        }
        if (asignados === 0) {
            formError.textContent = error.message;
            formError.classList.remove('d-none');
        }
    }

    function leerFormulario() {
        return {
            nombre: campos.nombre.value.trim(),
            telefono: campos.telefono.value.trim(),
            puesto: campos.puesto.value.trim(),
            fechaIngreso: campos.fechaIngreso.value
        };
    }
    
    function abrirNuevo() {
        form.reset();
        limpiarErrores();
        inputId.value = '';
        tituloModal.textContent = 'Nuevo empleado';
        modalEmpleado.show();
    }

    async function abrirEdicion(id) {
        try {
            const empleado = await EmpleadosApi.obtener(id);
            form.reset();
            limpiarErrores();
            inputId.value = empleado.id;
            campos.nombre.value = empleado.nombre;
            campos.telefono.value = empleado.telefono;
            campos.puesto.value = empleado.puesto;
            campos.fechaIngreso.value = empleado.fechaIngreso;
            tituloModal.textContent = `Editar empleado #${empleado.id}`;
            modalEmpleado.show();
        } catch (error) {
            manejarNoEncontrado(error);
        }
    }

    async function guardar(evento) {
        evento.preventDefault();
        limpiarErrores();

        const datos = leerFormulario();
        if (!validarFormulario(datos)) return;

        const id = inputId.value;
        setCargando(btnGuardar, true);
        try {
            if (id) {
                await EmpleadosApi.actualizar(id, datos);
                mostrarAlerta('Empleado actualizado correctamente.');
            } else {
                await EmpleadosApi.crear(datos);
                mostrarAlerta('Empleado registrado correctamente.');
            }
            modalEmpleado.hide();
            await cargarEmpleados();
        } catch (error) {
            if (error.status === 404) {
                modalEmpleado.hide();
                manejarNoEncontrado(error);
            } else {
                mostrarErroresServidor(error);
            }
        } finally {
            setCargando(btnGuardar, false);
        }
    }
    
    function abrirEliminacion(id) {
        const empleado = empleados.find(e => e.id === id);
        idPorEliminar = id;
        eliminarNombre.textContent = empleado?.nombre ?? `#${id}`;
        modalEliminar.show();
    }

    async function confirmarEliminacion() {
        if (idPorEliminar === null) return;

        setCargando(btnConfirmarEliminar, true);
        try {
            await EmpleadosApi.eliminar(idPorEliminar);
            mostrarAlerta('Empleado eliminado correctamente.');
        } catch (error) {
            manejarNoEncontrado(error);
        } finally {
            setCargando(btnConfirmarEliminar, false);
            modalEliminar.hide();
            idPorEliminar = null;
            await cargarEmpleados();
        }
    }

    function manejarNoEncontrado(error) {
        if (error.status === 404) {
            mostrarAlerta(`${error.message} Es posible que haya sido eliminado; se actualizó el listado.`, 'warning');
            cargarEmpleados();
        } else {
            mostrarAlerta(error.message, 'danger');
        }
    }
    
    document.getElementById('btnNuevo').addEventListener('click', abrirNuevo);
    form.addEventListener('submit', guardar);
    btnConfirmarEliminar.addEventListener('click', confirmarEliminacion);

    tabla.addEventListener('click', (evento) => {
        const boton = evento.target.closest('button[data-accion]');
        if (!boton) return;
        const id = Number(boton.dataset.id);
        if (boton.dataset.accion === 'editar') abrirEdicion(id);
        else if (boton.dataset.accion === 'eliminar') abrirEliminacion(id);
    });

    cargarEmpleados();
})();
