// Gráficas con HTML y CSS, sin librerías. Cada una incluye su tabla de datos.
import { $, el, money, table } from "./ui.js";

const short = (value) => value.toLocaleString("es-MX", { style: "currency", currency: "MXN", notation: "compact", maximumFractionDigits: 1 });

/** Muestra el dato exacto al pasar el mouse o al enfocar con el teclado. */
function withTip(node, text) {
  const open = () => {
    $("#tip")?.remove();
    const tip = el("div", { id: "tip" }, text);
    document.body.append(tip);
    const box = node.getBoundingClientRect();
    const left = box.left + box.width / 2 - tip.offsetWidth / 2;
    tip.style.left = `${Math.min(Math.max(8, left), innerWidth - tip.offsetWidth - 8)}px`;
    tip.style.top = `${Math.max(8, box.top - tip.offsetHeight - 6)}px`;
  };
  const close = () => $("#tip")?.remove();
  Object.assign(node, { tabIndex: 0, ariaLabel: text, role: "img", onmouseenter: open, onfocus: open, onmouseleave: close, onblur: close });
  return node;
}

const tip = (row) => `${row.label}: ${money(row.value)} (${row.units} piezas)`;

const dataTable = (title, rows) => el("details", {}, el("summary", {}, "Ver datos en tabla"), table([
  { title, cell: (r) => r.label },
  { title: "Ingresos", num: true, cell: (r) => money(r.value) },
  { title: "Piezas", num: true, cell: (r) => String(r.units) },
], rows));

/** rows: [{ label, short, value, units }] */
export function columnChart(title, rows) {
  const max = Math.max(...rows.map((r) => r.value));
  const height = (row) => `${(row.value / max) * 90}%`;
  return el("div", {},
    el("div", { className: "columns" }, ...rows.map((row) => {
      const bar = el("div", { className: "bar" });
      bar.style.height = height(row);
      const slot = withTip(el("div", { className: "slot" }, bar), tip(row));
      if (row.value === max) {
        const value = el("span", { className: "value" }, short(row.value));
        value.style.bottom = height(row);
        slot.append(value);
      }
      return slot;
    })),
    el("div", { className: "months", ariaHidden: "true" }, ...rows.map((row) => el("span", {}, row.short))),
    dataTable(title, rows));
}

export function barChart(title, rows) {
  const max = Math.max(...rows.map((r) => r.value));
  return el("div", {}, el("div", { className: "bars" }, ...rows.flatMap((row) => {
    const bar = el("div", { className: "bar" });
    bar.style.width = `${(row.value / max) * 100}%`;
    return [el("span", {}, row.label), withTip(el("div", { className: "track" }, bar), tip(row)), el("span", { className: "num" }, short(row.value))];
  })), dataTable(title, rows));
}
