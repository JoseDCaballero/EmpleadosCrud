const EmpleadosApi = (() => {
    const BASE_URL = '/api/empleados';

    class ApiError extends Error {
        /**
         * @param {number} status Código HTTP.
         * @param {object|null} problem Cuerpo ProblemDetails / ValidationProblemDetails.
         */
        constructor(status, problem) {
            super(problem?.detail || problem?.title || `Error HTTP ${status}`);
            this.name = 'ApiError';
            this.status = status;
            this.errors = problem?.errors ?? {};
        }
    }

    async function request(url, options = {}) {
        let response;
        try {
            response = await fetch(url, {
                ...options,
                headers: { 'Accept': 'application/json', 'Content-Type': 'application/json', ...options.headers }
            });
        } catch {
            throw new ApiError(0, { title: 'No se pudo conectar con el servidor.' });
        }

        if (response.status === 204) return null;

        const isJson = response.headers.get('content-type')?.includes('json');
        const body = isJson ? await response.json() : null;

        if (!response.ok) throw new ApiError(response.status, body);
        return body;
    }

    return {
        ApiError,
        listar: () => request(BASE_URL),
        obtener: (id) => request(`${BASE_URL}/${id}`),
        crear: (empleado) => request(BASE_URL, { method: 'POST', body: JSON.stringify(empleado) }),
        actualizar: (id, empleado) => request(`${BASE_URL}/${id}`, { method: 'PUT', body: JSON.stringify(empleado) }),
        eliminar: (id) => request(`${BASE_URL}/${id}`, { method: 'DELETE' })
    };
})();
