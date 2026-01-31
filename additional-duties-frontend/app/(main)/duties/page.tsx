"use client";

import type { FormEvent } from "react"
import { useEffect, useMemo, useState } from "react"

const API_BASE = process.env.NEXT_PUBLIC_API_BASE ?? "http://localhost:5277/api";

type EmployeeResponse = {
  employeeId: string;
  firstName: string;
  lastName: string;
  patronymic?: string | null;
  salary: number;
};

type DutyTypeResponse = {
  dutyTypeId: string;
  description: string;
  paymentPerDay: number;
};

type DutyResponse = {
  dutyTypeId: string;
  employeeId: string;
  dateStart: string; // yyyy-MM-dd
  dateEnd?: string | null;
};

type DutyRow = DutyResponse & {
  employeeName: string;
  dutyTypeName: string;
};

type FilterState = {
  dutyTypeId: string;
  employeeId: string;
  dateStartFrom: string;
  dateStartTo: string;
  dateEndFrom: string;
  dateEndTo: string;
};

type CreateDuty = {
  dutyTypeId: string;
  employeeId: string;
  dateStart: string;
  dateEnd: string;
};

const initialFilters: FilterState = {
  dutyTypeId: "",
  employeeId: "",
  dateStartFrom: "",
  dateStartTo: "",
  dateEndFrom: "",
  dateEndTo: "",
};

const initialDuty: CreateDuty = {
  dutyTypeId: "",
  employeeId: "",
  dateStart: "",
  dateEnd: "",
};

export default function DutiesPage() {
  const [employees, setEmployees] = useState<EmployeeResponse[]>([]);
  const [dutyTypes, setDutyTypes] = useState<DutyTypeResponse[]>([]);
  const [duties, setDuties] = useState<DutyResponse[]>([]);
  const [loading, setLoading] = useState(false);
  const [filters, setFilters] = useState<FilterState>(initialFilters);
  const [newDuty, setNewDuty] = useState<CreateDuty>(initialDuty);
  const [dateDraft, setDateDraft] = useState<Record<string, string>>({});
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    void loadReferenceData();
  }, []);

  useEffect(() => {
    void loadDuties();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [filters]);

  const employeeName = (id: string) => {
    const e = employees.find((x) => x.employeeId === id);
    if (!e) return "";
    return [e.lastName, e.firstName, e.patronymic].filter(Boolean).join(" ");
  };

  const dutyTypeName = (id: string) => {
    const d = dutyTypes.find((x) => x.dutyTypeId === id);
    return d?.description ?? "";
  };

  const queryString = useMemo(() => {
    const params = new URLSearchParams();
    if (filters.dutyTypeId) params.set("dutyTypeId", filters.dutyTypeId);
    if (filters.employeeId) params.set("employeeId", filters.employeeId);
    if (filters.dateStartFrom) params.set("dateStartFrom", filters.dateStartFrom);
    if (filters.dateStartTo) params.set("dateStartTo", filters.dateStartTo);
    if (filters.dateEndFrom) params.set("dateEndFrom", filters.dateEndFrom);
    if (filters.dateEndTo) params.set("dateEndTo", filters.dateEndTo);
    return params.toString();
  }, [filters]);

  async function loadReferenceData() {
    try {
      const [empRes, dtRes] = await Promise.all([
        fetch(`${API_BASE}/employees`).then((r) => r.json()),
        fetch(`${API_BASE}/dutytypes`).then((r) => r.json()),
      ]);
      setEmployees(empRes ?? []);
      setDutyTypes(dtRes ?? []);
    } catch (err) {
      setError("Не удалось загрузить справочники");
      console.error(err);
    }
  }

  async function loadDuties() {
    setLoading(true);
    setError(null);
    try {
      const url = `${API_BASE}/duties/filter${queryString ? `?${queryString}` : ""}`;
      const res = await fetch(url);
      if (!res.ok) throw new Error("failed to load duties");
      const data = await res.json();
      setDuties(data ?? []);
    } catch (err) {
      setError("Не удалось загрузить обязанности");
      console.error(err);
    } finally {
      setLoading(false);
    }
  }

  async function createDuty(e: FormEvent) {
    e.preventDefault();
    setError(null);
    try {
      const payload = {
        dutyTypeId: newDuty.dutyTypeId,
        employeeId: newDuty.employeeId,
        dateStart: newDuty.dateStart,
        dateEnd: newDuty.dateEnd || null,
      };
      const res = await fetch(`${API_BASE}/duties`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(payload),
      });
      if (!res.ok) throw new Error("create failed");
      setNewDuty(initialDuty);
      await loadDuties();
    } catch (err) {
      setError("Не удалось создать запись");
      console.error(err);
    }
  }

  async function updateDuty(duty: DutyResponse, newDateEnd: string) {
    setError(null);
    try {
      const res = await fetch(
        `${API_BASE}/duties/${duty.employeeId}/${duty.dutyTypeId}/${duty.dateStart}`,
        {
          method: "PUT",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify({ dateEnd: newDateEnd || null }),
        }
      );
      if (!res.ok) throw new Error("update failed");
      await loadDuties();
    } catch (err) {
      setError("Не удалось обновить запись");
      console.error(err);
    }
  }

  async function deleteDuty(duty: DutyResponse) {
    setError(null);
    try {
      const res = await fetch(
        `${API_BASE}/duties/${duty.employeeId}/${duty.dutyTypeId}/${duty.dateStart}`,
        { method: "DELETE" }
      );
      if (!res.ok) throw new Error("delete failed");
      await loadDuties();
    } catch (err) {
      setError("Не удалось удалить запись");
      console.error(err);
    }
  }

  async function download(format: "excel" | "word") {
    const url = `${API_BASE}/duties/export/${format}${queryString ? `?${queryString}` : ""}`;
    const res = await fetch(url);
    if (!res.ok) {
      setError("Не удалось скачать файл");
      return;
    }
    const blob = await res.blob();
    const href = URL.createObjectURL(blob);
    const link = document.createElement("a");
    link.href = href;
    link.download = format === "excel" ? "duties.xlsx" : "duties.docx";
    link.click();
    URL.revokeObjectURL(href);
  }

  function openReport() {
    const url = `${window.location.origin}/report${queryString ? `?${queryString}` : ""}`;
    window.open(url, "_blank", "noopener,noreferrer");
  }

  const rows: DutyRow[] = useMemo(() => {
    return duties.map((d) => ({
      ...d,
      employeeName: employeeName(d.employeeId),
      dutyTypeName: dutyTypeName(d.dutyTypeId),
    }));
  }, [duties, employees, dutyTypes]);

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-center justify-between gap-4">
        <h1 className="text-2xl font-semibold">Обязанности</h1>
        <div className="flex gap-2">
          <button
            onClick={() => download("word")}
            className="rounded-md bg-white px-4 py-2 text-sm font-medium shadow-sm ring-1 ring-slate-200 hover:bg-slate-100"
          >
            Экспорт Word
          </button>
          <button
            onClick={() => download("excel")}
            className="rounded-md bg-slate-900 px-4 py-2 text-sm font-medium text-white shadow-sm hover:bg-slate-800"
          >
            Экспорт Excel
          </button>
          <button
            type="button"
            className="rounded-md border border-slate-200 px-4 py-2 text-sm font-medium text-slate-700 hover:bg-slate-100"
            onClick={openReport}
          >
            HTML отчёт
          </button>
        </div>
      </div>

      {error && <div className="rounded-md bg-red-50 px-3 py-2 text-sm text-red-700">{error}</div>}

      <section className="rounded-lg border border-slate-200 bg-white p-4 shadow-sm">
        <h2 className="mb-3 text-lg font-semibold">Фильтры</h2>
        <div className="grid gap-3 sm:grid-cols-3 lg:grid-cols-6">
          <select
            className="h-10 w-full self-end rounded-md border border-slate-200 px-3 py-2 text-sm"
            value={filters.dutyTypeId}
            onChange={(e) => setFilters({ ...filters, dutyTypeId: e.target.value })}
          >
            <option value="">Вид работы</option>
            {dutyTypes.map((dt) => (
              <option key={dt.dutyTypeId} value={dt.dutyTypeId}>
                {dt.description}
              </option>
            ))}
          </select>
          <select
            className="h-10 w-full self-end rounded-md border border-slate-200 px-3 py-2 text-sm"
            value={filters.employeeId}
            onChange={(e) => setFilters({ ...filters, employeeId: e.target.value })}
          >
            <option value="">Сотрудник</option>
            {employees.map((emp) => (
              <option key={emp.employeeId} value={emp.employeeId}>
                {[emp.lastName, emp.firstName, emp.patronymic].filter(Boolean).join(" ")}
              </option>
            ))}
          </select>
          <label className="flex flex-col gap-1 text-xs text-slate-600">
            <span>Дата начала — с</span>
            <input
              type="date"
              className="w-full rounded-md border border-slate-200 px-3 py-2 text-sm"
              value={filters.dateStartFrom}
              onChange={(e) => setFilters({ ...filters, dateStartFrom: e.target.value })}
            />
          </label>
          <label className="flex flex-col gap-1 text-xs text-slate-600">
            <span>Дата начала — по</span>
            <input
              type="date"
              className="w-full rounded-md border border-slate-200 px-3 py-2 text-sm"
              value={filters.dateStartTo}
              onChange={(e) => setFilters({ ...filters, dateStartTo: e.target.value })}
            />
          </label>
          <label className="flex flex-col gap-1 text-xs text-slate-600">
            <span>Дата окончания — с</span>
            <input
              type="date"
              className="w-full rounded-md border border-slate-200 px-3 py-2 text-sm"
              value={filters.dateEndFrom}
              onChange={(e) => setFilters({ ...filters, dateEndFrom: e.target.value })}
            />
          </label>
          <label className="flex flex-col gap-1 text-xs text-slate-600">
            <span>Дата окончания — по</span>
            <input
              type="date"
              className="w-full rounded-md border border-slate-200 px-3 py-2 text-sm"
              value={filters.dateEndTo}
              onChange={(e) => setFilters({ ...filters, dateEndTo: e.target.value })}
            />
          </label>
        </div>
        <div className="mt-3 flex gap-2 text-sm">
          <button
            className="rounded-md px-3 py-2 font-medium text-slate-700 hover:bg-slate-100"
            onClick={() => setFilters(initialFilters)}
          >
            Сбросить
          </button>
          {loading && <span className="text-slate-500">Загрузка...</span>}
        </div>
      </section>

      <section className="rounded-lg border border-slate-200 bg-white p-4 shadow-sm">
        <h2 className="mb-3 text-lg font-semibold">Новая обязанность</h2>
        <form className="grid gap-3 sm:grid-cols-2 lg:grid-cols-4" onSubmit={createDuty}>
          <select
            className="h-10 w-full self-end rounded-md border border-slate-200 px-3 py-2 text-sm"
            required
            value={newDuty.dutyTypeId}
            onChange={(e) => setNewDuty({ ...newDuty, dutyTypeId: e.target.value })}
          >
            <option value="">Вид работы</option>
            {dutyTypes.map((dt) => (
              <option key={dt.dutyTypeId} value={dt.dutyTypeId}>
                {dt.description}
              </option>
            ))}
          </select>
          <select
            className="h-10 w-full self-end rounded-md border border-slate-200 px-3 py-2 text-sm"
            required
            value={newDuty.employeeId}
            onChange={(e) => setNewDuty({ ...newDuty, employeeId: e.target.value })}
          >
            <option value="">Сотрудник</option>
            {employees.map((emp) => (
              <option key={emp.employeeId} value={emp.employeeId}>
                {[emp.lastName, emp.firstName, emp.patronymic].filter(Boolean).join(" ")}
              </option>
            ))}
          </select>
          <label className="flex flex-col gap-1 text-xs text-slate-600">
            <span>Дата начала</span>
            <input
              type="date"
              className="w-full rounded-md border border-slate-200 px-3 py-2 text-sm"
              required
              value={newDuty.dateStart}
              onChange={(e) => setNewDuty({ ...newDuty, dateStart: e.target.value })}
            />
          </label>
          <label className="flex flex-col gap-1 text-xs text-slate-600">
            <span>Дата окончания</span>
            <input
              type="date"
              className="w-full rounded-md border border-slate-200 px-3 py-2 text-sm"
              value={newDuty.dateEnd}
              onChange={(e) => setNewDuty({ ...newDuty, dateEnd: e.target.value })}
              placeholder="Необязательно"
            />
          </label>
          <div className="sm:col-span-2 lg:col-span-4 flex justify-end">
            <button
              type="submit"
              className="rounded-md bg-slate-900 px-4 py-2 text-sm font-medium text-white hover:bg-slate-800"
            >
              Создать
            </button>
          </div>
        </form>
      </section>

      <section className="rounded-lg border border-slate-200 bg-white p-4 shadow-sm">
        <h2 className="mb-3 text-lg font-semibold">Список</h2>
        {rows.length === 0 && !loading && (
          <div className="text-sm text-slate-500">Нет данных</div>
        )}
        {rows.length > 0 && (
          <div className="overflow-auto">
            <table className="min-w-full text-left text-sm">
              <thead className="bg-slate-100 text-slate-700">
                <tr>
                  <th className="px-3 py-2">Сотрудник</th>
                  <th className="px-3 py-2">Вид работы</th>
                  <th className="px-3 py-2">Оплата/день</th>
                  <th className="px-3 py-2">Дата начала</th>
                  <th className="px-3 py-2">Дата окончания</th>
                  <th className="px-3 py-2">Действия</th>
                </tr>
              </thead>
              <tbody>
                {rows.map((duty) => {
                  const dutyType = dutyTypes.find((x) => x.dutyTypeId === duty.dutyTypeId);
                  const key = `${duty.employeeId}-${duty.dutyTypeId}-${duty.dateStart}`;
                  const endDraft = dateDraft[key] ?? duty.dateEnd ?? "";
                  return (
                    <tr key={key} className="border-b border-slate-100">
                      <td className="px-3 py-2 whitespace-nowrap">{duty.employeeName}</td>
                      <td className="px-3 py-2">{duty.dutyTypeName}</td>
                      <td className="px-3 py-2">{dutyType?.paymentPerDay ?? 0}</td>
                      <td className="px-3 py-2">{duty.dateStart}</td>
                      <td className="px-3 py-2">
                        <input
                          type="date"
                          className="rounded-md border border-slate-200 px-2 py-1 text-sm"
                          value={endDraft}
                          onChange={(e) =>
                            setDateDraft((prev) => ({ ...prev, [key]: e.target.value }))
                          }
                        />
                      </td>
                      <td className="px-3 py-2 space-x-2 whitespace-nowrap">
                        <button
                          className="rounded-md bg-slate-900 px-3 py-1 text-xs font-medium text-white hover:bg-slate-800"
                          onClick={() => updateDuty(duty, endDraft)}
                        >
                          Сохранить
                        </button>
                        <button
                          className="rounded-md border border-red-200 px-3 py-1 text-xs font-medium text-red-700 hover:bg-red-50"
                          onClick={() => deleteDuty(duty)}
                        >
                          Удалить
                        </button>
                      </td>
                    </tr>
                  );
                })}
              </tbody>
            </table>
          </div>
        )}
      </section>
    </div>
  );
}
