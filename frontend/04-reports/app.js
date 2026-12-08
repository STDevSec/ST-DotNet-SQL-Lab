import { barChart, columnChart } from "../shared/charts.js";
import { API } from "../shared/config.js";
import { $, attempt, date, el, fillSelect, money, pager, query, request, show, start, table } from "../shared/ui.js";

const EMPTY = "No hay ventas con esos filtros.";
const filters = () => ({ from: $("#from").value, to: $("#to").value, regionId: $("#region").value });
const report = (name, extra = {}) => request(`${API.reports}/reports/${name}${query({ ...filters(), ...extra })}`);

function month(row) {
  const day = new Date(`${row.month}-01T00:00`);
  const name = (style) => day.toLocaleDateString("es-MX", { month: style });
  return { label: `${name("long")} ${day.getFullYear()}`, short: name("short"), value: row.revenue, units: row.units };
}

const tile = (label, value) => el("div", {}, el("span", {}, label), el("strong", {}, value));

const loadSales = (page = 1) => show($("#sales"), () => report("sales", { page, pageSize: 8 }), (result) => el("div", {}, table([
  { title: "Fecha", cell: (s) => date(s.saleDate) },
  { title: "Producto", cell: (s) => s.productName },
  { title: "Región", cell: (s) => s.regionName },
  { title: "Cantidad", num: true, cell: (s) => String(s.quantity) },
  { title: "Total", num: true, cell: (s) => money(s.total) },
], result.items), pager(result, loadSales)), EMPTY);

async function loadReports() {
  await Promise.all([
    show($("#summary"), () => report("summary"), (s) => el("div", { className: "tiles" },
      tile("Ingresos", money(s.totalRevenue)), tile("Piezas vendidas", s.totalUnits.toLocaleString("es-MX")),
      tile("Ventas", s.salesCount.toLocaleString("es-MX")), tile("Venta promedio", money(s.averageTicket)))),
    show($("#monthly"), () => report("monthly-sales"), (rows) => columnChart("Mes", rows.map(month)), EMPTY),
    show($("#top"), () => report("top-products", { top: 5 }),
      (rows) => barChart("Producto", rows.map((r) => ({ label: r.productName, value: r.revenue, units: r.units }))), EMPTY),
    show($("#regions"), () => report("sales-by-region"),
      (rows) => barChart("Región", rows.map((r) => ({ label: r.regionName, value: r.revenue, units: r.units }))), EMPTY),
    loadSales(),
  ]);
}

async function load() {
  await attempt(async () => fillSelect($("#region"), await request(`${API.reports}/regions`), "Todas"));
  await loadReports();
}

for (const id of ["#from", "#to", "#region"]) $(id).onchange = loadReports;
$("#clear").onclick = () => { for (const id of ["#from", "#to", "#region"]) $(id).value = ""; loadReports(); };
start(API.reports, load);
