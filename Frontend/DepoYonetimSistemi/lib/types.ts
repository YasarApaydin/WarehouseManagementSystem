// Frontend tipleri — backend DTO'larıyla birebir hizalıdır.
// (Entity.Dtos namespace'indeki record'lara karşılık gelir.)


export type ApiResponse<T> = {
  data: T
  isSuccessful: boolean
  statusCode: number
  errorMessages: string[] | null
}

export type Company = {
  companyId: string
  companyName: string}

export type Category = {
  id: string // CategoryDto.Id
  name: string // CategoryDto.Name
}

// Tabloda listelenen ürün (ProductListDto + kategori bilgisi için categoryId).
export type Product = {
  id: string // ProductDto.Id
  companyId: string // Hangi şirkete ait
  categoryId: string // Hangi kategoriye ait
  categoryName: string
  productName: string // ProductName
  barcode: string // Barcode
  description: string // Description
  price: number // Price
  stockQuantity: number // StockQuantity
}

// Sayfalı liste cevabı (PagedResult<T>).
export type PagedResult<T> = {
  data: T[]
  totalCount: number
  page: number
  pageSize: number
  totalPages: number
}

export type StockMovementType = "in" | "out"
