// Utilidades comunes: peticiones, indicador de conexión, tablas, avisos y formularios.
// Todo lo que llega del backend se pinta con textContent: nunca como HTML (evita XSS).

const STATES = {
  offline: "Backend desconectado",
  connected: "Backend conectado",
  pending: "Endpoint pendiente de implementar",
  error: "Error de comunicación",
  ready: "Datos disponibles",
};

export const $ = (selector) => document.querySelector(selector);
export const money = (value) => value.toLocaleString("es-MX", { style: "currency", currency: "MXN" });
// "2025-02-10" es un día; "2025-02-10T15:30:00" es una hora UTC
export const date = (value) => new Date(value.length === 10 ? `${value}T00:00` : value.endsWith("Z") ? value : `${value}Z`).toLocaleDateString("es-MX");

/** Crea un elemento: el("td", { className: "num" }, "texto", otroElemento) */
export function el(tag, props = {}, ...children) {
  const node = Object.assign(document.createElement(tag), props);
  node.append(...children.filter((child) => child !== null && child !== undefined));
  return node;
}

export function setStatus(state) {
  const badge = $("#status");
  badge.dataset.state = state;
  badge.textContent = STATES[state];
}

export class ApiError extends Error {
  constructor(state, status, problem) {
    const first = problem?.errors && Object.values(problem.errors)[0]?.[0];
    super(problem?.detail || first || problem?.title || STATES[state]);
    Object.assign(this, { state, status, fields: problem?.errors ?? {} });
  }
}

/** Petición HTTP. Devuelve el JSON o lanza ApiError. Nunca inventa datos si el backend falla. */
export async function request(url, { method = "GET", body } = {}) {
  let response;
  try {
    response = await fetch(url, {
      method,
      headers: body ? { "Content-Type": "application/json" } : {},
      body: body && JSON.stringify(body),
    });
  } catch {
    setStatus("offline");
    throw new ApiError("offline", 0);
  }
  const text = await response.text();
  let data = null;
  try { data = text ? JSON.parse(text) : null; } catch { /* la respuesta no era JSON */ }
  if (response.ok) {
    setStatus("ready");
    return data;
  }
  const state = response.status === 501 ? "pending" : "error";
  // 400, 404 y 409 son respuestas normales del contrato: la comunicación sí funcionó
  if (response.status >= 500) setStatus(state);
  throw new ApiError(state, response.status, data);
}

/** Revisa /health y, cuando hay conexión, carga la pantalla. Reintenta si el backend está apagado. */
export async function start(api, load) {
  try {
    const health = await request(`${api}/health`);
    setStatus(health.database === "connected" ? "connected" : "error");
    if (health.database !== "connected") toast("La API responde, pero no alcanza la base de datos.", true);
  } catch (error) {
    if (error.state === "offline") setTimeout(() => start(api, load), 5000);
  }
  await load();
}

/** Muestra cargando, vacío, pendiente o error dentro de un contenedor. */
export async function show(container, task, render, emptyText = "No hay registros.") {
  container.setAttribute("aria-busy", "true");
  container.replaceChildren(el("div", { className: "state" }, el("div", { className: "spinner" }), "Cargando…"));
  try {
    const data = await task();
    const isEmpty = Array.isArray(data) ? data.length === 0 : data?.items?.length === 0;
    container.replaceChildren(isEmpty ? el("div", { className: "state" }, emptyText) : render(data));
    return data;
  } catch (error) {
    if (!(error instanceof ApiError)) throw error;
    const help = {
      offline: "Enciende el backend de este ejercicio. La pantalla se conectará sola.",
      pending: error.message.replace("Endpoint pendiente de implementar: ", "Sigue el "),
    }[error.state] ?? error.message;
    container.replaceChildren(el("div", { className: "state", role: "alert" }, el("strong", {}, STATES[error.state]), help));
    if (error.status >= 500 || error.status === 0) setStatus(error.state);
    return null;
  } finally {
    container.removeAttribute("aria-busy");
  }
}

/** columns: [{ title, num, cell: (fila) => texto o elemento }] */
export function table(columns, rows) {
  const line = (tag, value) => el("tr", {}, ...columns.map((c) => el(tag, { className: c.num ? "num" : "" }, value(c) ?? "")));
  return el("div", { className: "scroll" }, el("table", {},
    el("thead", {}, line("th", (c) => c.title)),
    el("tbody", {}, ...rows.map((row) => line("td", (c) => c.cell(row))))));
}

export function pager(page, go) {
  return el("div", { className: "pager" },
    el("button", { className: "small", disabled: page.page <= 1, onclick: () => go(page.page - 1) }, "Anterior"),
    `Página ${page.page} de ${Math.max(page.totalPages, 1)} (${page.totalItems})`,
    el("button", { className: "small", disabled: page.page >= page.totalPages, onclick: () => go(page.page + 1) }, "Siguiente"));
}

let toastTimer;
export function toast(message, isError = false) {
  $("#toast")?.remove();
  // Dentro del diálogo abierto, para que no quede tapado
  (document.querySelector("dialog[open]") ?? document.body).append(
    el("div", { id: "toast", className: isError ? "error" : "", role: isError ? "alert" : "status" }, message));
  clearTimeout(toastTimer);
  toastTimer = setTimeout(() => $("#toast")?.remove(), 5000);
}

/** Pide confirmación antes de algo que no se puede deshacer. */
export function confirmAction(message, action = "Eliminar") {
  return new Promise((resolve) => {
    const dialog = el("dialog", {},
      el("h2", {}, message),
      el("form", { method: "dialog", className: "buttons" },
        el("button", { value: "no", autofocus: true }, "Cancelar"),
        el("button", { value: "yes", className: "danger" }, action)));
    dialog.onclose = () => { dialog.remove(); resolve(dialog.returnValue === "yes"); };
    document.body.append(dialog);
    dialog.showModal();
  });
}

/** Pone cada error del backend junto a su campo. */
export function showFieldErrors(form, fields = {}) {
  const errors = Object.fromEntries(Object.entries(fields).map(([key, value]) => [key.toLowerCase(), value[0]]));
  for (const input of form.querySelectorAll("[name]")) {
    const message = errors[input.name.toLowerCase()] ?? "";
    input.setAttribute("aria-invalid", String(Boolean(message)));
    const slot = input.parentElement.querySelector(".field-error");
    if (slot) slot.textContent = message;
  }
}

/** Envía un formulario: bloquea el botón, muestra errores y avisa al terminar. */
export function onSubmit(form, send) {
  form.addEventListener("submit", async (event) => {
    event.preventDefault();
    const button = form.querySelector("button.primary");
    button.disabled = true;
    showFieldErrors(form);
    try {
      await send();
    } catch (error) {
      if (!(error instanceof ApiError)) throw error;
      showFieldErrors(form, error.fields);
      toast(error.message, true);
    } finally {
      button.disabled = false;
    }
  });
}

export async function attempt(action) {
  try { await action(); } catch (error) {
    if (!(error instanceof ApiError)) throw error;
    toast(error.message, true);
  }
}

export function fillSelect(select, items, placeholder) {
  const current = select.value;
  select.replaceChildren(el("option", { value: "" }, placeholder),
    ...items.map((item) => el("option", { value: item.id }, item.name)));
  select.value = current;
}

/** Convierte { a: 1, b: "" } en "?a=1" */
export function query(params) {
  const used = Object.entries(params).filter(([, value]) => value !== "" && value !== null && value !== undefined && value !== false);
  return used.length ? `?${new URLSearchParams(used)}` : "";
}

export function debounce(action, wait = 300) {
  let timer;
  return () => { clearTimeout(timer); timer = setTimeout(action, wait); };
}
