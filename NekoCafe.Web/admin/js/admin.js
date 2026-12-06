// ============================================================
// NekoCafe.Web/admin/js/admin.js
// Coordinador principal del panel: login, navegación, modal y utilidades
// ============================================================

const BASE_IMG = "http://localhost:5077/";

const TITULOS_MODULO = {
  dashboard: "Dashboard",
  gatos: "Gatos y Razas",
  clientes: "Clientes",
  reservas: "Reservas",
  adopciones: "Adopciones",
  pedidos: "Inventario y Pedidos",
  reportes: "Reportes",
  usuarios: "Usuarios",
  bitacora: "Bitácora",
};

const MODULOS_SOLO_ADMIN = new Set(["usuarios", "bitacora"]);
const modulosRegistrados = {};

let moduloActual = "dashboard";
let toastTimer = null;

// ===== Utilidades compartidas con todos los módulos =====
const adminUI = {
  escapar(texto) {
    return String(texto ?? "").replace(/[&<>"']/g, (c) => ({
      "&": "&amp;",
      "<": "&lt;",
      ">": "&gt;",
      '"': "&quot;",
      "'": "&#39;",
    }[c]));
  },

  fotoUrl(ruta) {
    return ruta ? BASE_IMG + String(ruta).replace(/^\/+/, "") : null;
  },

  formatoMoneda(valor) {
    return new Intl.NumberFormat("es-PA", {
      style: "currency",
      currency: "USD",
    }).format(Number(valor ?? 0));
  },

  formatoFecha(iso) {
    if (!iso) return "—";
    const soloFecha = String(iso).slice(0, 10);
    const fecha = new Date(`${soloFecha}T00:00:00`);
    if (Number.isNaN(fecha.getTime())) return String(iso);
    return fecha.toLocaleDateString("es-PA", {
      day: "2-digit",
      month: "short",
      year: "numeric",
    });
  },

  mostrarToast(texto, tipo = "") {
    const el = document.getElementById("toast");
    el.textContent = texto;
    el.className = "toast visible" + (tipo ? ` toast--${tipo}` : "");
    clearTimeout(toastTimer);
    toastTimer = setTimeout(() => el.classList.remove("visible"), 3200);
  },

  abrirModal(titulo, htmlContenido) {
    document.getElementById("modalTitulo").textContent = titulo;
    document.getElementById("modalCuerpo").innerHTML = htmlContenido;
    const modal = document.getElementById("modalAdmin");
    modal.classList.add("abierto");
    modal.setAttribute("aria-hidden", "false");
  },

  cerrarModal() {
    const modal = document.getElementById("modalAdmin");
    modal.classList.remove("abierto");
    modal.setAttribute("aria-hidden", "true");
    document.getElementById("modalCuerpo").innerHTML = "";
  },

  /**
   * Permite que cada archivo en admin/js/modulos/*.js se conecte al panel.
   * Ejemplo: adminUI.registrarModulo("gatos", { render: async (el) => { ... } });
   */
  registrarModulo(nombre, modulo) {
    modulosRegistrados[nombre] = modulo;
  },

  cargarModulo(nombre) {
    return navegarAModulo(nombre);
  },
};

// ===== Control de vistas (Login vs Panel) =====
function mostrarLogin(mensajeAviso = "") {
  document.getElementById("vista-panel").classList.add("oculto");
  document.getElementById("vista-login").classList.remove("oculto");
  adminUI.cerrarModal();
  cerrarSidebarMovil();

  const msg = document.getElementById("msgLogin");
  msg.textContent = mensajeAviso;
  msg.className = mensajeAviso ? "mensaje error" : "mensaje";

  document.getElementById("loginPassword").value = "";
  document.getElementById("loginUsuario").focus();
}

function mostrarPanel() {
  const usuario = auth.obtenerUsuario();
  if (!usuario) {
    mostrarLogin();
    return;
  }

  document.getElementById("infoUsuarioNombre").textContent = usuario.nombre || usuario.usuario;
  document.getElementById("infoUsuarioRol").textContent = usuario.rol || "Empleado";

  document.getElementById("vista-login").classList.add("oculto");
  document.getElementById("vista-panel").classList.remove("oculto");

  auth.aplicarPermisosRol();
  navegarAModulo("dashboard");
}

// ===== Navegación entre módulos =====
async function navegarAModulo(nombre) {
  if (MODULOS_SOLO_ADMIN.has(nombre) && !auth.esAdmin()) {
    adminUI.mostrarToast("Esta sección es solo para administradores.", "error");
    return;
  }

  moduloActual = nombre;
  document.getElementById("tituloModulo").textContent = TITULOS_MODULO[nombre] || nombre;

  document.querySelectorAll(".nav-item").forEach((btn) => {
    btn.classList.toggle("activo", btn.dataset.modulo === nombre);
  });

  cerrarSidebarMovil();

  const contenedor = document.getElementById("vista-modulo");
  const modulo = modulosRegistrados[nombre];

  if (!modulo || typeof modulo.render !== "function") {
    contenedor.innerHTML = `
      <div class="vacio">
        <span class="pata pata--rosa"></span>
        <h3>${adminUI.escapar(TITULOS_MODULO[nombre] || nombre)}</h3>
        <p>Módulo listo para conectarse con la API.</p>
      </div>`;
    return;
  }

  contenedor.innerHTML = `<div class="vacio"><p>Cargando ${adminUI.escapar(TITULOS_MODULO[nombre])}...</p></div>`;

  try {
    await modulo.render(contenedor);
    auth.aplicarPermisosRol();
  } catch (error) {
    contenedor.innerHTML = `
      <div class="vacio">
        <h3>No se pudo cargar el módulo</h3>
        <p>${adminUI.escapar(error.message)}</p>
      </div>`;
    adminUI.mostrarToast(error.message, "error");
  }
}

// ===== Sidebar móvil =====
function abrirSidebarMovil() {
  document.getElementById("sidebar").classList.add("abierto");
  document.getElementById("sidebarOverlay").classList.add("visible");
}

function cerrarSidebarMovil() {
  document.getElementById("sidebar").classList.remove("abierto");
  document.getElementById("sidebarOverlay").classList.remove("visible");
}

// ===== Eventos principales =====
function inicializarEventos() {
  // 1. Envío de formulario Login
  const formLogin = document.getElementById("formLogin");
  formLogin.addEventListener("submit", async (e) => {
    e.preventDefault();

    const inputUsuario = document.getElementById("loginUsuario");
    const inputPassword = document.getElementById("loginPassword");
    const msg = document.getElementById("msgLogin");
    const btn = document.getElementById("btnLogin");

    const usuario = inputUsuario.value.trim();
    const password = inputPassword.value;

    inputUsuario.classList.toggle("invalido", !usuario);
    inputPassword.classList.toggle("invalido", !password);

    if (!usuario || !password) {
      msg.textContent = "Completa tu usuario y contraseña.";
      msg.className = "mensaje error";
      return;
    }

    msg.textContent = "";
    msg.className = "mensaje";
    btn.disabled = true;
    btn.textContent = "Ingresando...";

    try {
      const info = await auth.login(usuario, password);
      formLogin.reset();
      adminUI.mostrarToast(`Bienvenido, ${info.nombre}`, "ok");
      mostrarPanel();
    } catch (error) {
      msg.textContent = error.message;
      msg.className = "mensaje error";
    } finally {
      btn.disabled = false;
      btn.textContent = "Iniciar sesión";
    }
  });

  formLogin.addEventListener("input", (e) => {
    e.target.classList.remove("invalido");
  });

  // 2. Navegación del sidebar
  document.querySelector(".sidebar__nav").addEventListener("click", (e) => {
    const btn = e.target.closest(".nav-item");
    if (btn && btn.dataset.modulo) {
      navegarAModulo(btn.dataset.modulo);
    }
  });

  // 3. Cerrar sesión
  document.getElementById("btnLogout").addEventListener("click", () => {
    auth.logout();
    adminUI.mostrarToast("Sesión cerrada.");
    mostrarLogin();
  });

  // 4. Sesión expirada detectada por api.js (401)
  window.addEventListener("nekocafe:sesion-expirada", () => {
    mostrarLogin("Tu sesión expiró. Inicia sesión nuevamente.");
    adminUI.mostrarToast("Sesión expirada.", "error");
  });

  // 5. Modal
  document.getElementById("cerrarModal").addEventListener("click", adminUI.cerrarModal);
  document.getElementById("modalAdmin").addEventListener("click", (e) => {
    if (e.target.id === "modalAdmin") adminUI.cerrarModal();
  });
  document.addEventListener("keydown", (e) => {
    if (e.key === "Escape") adminUI.cerrarModal();
  });

  // 6. Menú móvil
  document.getElementById("btnMenuMovil").addEventListener("click", abrirSidebarMovil);
  document.getElementById("sidebarOverlay").addEventListener("click", cerrarSidebarMovil);
}

// ===== Arranque =====
document.addEventListener("DOMContentLoaded", () => {
  inicializarEventos();
  if (auth.estaAutenticado()) {
    mostrarPanel();
  } else {
    mostrarLogin();
  }
});