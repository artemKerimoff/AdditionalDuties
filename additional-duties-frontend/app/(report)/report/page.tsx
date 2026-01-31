"use client";

import { useSearchParams } from "next/navigation";
import { useEffect, useMemo, useState } from "react";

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
  dateStart: string;
  dateEnd?: string | null;
};

export default function ReportPage() {
  const search = useSearchParams();
  const [employees, setEmployees] = useState<EmployeeResponse[]>([]);
  const [dutyTypes, setDutyTypes] = useState<DutyTypeResponse[]>([]);
  const [duties, setDuties] = useState<DutyResponse[]>([]);
  const [error, setError] = useState<string | null>(null);

  const queryString = useMemo(() => {
    const params = new URLSearchParams();
    ["dutyTypeId", "employeeId", "dateStartFrom", "dateStartTo", "dateEndFrom", "dateEndTo"].forEach((key) => {
      const value = search.get(key);
      if (value) params.set(key, value);
    });
    return params.toString();
  }, [search]);

  useEffect(() => {
    void loadReference();
  }, []);

  useEffect(() => {
    void loadDuties();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [queryString]);

  async function loadReference() {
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
    setError(null);
    try {
      const url = `${API_BASE}/duties/filter${queryString ? `?${queryString}` : ""}`;
      const res = await fetch(url);
      if (!res.ok) throw new Error("load failed");
      const data = await res.json();
      setDuties(data ?? []);
    } catch (err) {
      setError("Не удалось загрузить данные");
      console.error(err);
    }
  }

  const employeeName = (id: string) => {
    const e = employees.find((x) => x.employeeId === id);
    if (!e) return "";
    return [e.lastName, e.firstName, e.patronymic].filter(Boolean).join(" ");
  };

  const dutyTypeName = (id: string) => dutyTypes.find((x) => x.dutyTypeId === id)?.description ?? "";

  return (
    <div className="mx-auto max-w-6xl bg-white p-6">
      <div className="mb-4 flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-semibold">HTML отчёт</h1>
          {error && <div className="text-sm text-red-600">{error}</div>}
        </div>
        <button
          className="no-print rounded-md bg-slate-900 px-4 py-2 text-sm font-medium text-white hover:bg-slate-800"
          onClick={() => window.print()}
        >
          Печать / PDF
        </button>
      </div>
      <table className="min-w-full border border-slate-200 text-sm">
        <thead className="bg-slate-100 text-slate-700">
          <tr>
            <th className="border-b border-slate-200 px-3 py-2 text-left">Сотрудник</th>
            <th className="border-b border-slate-200 px-3 py-2 text-left">Вид работы</th>
            <th className="border-b border-slate-200 px-3 py-2 text-left">Дата начала</th>
            <th className="border-b border-slate-200 px-3 py-2 text-left">Дата окончания</th>
          </tr>
        </thead>
        <tbody>
          {duties.map((duty) => {
            const key = `${duty.employeeId}-${duty.dutyTypeId}-${duty.dateStart}`;
            return (
              <tr key={key} className="border-b border-slate-100">
                <td className="px-3 py-2">{employeeName(duty.employeeId)}</td>
                <td className="px-3 py-2">{dutyTypeName(duty.dutyTypeId)}</td>
                <td className="px-3 py-2">{duty.dateStart}</td>
                <td className="px-3 py-2">{duty.dateEnd ?? ""}</td>
              </tr>
            );
          })}
        </tbody>
      </table>
    </div>
  );
}
