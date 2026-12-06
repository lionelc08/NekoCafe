// ============================================================
// NekoCafe.Web/admin/js/auth.js
// Manejo de inicio de sesión, sesión activa y control por rol
// ============================================================

const auth = {
  /**
   * Envía { usuario, password } a POST /api/auth/login
   * y guarda { token, nombre, rol } en localStorage.
   */
  async login(usuario, password) {
    const payload = {
      usuario: usuario.trim(),
      password,
    };

    const datos = await api.post("/auth/login", payload);

    if (!datos || !datos.token) {
      throw new Error("La API no devolvió un token válido.");
    }

    const infoUsuario = {
      usuario: usuario.trim(),
      nombre: datos.nombre,
      rol: datos.rol,
    };

    localStorage.setItem(STORAGE_KEYS.TOKEN, datos.token);
    localStorage.setItem(STORAGE_KEYS.USUARIO, JSON.stringify(infoUsuario));

    return infoUsuario;
  },

  /**
   * Cierra la sesión local eliminando token y datos del usuario.
   */
  logout() {
    localStorage.removeItem(STORAGE_KEYS.TOKEN);
    localStorage.removeItem(STORAGE_KEYS.USUARIO);
  },

  /**
   * Devuelve el token guardado o null si no hay sesión.
   */
  obtenerToken() {
    return localStorage.getItem(STORAGE_KEYS.TOKEN);
  },

  /**
   * Devuelve el objeto { usuario, nombre, rol } o null.
   */
  obtenerUsuario() {
    const raw = localStorage.getItem(STORAGE_KEYS.USUARIO);
    if (!raw) return null;

    try {
      return JSON.parse(raw);
    } catch {
      return null;
    }
  },

  /**
   * True si hay una sesión activa guardada en el navegador.
   */
  estaAutenticado() {
    return Boolean(this.obtenerToken() && this.obtenerUsuario());
  },

  /**
   * Devuelve el rol actual ("Admin" o "Empleado").
   */
  obtenerRol() {
    const usuario = this.obtenerUsuario();
    return usuario ? usuario.rol : null;
  },

  /**
   * True solo si el usuario conectado tiene rol Admin.
   */
  esAdmin() {
    const rol = this.obtenerRol();
    return typeof rol === "string" && rol.toLowerCase() === "admin";
  },

  /**
   * Oculta cualquier elemento marcado con data-solo-admin si el usuario es Empleado.
   * Usa la clase .oculto definida en publico.css.
   */
  aplicarPermisosRol() {
    const admin = this.esAdmin();
    document.querySelectorAll("[data-solo-admin]").forEach((elemento) => {
      elemento.classList.toggle("oculto", !admin);
    });
  },
};

// Limpia la sesión automáticamente si api.js recibe un 401 fuera del login
window.addEventListener("nekocafe:sesion-expirada", () => {
  auth.logout();
});