import { apiFetch } from "./api"
import type { Product, ApiResponse } from "../types"

export const ProductService = {

getPaged: (
  companyId: string,
  page = 1,
  pageSize = 25,
  search?: string,
  categoryId?: string
) => {
  const params = new URLSearchParams()

  params.append("companyId", companyId)
  params.append("page", String(page))
  params.append("pageSize", String(pageSize))

  if (search) params.append("search", search)
  if (categoryId && categoryId !== "all") {
    params.append("categoryId", categoryId)
  }

  return apiFetch<ApiResponse<{
    data: Product[]
    totalCount: number
    page: number
    pageSize: number
    totalPages: number
  }>>(
    `/Product/GetAll/products?${params.toString()}`
  )
},

 
    getById: (id: string, companyId: string) =>
  apiFetch<ApiResponse<Product>>(
    `/Product/GetById/${id}?companyId=${companyId}`
  ),

  create: (request: any) =>
    apiFetch("/Product/Create", {
      method: "POST",
      body: JSON.stringify(request),
    }),

  update: (request: any) =>
    apiFetch("/Product/Update", {
      method: "POST",
      body: JSON.stringify(request),
    }),

  delete: (id: string, companyId: string) =>
    apiFetch("/Product/Delete", {
      method: "POST",
      body: JSON.stringify({ id, companyId }),
    }),
}