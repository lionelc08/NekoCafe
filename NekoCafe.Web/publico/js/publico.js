// ===== Configuración =====
const API_URL = 'http://localhost:5077/api';
const BASE_IMG = 'http://localhost:5077/';

// Datos de ejemplo por si la API no está disponible
const DEMO_GATOS = [
  { idGato: 1, nombre: 'Mochi', idRaza: 1, razaNombre: 'Siamés', fechaNacimiento: '2024-03-10', sexo: 'H', estado: 'Disponible', fechaIngreso: '2024-05-01' },
  { idGato: 2, nombre: 'Tofu', idRaza: 2, razaNombre: 'Mestizo', fechaNacimiento: '2025-06-02', sexo: 'M', estado: 'Disponible', fechaIngreso: '2025-07-15' },
  { idGato: 3, nombre: 'Luna', idRaza: 3, razaNombre: 'Persa', fechaNacimiento: '2021-01-20', sexo: 'H', estado: 'Disponible', fechaIngreso: '2021-03-01' },
  { idGato: 4, nombre: 'Kuro', idRaza: 2, razaNombre: 'Mestizo', fechaNacimiento: '2022-09-11', sexo: 'M', estado: 'Disponible', fechaIngreso: '2023-01-10' },
  { idGato: 5, nombre: 'Yuki', idRaza: 1, razaNombre: 'Siamés', fechaNacimiento: '2025-09-30', sexo: 'H', estado: 'Disponible', fechaIngreso: '2025-11-02' },
  { idGato: 6, nombre: 'Ramen', idRaza: 3, razaNombre: 'Persa', fechaNacimiento: '2020-04-05', sexo: 'M', estado: 'Disponible', fechaIngreso: '2020-06-20' }
];
const DEMO_MENU = [
  { idProducto: 1, nombre: 'Espresso', categoria: 'Cafés', precio: 2.5, stock: 30 },
  { idProducto: 2, nombre: 'Latte de vainilla', categoria: 'Cafés', precio: 3.5, stock: 24 },
  { idProducto: 3, nombre: 'Cappuccino', categoria: 'Cafés', precio: 3.25, stock: 18 },
  { idProducto: 4, nombre: 'Matcha latte', categoria: 'Bebidas frías', precio: 4, stock: 12 },
  { idProducto: 5, nombre: 'Té helado de jazmín', categoria: 'Bebidas frías', precio: 3, stock: 15 },
  { idProducto: 6, nombre: 'Cheesecake de fresa', categoria: 'Postres', precio: 4.5, stock: 8 },
  { idProducto: 7, nombre: 'Galleta patita', categoria: 'Postres', precio: 1.75, stock: 0 }
];

let gatos = [];
const $ = (sel) => document.querySelector(sel);
const colores = ['pata--rosa', 'pata--gris', 'pata--negra'];

// ===== Helpers =====
async function apiFetch(ruta, opciones = {}) {
  const res = await fetch(`${API_URL}${ruta}`, {
    headers: { 'Content-Type': 'application/json' },
    ...opciones
  });
  if (!res.ok) {
    let msg = `Error ${res.status}`;
    try {
      const data = await res.json();
      // { message } del backend, o { title, errors } de ASP.NET
      msg = data.message || data.title || primerError(data.errors) || msg;
    } catch {}
    throw new Error(msg);
  }
  return res.status === 204 ? null : res.json();
}

function primerError(errors) {
  if (!errors) return '';
  for (const campo in errors) {
    if (Array.isArray(errors[campo]) && errors[campo].length) return errors[campo][0];
  }
  return '';
}

const escapar = (t) => String(t ?? '').replace(/[&<>"']/g, (c) =>
  ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));

// La BD guarda rutas de Windows ("Resources\\Razas\\siames.jpg"); en una URL se usa "/".
const fotoUrl = (ruta) => ruta ? BASE_IMG + String(ruta).replace(/\\/g, '/').replace(/^\/+/, '') : null;

// Edad y etapa con las mismas reglas que la API
function mesesDeVida(fechaNacimiento) {
  if (!fechaNacimiento) return null;
  const nac = new Date(fechaNacimiento);
  const hoy = new Date();
  return (hoy.getFullYear() - nac.getFullYear()) * 12 + (hoy.getMonth() - nac.getMonth());
}

function edadTexto(fechaNacimiento) {
  const meses = mesesDeVida(fechaNacimiento);
  if (meses === null) return 'Edad no registrada';
  if (meses < 0) return 'Recién llegado';
  if (meses < 12) return meses + (meses === 1 ? ' mes' : ' meses');
  const anios = Math.floor(meses / 12);
  return anios + (anios === 1 ? ' año' : ' años');
}

function etapa(fechaNacimiento) {
  const meses = mesesDeVida(fechaNacimiento);
  if (meses === null) return 'Joven';
  if (meses < 12) return 'Cachorro';
  if (meses < 36) return 'Joven';
  return 'Adulto';
}

const sexoTexto = (s) => (s === 'H' ? 'Hembra' : s === 'M' ? 'Macho' : '—');

function avatar(g, i) {
  const url = fotoUrl(g.imagenRuta);
  // Comillas simples: este HTML va dentro de onerror="...", que usa comillas dobles.
  const pata = `<span class='pata ${colores[i % 3]}'></span>`;
  return url
    ? `<div class="avatar"><img src="${escapar(url)}" alt="${escapar(g.nombre)}" loading="lazy" onerror="this.parentElement.innerHTML='${pata.replace(/'/g, "\\'")}'"></div>`
    : `<div class="avatar">${pata}</div>`;
}

function toast(texto) {
  const t = $('#toast');
  t.textContent = texto;
  t.classList.add('visible');
  setTimeout(() => t.classList.remove('visible'), 3000);
}

const formatoFecha = (iso) => new Date(String(iso).slice(0, 10) + 'T00:00:00').toLocaleDateString('es-PA', {
  weekday: 'long', day: 'numeric', month: 'long'
});

// ===== Galería =====
async function cargarGatos() {
  const grid = $('#gridGatos');
  grid.innerHTML = '<div class="skeleton"></div>'.repeat(3);
  try {
    gatos = await apiFetch('/publico/gatos');
  } catch {
    gatos = DEMO_GATOS;
    $('#avisoDemo').classList.remove('oculto');
  }
  llenarRazas();
  pintarGatos(gatos);
}

function llenarRazas() {
  const razas = new Map();
  gatos.forEach((g) => {
    if (g.idRaza && !razas.has(g.idRaza)) razas.set(g.idRaza, g.razaNombre);
  });
  const opciones = [...razas].map(([id, nombre]) =>
    `<option value="${escapar(id)}">${escapar(nombre)}</option>`).join('');
  $('#filtroRaza').innerHTML = '<option value="">Todas las razas</option>' + opciones;
  $('#matchRaza').innerHTML = '<option value="">Me da igual</option>' + opciones;
}

function pintarGatos(lista) {
  const grid = $('#gridGatos');
  if (!lista.length) {
    grid.innerHTML = '<div class="vacio">No hay gatos disponibles con ese filtro por ahora.</div>';
    return;
  }
  grid.innerHTML = lista.map((g, i) => `
    <article class="card gato" data-id="${g.idGato}" tabindex="0">
      ${avatar(g, i)}
      <h3>${escapar(g.nombre)}</h3>
      <p class="gato__meta">${escapar(g.razaNombre)} · ${escapar(edadTexto(g.fechaNacimiento))}</p>
      <span class="etiqueta">Ver ficha</span>
    </article>`).join('');
}

$('#filtroRaza').addEventListener('change', (e) => {
  const v = e.target.value;
  pintarGatos(v ? gatos.filter((g) => String(g.idRaza) === v) : gatos);
});

$('#gridGatos').addEventListener('click', (e) => {
  const card = e.target.closest('.gato');
  if (card) abrirFicha(Number(card.dataset.id));
});
$('#gridGatos').addEventListener('keydown', (e) => {
  if (e.key === 'Enter' && e.target.classList.contains('gato')) abrirFicha(Number(e.target.dataset.id));
});

// ===== Modal ficha =====
function abrirFicha(id) {
  const i = gatos.findIndex((g) => g.idGato === id);
  const g = gatos[i];
  if (!g) return;
  $('#modalContenido').innerHTML = `
    <div class="ficha">
      ${avatar(g, i)}
      <h3>${escapar(g.nombre)}</h3>
      <p class="sub">En adopción responsable, con seguimiento del café.</p>
      <dl>
        <dt>Raza</dt><dd>${escapar(g.razaNombre)}</dd>
        <dt>Edad</dt><dd>${escapar(edadTexto(g.fechaNacimiento))} (${escapar(etapa(g.fechaNacimiento))})</dd>
        <dt>Sexo</dt><dd>${escapar(sexoTexto(g.sexo))}</dd>
        <dt>Estado</dt><dd>${escapar(g.estado)}</dd>
        <dt>Ingresó</dt><dd>${escapar(g.fechaIngreso ? formatoFecha(g.fechaIngreso) : '—')}</dd>
      </dl>
      <a href="#reservas" class="btn btn--rosa btn--full" id="btnConocer">Reservar visita para conocerlo</a>
    </div>`;
  $('#modal').classList.add('abierto');
  $('#btnConocer').addEventListener('click', cerrarModal);
}
function cerrarModal() { $('#modal').classList.remove('abierto'); }
$('#cerrarModal').addEventListener('click', cerrarModal);
$('#modal').addEventListener('click', (e) => { if (e.target.id === 'modal') cerrarModal(); });
document.addEventListener('keydown', (e) => { if (e.key === 'Escape') cerrarModal(); });

// ===== Menú =====
async function cargarMenu() {
  let menu;
  try { menu = await apiFetch('/publico/menu'); } catch { menu = DEMO_MENU; }
  const fmt = new Intl.NumberFormat('es-PA', { style: 'currency', currency: 'USD' });

  const porCategoria = new Map();
  menu.forEach((p) => {
    const cat = p.categoria || 'Otros';
    if (!porCategoria.has(cat)) porCategoria.set(cat, []);
    porCategoria.get(cat).push(p);
  });

  $('#listaMenu').innerHTML = [...porCategoria].map(([cat, items]) => `
    <div class="categoria">
      <h3>${escapar(cat)}</h3>
      <div class="menu">
        ${items.map((p) => `
          <div class="card producto ${p.stock === 0 ? 'agotado' : ''}">
            <div>
              <div class="producto__nombre">${escapar(p.nombre)}</div>
              ${p.stock === 0 ? '<div class="agotado-tag">Agotado</div>' : ''}
            </div>
            <div class="producto__precio">${fmt.format(p.precio ?? 0)}</div>
          </div>`).join('')}
      </div>
    </div>`).join('');
}

// ===== Reservas =====
const formReserva = $('#formReserva');
formReserva.fecha.min = new Date().toISOString().split('T')[0];

formReserva.addEventListener('submit', async (e) => {
  e.preventDefault();
  const msg = $('#msgReserva');
  msg.className = 'mensaje';
  let valido = true;
  formReserva.querySelectorAll('.campo').forEach((c) => {
    const ok = c.checkValidity();
    c.classList.toggle('invalido', !ok);
    if (!ok) valido = false;
  });
  if (!valido) {
    msg.textContent = 'Revisa los campos marcados.';
    msg.classList.add('error');
    return;
  }

  const f = new FormData(formReserva);
  const datos = {
    nombre: f.get('nombre').trim(),
    cedula: f.get('cedula').trim(),
    telefono: f.get('telefono').trim() || null,
    correo: f.get('correo').trim() || null,
    fecha: f.get('fecha'),
    hora: f.get('hora') + ':00',          // la API espera HH:mm:ss
    cantidadPersonas: Number(f.get('cantidadPersonas'))
  };

  const btn = formReserva.querySelector('button');
  btn.disabled = true;
  btn.textContent = 'Enviando...';
  try {
    const r = await apiFetch('/publico/reservas', { method: 'POST', body: JSON.stringify(datos) });
    msg.textContent = `¡Listo, ${r.nombre}! Te esperamos el ${formatoFecha(r.fecha)} a las ${String(r.hora).slice(0, 5)}.`;
    msg.classList.add('ok');
    toast('Reserva registrada 🐾');
    formReserva.reset();
  } catch (err) {
    msg.textContent = `No se pudo registrar la reserva: ${err.message}`;
    msg.classList.add('error');
  } finally {
    btn.disabled = false;
    btn.textContent = 'Reservar';
  }
});
formReserva.addEventListener('input', (e) => e.target.classList.remove('invalido'));

// ===== Match =====
$('#formMatch').addEventListener('submit', async (e) => {
  e.preventDefault();
  const f = new FormData(e.target);
  const request = {
    idRazaPreferida: f.get('idRazaPreferida') ? Number(f.get('idRazaPreferida')) : null,
    sexoPreferido: f.get('sexoPreferido') || null,
    etapaEdad: f.get('etapaEdad') || 'Cualquiera',
    tieneOtrosGatos: f.get('tieneOtrosGatos') === 'on',
    hayNinosEnCasa: f.get('hayNinosEnCasa') === 'on',
    buscaCalma: f.get('buscaCalma') === 'on'
  };

  const cont = $('#resultadoMatch');
  cont.innerHTML = '<div class="skeleton" style="height:90px"></div>'.repeat(3);

  let resultados;
  try {
    resultados = await apiFetch('/publico/match', { method: 'POST', body: JSON.stringify(request) });
  } catch {
    resultados = matchLocal(request);
  }
  pintarMatch(resultados.slice(0, 3));
});

// Respaldo local solo para demostración si la API no responde
function matchLocal(r) {
  const base = (gatos.length ? gatos : DEMO_GATOS);
  return base.map((g) => {
    let p = 50;
    const razones = [];
    if (r.idRazaPreferida) {
      if (g.idRaza === r.idRazaPreferida) { p += 25; razones.push('Raza ' + g.razaNombre + ' coincide con tu preferencia'); }
    } else { p += 10; }
    if (r.sexoPreferido) {
      if (g.sexo === r.sexoPreferido) { p += 15; razones.push('Sexo compatible'); }
    } else { p += 8; }
    const et = etapa(g.fechaNacimiento);
    if (r.etapaEdad && r.etapaEdad !== 'Cualquiera') {
      if (et === r.etapaEdad) { p += 10; razones.push('Etapa ' + et.toLowerCase() + ' acorde'); }
    } else { p += 5; }
    if (r.buscaCalma && et === 'Adulto') { p += 5; razones.push('Temperamento más tranquilo'); }
    return {
      idGato: g.idGato, nombre: g.nombre, razaNombre: g.razaNombre, imagenRuta: g.imagenRuta,
      fechaNacimiento: g.fechaNacimiento, sexo: g.sexo, estado: 'Disponible',
      compatibilidad: Math.min(p, 100),
      motivo: razones.join('; ') || 'Disponible para adopción en NekoCafe'
    };
  }).sort((a, b) => b.compatibilidad - a.compatibilidad);
}

function pintarMatch(lista) {
  const cont = $('#resultadoMatch');
  if (!lista.length) {
    cont.innerHTML = '<div class="vacio">No encontramos gatos compatibles por ahora.</div>';
    return;
  }
  cont.innerHTML = lista.map((g, i) => {
    const pct = Math.round(g.compatibilidad ?? 0);
    return `
      <div class="card resultado" style="animation-delay:${i * .1}s">
        ${avatar(g, i)}
        <div class="resultado__info">
          <strong>${escapar(g.nombre)}</strong> · ${pct}% compatible
          <div class="barra"><span style="width:0" data-w="${pct}"></span></div>
          <div class="razon">${escapar(g.motivo || '')}</div>
        </div>
      </div>`;
  }).join('');
  requestAnimationFrame(() =>
    cont.querySelectorAll('.barra span').forEach((b) => (b.style.width = b.dataset.w + '%')));
}

// ===== Nav móvil =====
$('#navToggle').addEventListener('click', () => $('#navLinks').classList.toggle('abierto'));
$('#navLinks').addEventListener('click', (e) => {
  if (e.target.tagName === 'A') $('#navLinks').classList.remove('abierto');
});

// ===== Inicio =====
cargarGatos();
cargarMenu();
