import { API } from "../shared/config.js";
import { $, attempt, confirmAction, date, debounce, el, fillSelect, money, onSubmit, pager, query, request, show, showFieldErrors, start, table, toast } from "../shared/ui.js";

const form = $("#form");
const movementForm = $("#movement-form");
let editingId = null;
let current = null;
let page = 1;

const columns = [
  { title: "SKU", cell: (p) => p.sku },
  { title: "Producto", cell: (p) => p.name },
  { title: "Categoría", cell: (p) => p.categoryName },
  { title: "Precio", num: true, cell: (p) => money(p.price) },
  { title: "Stock", num: true, cell: (p) => String(p.stock) },
  { title: "", cell: (p) => p.isLowStock ? el("span", { className: "tag warn" }, "Stock bajo") : "" },
  { title: "", cell: (p) => el("div", { className: "actions" },
    el("button", { className: "small", ariaLabel: `Movimientos de ${p.name}`, onclick: () => openMovements(p) }, "Stock"),
    el("button", { className: "small", ariaLabel: `Editar ${p.name}`, onclick: () => edit(p.id) }, "Editar"),
    el("button", { className: "small danger", ariaLabel: `Eliminar ${p.name}`, onclick: () => remove(p) }, "Eliminar")) },
];

function loadList(target = page) {
  page = target;
  const params = query({ search: $("#search").value.trim(), categoryId: $("#category").value, lowStock: $("#low").checked, page, pageSize: 8 });
  return show($("#list"), () => request(`${API.inventory}/products${params}`),
    (result) => el("div", {}, table(columns, result.items), pager(result, loadList)), "No hay productos con esos filtros.");
}

async function load() {
  await attempt(async () => {
    const categories = await request(`${API.inventory}/categories`);
    fillSelect($("#category"), categories, "Todas");
    fillSelect(form.categoryId, categories, "Elige una");
  });
  await loadList();
}

function open(title, product) {
  $("#editor-title").textContent = title;
  showFieldErrors(form);
  for (const name of ["sku", "name", "categoryId", "price", "minStock"]) form.elements[name].value = product?.[name] ?? "";
  editingId = product?.id ?? null;
  $("#editor").showModal();
}

const edit = (id) => attempt(async () => open("Editar producto", await request(`${API.inventory}/products/${id}`)));

async function remove(product) {
  if (!await confirmAction(`¿Eliminar ${product.name}?`)) return;
  await attempt(async () => {
    await request(`${API.inventory}/products/${product.id}`, { method: "DELETE" });
    toast("Producto eliminado.");
    await loadList(1);
  });
}

const loadHistory = () => show($("#history"), () => request(`${API.inventory}/products/${current.id}/movements`),
  (rows) => table([
    { title: "Fecha", cell: (m) => date(m.createdAt) },
    { title: "Tipo", cell: (m) => (m.type === "IN" ? "Entrada" : "Salida") },
    { title: "Cantidad", num: true, cell: (m) => String(m.quantity) },
    { title: "Motivo", cell: (m) => m.reason },
  ], rows), "Este producto no tiene movimientos.");

function openMovements(product) {
  current = product;
  $("#movements-title").textContent = `${product.name}: ${product.stock} en stock`;
  movementForm.reset();
  showFieldErrors(movementForm);
  $("#movements").showModal();
  loadHistory();
}

onSubmit(form, async () => {
  const value = (name) => form.elements[name].value;
  const body = { sku: value("sku"), name: value("name"), categoryId: Number(value("categoryId")), price: Number(value("price")), minStock: Number(value("minStock")) };
  await request(`${API.inventory}/products${editingId ? `/${editingId}` : ""}`, { method: editingId ? "PUT" : "POST", body });
  $("#editor").close();
  toast("Producto guardado.");
  await loadList();
});

onSubmit(movementForm, async () => {
  const { type, quantity, reason } = movementForm.elements;
  const result = await request(`${API.inventory}/products/${current.id}/movements`,
    { method: "POST", body: { type: type.value, quantity: Number(quantity.value), reason: reason.value } });
  $("#movements-title").textContent = `${current.name}: ${result.newStock} en stock`;
  movementForm.reset();
  toast("Movimiento registrado.");
  await Promise.all([loadHistory(), loadList()]);
});

$("#new").onclick = () => open("Nuevo producto");
document.querySelectorAll("[data-close]").forEach((button) => { button.onclick = () => button.closest("dialog").close(); });
$("#search").oninput = debounce(() => loadList(1));
$("#category").onchange = $("#low").onchange = () => loadList(1);
start(API.inventory, load);
