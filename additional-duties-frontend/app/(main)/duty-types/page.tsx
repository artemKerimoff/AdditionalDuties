"use client";

import type { FormEvent } from "react"
import { useEffect, useState } from "react"

const API_BASE = process.env.NEXT_PUBLIC_API_BASE ?? "http://localhost:5277/api";

type DutyTypeResponse = {
  dutyTypeId: string;
  description: string;
  paymentPerDay: number;
};

type DutyTypeForm = {
  description: string;
  paymentPerDay: string;
};

const blank: DutyTypeForm = {
  description: "",
  paymentPerDay: "",
};

export default function DutyTypesPage() {
  const [items, setItems] = useState<DutyTypeResponse[]>([]);
  const [form, setForm] = useState<DutyTypeForm>(blank);
  const [editingId, setEditingId] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    void load();
  }, []);

  async function load() {
    setError(null);
    try {
      const res = await fetch(`${API_BASE}/dutytypes`);
      const data = await res.json();
      setItems(data ?? []);
    } catch (err) {
      setError("Не удалось загрузить виды работ");
      console.error(err);
    }
  }

  async function save(e: FormEvent) {
    e.preventDefault();
    setError(null);
    const payload = {
      description: form.description,
      paymentPerDay: Number(form.paymentPerDay),
    };
    try {
      if (editingId) {
        const res = await fetch(`${API_BASE}/dutytypes/${editingId}`, {
          method: "PUT",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify(payload),
        });
        if (!res.ok) throw new Error("update failed");
      } else {
        const res = await fetch(`${API_BASE}/dutytypes`, {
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
      setError("Не удалось сохранить вид работы");
      console.error(err);
    }
  }

  async function remove(id: string) {
    setError(null);
    try {
      const res = await fetch(`${API_BASE}/dutytypes/${id}`, { method: "DELETE" });
      if (!res.ok) throw new Error("delete failed");
      await load();
    } catch (err) {
      setError("Не удалось удалить вид работы");
      console.error(err);
    }
  }

  function startEdit(item: DutyTypeResponse) {
    setEditingId(item.dutyTypeId);
    setForm({ description: item.description, paymentPerDay: String(item.paymentPerDay) });
  }

  return (
    <div className="space-y-6">
      <h1 className="text-2xl font-semibold">Виды работ</h1>

      {error && <div className="rounded-md bg-red-50 px-3 py-2 text-sm text-red-700">{error}</div>}

      <section className="rounded-lg border border-slate-200 bg-white p-4 shadow-sm">
        <h2 className="mb-3 text-lg font-semibold">{editingId ? "Редактировать" : "Создать"}</h2>
        <form className="grid gap-3 sm:grid-cols-2" onSubmit={save}>
          <input
            className="w-full rounded-md border border-slate-200 px-3 py-2 text-sm"
            placeholder="Описание"
            value={form.description}
            onChange={(e) => setForm({ ...form, description: e.target.value })}
            required
          />
          <input
            className="w-full rounded-md border border-slate-200 px-3 py-2 text-sm"
            placeholder="Оплата за день"
            type="number"
            step="0.01"
            value={form.paymentPerDay}
            onChange={(e) => setForm({ ...form, paymentPerDay: e.target.value })}
            required
          />
          <div className="sm:col-span-2 flex gap-2">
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
                <th className="px-3 py-2">Описание</th>
                <th className="px-3 py-2">Оплата/день</th>
                <th className="px-3 py-2">Действия</th>
              </tr>
            </thead>
            <tbody>
              {items.map((dt) => (
                <tr key={dt.dutyTypeId} className="border-b border-slate-100">
                  <td className="px-3 py-2">{dt.description}</td>
                  <td className="px-3 py-2">{dt.paymentPerDay}</td>
                  <td className="px-3 py-2 space-x-2">
                    <button
                      className="rounded-md bg-slate-900 px-3 py-1 text-xs font-medium text-white hover:bg-slate-800"
                      onClick={() => startEdit(dt)}
                    >
                      Редактировать
                    </button>
                    <button
                      className="rounded-md border border-red-200 px-3 py-1 text-xs font-medium text-red-700 hover:bg-red-50"
                      onClick={() => remove(dt.dutyTypeId)}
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
