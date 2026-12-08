import { API } from "../shared/config.js";
import { $, attempt, confirmAction, date, el, fillSelect, money, onSubmit, query, request, show, start, table, toast } from "../shared/ui.js";

const form = $("#form");
let quantities = new Map(); // id del producto -> { input, product }

const statusName = (status) => (status === "CONFIRMED" ? "Confirmado" : "Cancelado");

function updateTotal() {
  let total = 0;
  for (const { input, product } of quantities.values()) total += Number(input.value) * product.price;
  $("#total").textContent = `Total: ${money(total)}`;
}

const loadProducts = () => show($("#products"), () => request(`${API.orders}/products`), (rows) => {
  quantities = new Map(rows.map((product) => [product.id, {
    product, input: el("input", { type: "number", min: 0, placeholder: "0", ariaLabel: `Cantidad de ${product.name}`, oninput: updateTotal }),
  }]));
  updateTotal();
  return table([
    { title: "Producto", cell: (p) => p.name },
    { title: "Precio", num: true, cell: (p) => money(p.price) },
    { title: "Stock", num: true, cell: (p) => String(p.stock) },
    { title: "Cantidad", cell: (p) => quantities.get(p.id).input },
  ], rows);
});

const loadOrders = () => show($("#list"), () => request(`${API.orders}/orders${query({ status: $("#filter").value })}`), (rows) => table([
  { title: "Folio", cell: (o) => String(o.id) },
  { title: "Cliente", cell: (o) => o.customerName },
  { title: "Fecha", cell: (o) => date(o.createdAt) },
  { title: "Total", num: true, cell: (o) => money(o.total) },
  { title: "Estado", cell: (o) => el("span", { className: "tag" }, statusName(o.status)) },
  { title: "", cell: (o) => el("div", { className: "actions" },
    el("button", { className: "small", ariaLabel: `Ver pedido ${o.id}`, onclick: () => openDetail(o.id) }, "Ver"),
    o.status === "CONFIRMED" ? el("button", { className: "small danger", ariaLabel: `Cancelar pedido ${o.id}`, onclick: () => cancel(o.id) }, "Cancelar") : null) },
], rows), "No hay pedidos.");

async function load() {
  await attempt(async () => fillSelect(form.elements.customerId, await request(`${API.orders}/customers`), "Elige uno"));
  await loadProducts();
  await loadOrders();
}

const openDetail = (id) => attempt(async () => {
  const order = await request(`${API.orders}/orders/${id}`);
  $("#detail-title").textContent = `Pedido ${order.id} · ${order.customerName}`;
  $("#detail-body").replaceChildren(table([
    { title: "Producto", cell: (i) => i.productName },
    { title: "Cantidad", num: true, cell: (i) => String(i.quantity) },
    { title: "Precio", num: true, cell: (i) => money(i.unitPrice) },
    { title: "Subtotal", num: true, cell: (i) => money(i.subtotal) },
  ], order.items), el("p", { className: "num" }, `Total: ${money(order.total)}`));
  $("#detail").showModal();
});

async function cancel(id) {
  if (!await confirmAction(`¿Cancelar el pedido ${id}? El stock regresa al almacén.`, "Sí, cancelar pedido")) return;
  await attempt(async () => {
    await request(`${API.orders}/orders/${id}/cancel`, { method: "POST" });
    toast("Pedido cancelado.");
    await Promise.all([loadProducts(), loadOrders()]);
  });
}

onSubmit(form, async () => {
  const items = [...quantities].map(([productId, { input }]) => ({ productId, quantity: Number(input.value) })).filter((item) => item.quantity !== 0);
  const order = await request(`${API.orders}/orders`, { method: "POST", body: { customerId: Number(form.elements.customerId.value), items } });
  toast(`Pedido ${order.id} creado.`);
  form.reset();
  await Promise.all([loadProducts(), loadOrders()]);
});

$("[data-close]").onclick = () => $("#detail").close();
$("#filter").onchange = loadOrders;
start(API.orders, load);
