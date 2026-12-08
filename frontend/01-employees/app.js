import { API } from "../shared/config.js";
import { $, attempt, confirmAction, date, debounce, el, fillSelect, money, onSubmit, query, request, show, showFieldErrors, start, table, toast } from "../shared/ui.js";

const form = $("#form");
let editingId = null;

const columns = [
  { title: "Nombre", cell: (e) => `${e.firstName} ${e.lastName}` },
  { title: "Correo", cell: (e) => e.email },
  { title: "Departamento", cell: (e) => e.departmentName },
  { title: "Salario", num: true, cell: (e) => money(e.salary) },
  { title: "Ingreso", cell: (e) => date(e.hireDate) },
  { title: "Estado", cell: (e) => el("span", { className: "tag" }, e.isActive ? "Activo" : "Inactivo") },
  { title: "", cell: (e) => el("div", { className: "actions" },
    el("button", { className: "small", ariaLabel: `Editar a ${e.firstName} ${e.lastName}`, onclick: () => edit(e.id) }, "Editar"),
    el("button", { className: "small danger", ariaLabel: `Eliminar a ${e.firstName} ${e.lastName}`, onclick: () => remove(e) }, "Eliminar")) },
];

const loadList = () => show($("#list"),
  () => request(`${API.employees}/employees${query({ search: $("#search").value.trim(), departmentId: $("#department").value })}`),
  (rows) => table(columns, rows), "No hay empleados con esos filtros.");

async function load() {
  await attempt(async () => {
    const departments = await request(`${API.employees}/departments`);
    fillSelect($("#department"), departments, "Todos");
    fillSelect(form.departmentId, departments, "Elige uno");
  });
  await loadList();
}

function open(title, employee) {
  $("#editor-title").textContent = title;
  form.reset();
  showFieldErrors(form);
  for (const name of ["firstName", "lastName", "email", "departmentId", "salary", "hireDate"]) form[name].value = employee?.[name] ?? "";
  form.isActive.checked = employee?.isActive ?? true;
  editingId = employee?.id ?? null;
  $("#editor").showModal();
}

const edit = (id) => attempt(async () => open("Editar empleado", await request(`${API.employees}/employees/${id}`)));

async function remove(employee) {
  if (!await confirmAction(`¿Eliminar a ${employee.firstName} ${employee.lastName}?`)) return;
  await attempt(async () => {
    await request(`${API.employees}/employees/${employee.id}`, { method: "DELETE" });
    toast("Empleado eliminado.");
    await loadList();
  });
}

onSubmit(form, async () => {
  const body = {
    firstName: form.firstName.value, lastName: form.lastName.value, email: form.email.value,
    departmentId: Number(form.departmentId.value), salary: Number(form.salary.value),
    hireDate: form.hireDate.value || null, isActive: form.isActive.checked,
  };
  await request(`${API.employees}/employees${editingId ? `/${editingId}` : ""}`, { method: editingId ? "PUT" : "POST", body });
  $("#editor").close();
  toast("Empleado guardado.");
  await loadList();
});

$("#new").onclick = () => open("Nuevo empleado");
$("#cancel").onclick = () => $("#editor").close();
$("#search").oninput = debounce(loadList);
$("#department").onchange = loadList;
start(API.employees, load);
