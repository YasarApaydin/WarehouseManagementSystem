import { apiFetch } from "./api"
import { Category } from "../types"

export const CategoryService = {

  getAll: async () =>
    apiFetch<{ isSuccessful: boolean; data: Category[] }>("/Category/GetAll/get-all"),

  create: (name: string) =>
    apiFetch("/Category/Create", {
      method: "POST",
      body: JSON.stringify({ name }),
    }),

  update: (id: string, name: string) =>
    apiFetch("/Category/Update", {
      method: "POST",
      body: JSON.stringify({ id, name }),
    }),

  delete: (id: string) =>
    apiFetch("/Category/Delete", {
      method: "POST",
      body: JSON.stringify({ id }),
    }),
}