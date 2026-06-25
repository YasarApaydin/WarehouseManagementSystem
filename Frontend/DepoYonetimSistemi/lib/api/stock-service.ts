import { apiFetch } from "./api"

export const StockService = {
  stockIn: (companyId: string, productId: string, quantity: number) =>
    apiFetch("/StockMovement/StockIn/stock-in", {
      method: "POST",
      body: JSON.stringify({
        companyId,
        productId,
        quantity,
      }),
    }),

  stockOut: (companyId: string, productId: string, quantity: number) =>
    apiFetch("/StockMovement/StockOut/stock-out", {
      method: "POST",
      body: JSON.stringify({
        companyId,
        productId,
        quantity,
      }),
    }),
}