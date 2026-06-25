import { apiFetch } from "./api"

export const CompanyService = {

  getAll: async () => {
  const res = await apiFetch<any>("/Company/GetAll/companyies")
  return res.data
},

  create: (companyName: string) =>
    apiFetch<any>(
      "/Company/Create",
      {
        method: "POST",
        body: JSON.stringify({
          companyName
        })
      }
    ),

  update: (
    id: string,
    companyName: string
  ) =>
    apiFetch<any>(
      "/Company/Update",
      {
        method: "POST",
        body: JSON.stringify({
          id,
          companyName
        })
      }
    ),

  delete: (id: string) =>
    apiFetch<any>(
      "/company/Delete",
      {
        method: "POST",
        body: JSON.stringify({
          id
        })
      }
    )
}