// ============================================================
// NekoCafe.Web/js/api.js
// Cliente HTTP centralizado para comunicarse con NekoCafe.Api
// ============================================================

const API_BASE_URL = "http://localhost:5077/api";

const STORAGE_KEYS = {
  TOKEN: "neko_token",
  USUARIO: "neko_usuario",
};

/**
 * Convierte un objeto de filtros { desde: "2026-01-01", rol: "Admin" }
 * en "?desde=2026-01-01&rol=Admin", ignorando valores vacíos.
 */
function construirQuery(params = {}) {
  const query = new URLSearchParams();

  Object.entries(params).forEach(([clave, valor]) => {
    if (valor !== undefined && valor !== null && valor !== "") {
      query.append(clave, valor);
    }
  });

  const texto = query.toString();
  return texto ? `?${texto}` : "";
}

/**
 * Extrae el mensaje de error enviado por ASP.NET Core:
 * - { message: "..." } desde los controladores
 * - { errors: { Campo: ["..."] } } desde BadRequest(ModelState)
 */
async function extraerMensajeError(respuesta) {
  try {
    const texto = await respuesta.text();
    if (!texto) return mensajePorEstado(respuesta.status);

    const data = JSON.parse(texto);

    if (data.message) return data.message;
    if (data.mensaje) return data.mensaje;

    if (data.errors && typeof data.errors === "object") {
      const mensajes = Object.values(data.errors).flat();
      if (mensajes.length > 0) return mensajes.join(" ");
    }

    if (data.title) return data.title;
    return mensajePorEstado(respuesta.status);
  } catch {
    return mensajePorEstado(respuesta.status);
  }
}

function mensajePorEstado(status) {
  switch (status) {
    case 400:
      return "Los datos enviados no son válidos.";
    case 401:
      return "Tu sesión expiró o no has iniciado sesión.";
    case 403:
      return "No tienes permisos para realizar esta acción.";
    case 404:
      return "No se encontró el recurso solicitado.";
    case 409:
      return "Ya existe un registro con esos datos o hay un conflicto.";
    case 500:
      return "Error interno en el servidor.";
    default:
      return `Error inesperado (código ${status}).`;
  }
}

/**
 * Función base que arma y envía la petición HTTP.
 */
async function request(endpoint, opciones = {}) {
  const url = `${API_BASE_URL}${endpoint}`;
  const token = localStorage.getItem(STORAGE_KEYS.TOKEN);

  const headers = {
    "Content-Type": "application/json",
    ...opciones.headers,
  };

  if (token) {
    headers["Authorization"] = `Bearer ${token}`;
  }

  const config = {
    method: opciones.method || "GET",
    headers,
  };

  // GET y DELETE no llevan body
  if (opciones.body !== undefined) {
    config.body = JSON.stringify(opciones.body);
  }

  let respuesta;
  try {
    respuesta = await fetch(url, config);
  } catch {
    throw new Error(
      "No se pudo conectar con la API. Verifica que NekoCafe.Api esté ejecutándose."
    );
  }

  if (!respuesta.ok) {
    const mensaje = await extraerMensajeError(respuesta);

    if (respuesta.status === 401 && endpoint !== "/auth/login") {
      window.dispatchEvent(new CustomEvent("nekocafe:sesion-expirada"));
    }

    const error = new Error(mensaje);
    error.status = respuesta.status;
    throw error;
  }

  if (respuesta.status === 204) return null;

  const texto = await respuesta.text();
  return texto ? JSON.parse(texto) : null;
}

/**
 * Descarga un archivo CSV desde ReportesController enviando el token JWT.
 */
async function descargarCsv(endpoint, nombreArchivo, params = {}) {
  const url = `${API_BASE_URL}${endpoint}${construirQuery(params)}`;
  const token = localStorage.getItem(STORAGE_KEYS.TOKEN);

  const headers = {};
  if (token) {
    headers["Authorization"] = `Bearer ${token}`;
  }

  let respuesta;
  try {
    respuesta = await fetch(url, { method: "GET", headers });
  } catch {
    throw new Error("No se pudo conectar con la API para descargar el reporte.");
  }

  if (!respuesta.ok) {
    const mensaje = await extraerMensajeError(respuesta);
    if (respuesta.status === 401) {
      window.dispatchEvent(new CustomEvent("nekocafe:sesion-expirada"));
    }
    throw new Error(mensaje);
  }

  const blob = await respuesta.blob();
  const enlaceTemporal = document.createElement("a");
  const urlBlob = URL.createObjectURL(blob);

  enlaceTemporal.href = urlBlob;
  enlaceTemporal.download = nombreArchivo.endsWith(".csv")
    ? nombreArchivo
    : `${nombreArchivo}.csv`;

  document.body.appendChild(enlaceTemporal);
  enlaceTemporal.click();
  enlaceTemporal.remove();
  URL.revokeObjectURL(urlBlob);
}

const api = {
  get: (endpoint, params) => request(`${endpoint}${construirQuery(params)}`),
  post: (endpoint, body) => request(endpoint, { method: "POST", body }),
  put: (endpoint, body) => request(endpoint, { method: "PUT", body }),
  delete: (endpoint) => request(endpoint, { method: "DELETE" }),
  descargarCsv,
};