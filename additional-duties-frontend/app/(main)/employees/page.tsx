"use client";

import type { FormEvent } from "react"
import { useEffect, useState } from "react"

const API_BASE = process.env.NEXT_PUBLIC_API_BASE ?? "http://localhost:5277/api";

type EmployeeResponse = {
  employeeId: string;
  firstName: string;
  lastName: string;
  patronymic?: string | null;
  salary: number;
};

type EmployeeForm = {
  firstName: string;
  lastName: string;
  patronymic: string;
  salary: string;
};

const blank: EmployeeForm = {
  firstName: "",
  lastName: "",
  patronymic: "",
  salary: "",
};

export default function EmployeesPage() {
  const [items, setItems] = useState<EmployeeResponse[]>([]);
  const [form, setForm] = useState<EmployeeForm>(blank);
  const [editingId, setEditingId] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    void load();
  }, []);

  async function load() {
    setError(null);
    try {
      const res = await fetch(`${API_BASE}/employees`);
      const data = await res.json();
      setItems(data ?? []);
    } catch (err) {
      setError("Не удалось загрузить сотрудников");
      console.error(err);
    }
  }

  async function save(e: FormEvent) {
    e.preventDefault();
    setError(null);
    const payload = {
      firstName: form.firstName,
      lastName: form.lastName,
      patronymic: form.patronymic || null,
      salary: Number(form.salary),
    };
    try {
      if (editingId) {
        const res = await fetch(`${API_BASE}/employees/${editingId}`, {
          method: "PUT",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify(payload),
        });
        if (!res.ok) throw new Error("update failed");
      } else {
        const res = await fetch(`${API_BASE}/employees`, {
          method: "POST",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify(payload),
        });
        if (!res.ok) throw new Error("create failed");
      }
      setForm(blank);
      setEditingId(null);
      await load();
    } catch (err) {
      setError("Не удалось сохранить сотрудника");
      console.error(err);
    }
  }

  async function remove(id: string) {
    setError(null);
    try {
      const res = await fetch(`${API_BASE}/employees/${id}`, { method: "DELETE" });
      if (!res.ok) throw new Error("delete failed");
      await load();
    } catch (err) {
      setError("Не удалось удалить сотрудника");
      console.error(err);
    }
  }

  function startEdit(item: EmployeeResponse) {
    setEditingId(item.employeeId);
    setForm({
      firstName: item.firstName,
      lastName: item.lastName,
      patronymic: item.patronymic ?? "",
      salary: String(item.salary),
    });
  }

  return (
    <div className="space-y-6">
      <h1 className="text-2xl font-semibold">Сотрудники</h1>

      {error && <div className="rounded-md bg-red-50 px-3 py-2 text-sm text-red-700">{error}</div>}

      <section className="rounded-lg border border-slate-200 bg-white p-4 shadow-sm">
        <h2 className="mb-3 text-lg font-semibold">{editingId ? "Редактировать" : "Создать"}</h2>
        <form className="grid gap-3 sm:grid-cols-2 lg:grid-cols-3" onSubmit={save}>
          <input
            className="w-full rounded-md border border-slate-200 px-3 py-2 text-sm"
            placeholder="Фамилия"
            value={form.lastName}
            onChange={(e) => setForm({ ...form, lastName: e.target.value })}
            required
          />
          <input
            className="w-full rounded-md border border-slate-200 px-3 py-2 text-sm"
            placeholder="Имя"
            value={form.firstName}
            onChange={(e) => setForm({ ...form, firstName: e.target.value })}
            required
          />
          <input
            className="w-full rounded-md border border-slate-200 px-3 py-2 text-sm"
            placeholder="Отчество"
            value={form.patronymic}
            onChange={(e) => setForm({ ...form, patronymic: e.target.value })}
          />
          <input
            className="w-full rounded-md border border-slate-200 px-3 py-2 text-sm"
            placeholder="Оклад"
            type="number"
            step="0.01"
            value={form.salary}
            onChange={(e) => setForm({ ...form, salary: e.target.value })}
            required
          />
          <div className="sm:col-span-2 lg:col-span-3 flex gap-2">
            <button
              type="submit"
              className="rounded-md bg-slate-900 px-4 py-2 text-sm font-medium text-white hover:bg-slate-800"
            >
              {editingId ? "Сохранить" : "Создать"}
            </button>
            {editingId && (
              <button
                type="button"
                className="rounded-md px-4 py-2 text-sm font-medium text-slate-700 hover:bg-slate-100"
                onClick={() => {
                  setEditingId(null);
                  setForm(blank);
                }}
              >
                Отмена
              </button>
            )}
          </div>
        </form>
      </section>

      <section className="rounded-lg border border-slate-200 bg-white p-4 shadow-sm">
        <h2 className="mb-3 text-lg font-semibold">Список</h2>
        <div className="overflow-auto">
          <table className="min-w-full text-left text-sm">
            <thead className="bg-slate-100 text-slate-700">
              <tr>
                <th className="px-3 py-2">ФИО</th>
                <th className="px-3 py-2">Оклад</th>
                <th className="px-3 py-2">Действия</th>
              </tr>
            </thead>
            <tbody>
              {items.map((emp) => (
                <tr key={emp.employeeId} className="border-b border-slate-100">
                  <td className="px-3 py-2">
                    {[emp.lastName, emp.firstName, emp.patronymic].filter(Boolean).join(" ")}
                  </td>
                  <td className="px-3 py-2">{emp.salary}</td>
                  <td className="px-3 py-2 space-x-2">
                    <button
                      className="rounded-md bg-slate-900 px-3 py-1 text-xs font-medium text-white hover:bg-slate-800"
                      onClick={() => startEdit(emp)}
                    >
                      Редактировать
                    </button>
                    <button
                      className="rounded-md border border-red-200 px-3 py-1 text-xs font-medium text-red-700 hover:bg-red-50"
                      onClick={() => remove(emp.employeeId)}
                    >
                      Удалить
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </section>
    </div>
  );
}
