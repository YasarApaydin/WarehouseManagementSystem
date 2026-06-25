"use client"

import { useMemo, useState,useEffect } from "react"
import { Building2 } from "lucide-react"
import { CompanyService } from "@/lib/api/company-service"
import { CategoryService } from "@/lib/api/category-service"
import { toast } from "sonner"
import { ProductService } from "@/lib/api/product-service"
import type { Category, Company, Product, StockMovementType } from "@/lib/types"
import { AppHeader } from "@/components/layout/app-header"
import { CompanyManagerDialog } from "@/components/companies/company-manager-dialog"
import { CategoryManagerDialog } from "@/components/categories/category-manager-dialog"
import { StockService } from "@/lib/api/stock-service"
import { ProductTable } from "@/components/products/product-table"
import {
  ProductFormDialog,
  type ProductFormValues,
} from "@/components/products/product-form-dialog"
import { ProductDetailDialog } from "@/components/products/product-detail-dialog"
import { StockMovementDialog } from "@/components/products/stock-movement-dialog"
import { DeleteProductDialog } from "@/components/products/delete-product-dialog"
import {
  Empty,
  EmptyDescription,
  EmptyHeader,
  EmptyMedia,
  EmptyTitle,
} from "@/components/ui/empty"

const ALL_CATEGORIES = "all"

function genId() {
  return crypto.randomUUID()
}

export default function Page() {
  // ---- Veri (backend bağlanınca bu state'ler API'den beslenecek) ----
  const [companies, setCompanies] = useState<Company[]>([])
  
  const [categories, setCategories] = useState<Category[]>([])

 const [products, setProducts] = useState<Product[]>([])
const [totalPages, setTotalPages] = useState(0)
const [page, setPage] = useState(1)
  const [selectedCompanyId, setSelectedCompanyId] = useState<string>("")

  // ---- Filtreler ----
  const [search, setSearch] = useState("")
  const [filterCategoryId, setFilterCategoryId] = useState<string>(ALL_CATEGORIES)

  // ---- Dialog durumları ----
  const [companyManagerOpen, setCompanyManagerOpen] = useState(false)
  const [categoryManagerOpen, setCategoryManagerOpen] = useState(false)

  const [productFormOpen, setProductFormOpen] = useState(false)
  
  const [productFormMode, setProductFormMode] = useState<"create" | "edit">(
    "create"
  )
  const [activeProduct, setActiveProduct] = useState<Product | null>(null)

  const [detailOpen, setDetailOpen] = useState(false)
  const [deleteOpen, setDeleteOpen] = useState(false)
  const [stockOpen, setStockOpen] = useState(false)
  const [stockType, setStockType] = useState<StockMovementType>("in")

async function loadData() {
  try {
    const companies = await CompanyService.getAll()
    const categories = await CategoryService.getAll()

    setCompanies(companies ?? [])
    setCategories(categories.data ?? [])
  } catch (error) {
    console.error(error)
    toast.error("Veriler yüklenemedi")
  }
}


async function loadProducts(companyId: string) {
  try {
    const res = await ProductService.getPaged(companyId, page, 25)

   
    setProducts(res.data.data ?? [])
setTotalPages(res.data.totalPages ?? 0)

  } catch (err) {
    console.error("LOAD PRODUCT ERROR", err)
  }
}
useEffect(() => {
  loadData()
}, [])
useEffect(() => {
  if (!selectedCompanyId) return

  loadProducts(selectedCompanyId)
}, [selectedCompanyId, page])
  // ---- Türetilmiş liste ----
  const visibleProducts = useMemo(() => {
    return products.filter((p) => {
     
      if (
        filterCategoryId !== ALL_CATEGORIES &&
        p.categoryId !== filterCategoryId
      )
        return false
      if (search.trim() && !p.productName.toLowerCase().includes(search.toLowerCase()))
        return false
      return true
    })
  }, [products, selectedCompanyId, filterCategoryId, search])

  // ---- Şirket işlemleri ----
async function createCompany(name: string) {

  try {

    await CompanyService.create(name)

   
    toast.success("Şirket oluşturuldu")
 await loadData()

  }
  catch {

    toast.error("Şirket oluşturulamadı")
  }
}

async function updateCompany(
  id: string,
  name: string
) {

  try {

    await CompanyService.update(id,name)

    await loadData()

    toast.success(
      "Şirket güncellendi"
    )

  }
  catch {

    toast.error(
      "Şirket güncellenemedi"
    )

  }
}

async function deleteCompany(
  id: string
) {

  try {

    await CompanyService.delete(id)

    await loadData()

    toast.success(
      "Şirket silindi"
    )

  }
  catch {

    toast.error(
      "Şirket silinemedi"
    )

  }
}
  // ---- Kategori işlemleri ----
async function createCategory(name: string) {
  try {
    await CategoryService.create(name)

    const res = await CategoryService.getAll()
    setCategories(res.data ?? [])

    toast.success("Kategori eklendi.")
  } catch {
    toast.error("Kategori eklenemedi.")
  }
}
async function updateCategory(id: string, name: string) {
  try {
    await CategoryService.update(id, name)

    const res = await CategoryService.getAll()
    setCategories(res.data ?? [])

    toast.success("Kategori güncellendi.")
  } catch {
    toast.error("Kategori güncellenemedi.")
  }
}
 async function deleteCategory(id: string) {
  try {
    await CategoryService.delete(id)

    const res = await CategoryService.getAll()
    setCategories(res.data ?? [])

    toast.success("Kategori silindi.")
  } catch {
    toast.error("Kategori silinemedi.")
  }
}

  // ---- Ürün işlemleri ----
  function openCreateProduct() {
    setProductFormMode("create")
    setActiveProduct(null)
    setProductFormOpen(true)
  }

  function openEditProduct(product: Product) {
    setProductFormMode("edit")
    setActiveProduct(product)
    setProductFormOpen(true)
  }

async function submitProduct(values: ProductFormValues) {
  if (!selectedCompanyId) {
    toast.error("Önce şirket seçmelisiniz")
    return
  }

  try {
    if (productFormMode === "create") {
      await ProductService.create({
        companyId: selectedCompanyId,
        categoryId: values.categoryId,
        productName: values.productName,
        barcode: values.barcode,
        description: values.description,
        price: Number(values.price),
        stockQuantity: Number(values.stockQuantity),
      })

      toast.success("Ürün oluşturuldu")
       await loadData()

    }

    if (productFormMode === "edit" && activeProduct) {
  await ProductService.update({
    id: activeProduct.id,
    companyId: selectedCompanyId,
    categoryId: values.categoryId,
    productName: values.productName,
    barcode: values.barcode,
    description: values.description,
    price: Number(values.price),
    stockQuantity: Number(values.stockQuantity),
  })

  toast.success("Ürün güncellendi")

  await loadProducts(selectedCompanyId) 
}

    setProductFormOpen(false)

  

  } catch (error) {
    
    toast.error("İşlem başarısız")
  }
}





async function openView(product: Product) {
  try {
    const res = await ProductService.getById(
      product.id,
      selectedCompanyId
    )

    setActiveProduct(res.data)
    setDetailOpen(true)
  } catch (err) {
    console.error(err)
    toast.error("Ürün detayı alınamadı")
  }
}
  function openStock(product: Product, type: StockMovementType) {
    setActiveProduct(product)
    setStockType(type)
    setStockOpen(true)
  }

async function submitStock(quantity: number) {
  if (!activeProduct || !selectedCompanyId) return

  try {
    if (stockType === "in") {
      await StockService.stockIn(
        selectedCompanyId,
        activeProduct.id,
        quantity
      )

      toast.success("Stok girişi yapıldı")
    } else {
      await StockService.stockOut(
        selectedCompanyId,
        activeProduct.id,
        quantity
      )

      toast.success("Stok çıkışı yapıldı")
    }

    await loadProducts(selectedCompanyId)
    setStockOpen(false)
  } catch (err) {
    console.error(err)
    toast.error("Stok işlemi başarısız")
  }
}
  function openDelete(product: Product) {
    setActiveProduct(product)
    setDeleteOpen(true)
  }

 async function confirmDelete() {
  if (!activeProduct || !selectedCompanyId) return

  try {
    await ProductService.delete(activeProduct.id, selectedCompanyId)

    setProducts((prev) =>
      prev.filter((p) => p.id !== activeProduct.id)
    )

    setDeleteOpen(false)
    toast.success("Ürün silindi.")
  } catch (err) {
    console.error(err)
    toast.error("Ürün silinemedi")
  }
}

  const activeCategoryName = activeProduct
    ? categories.find((c) => c.id === activeProduct.categoryId)?.name ?? ""
    : ""

  return (
    <div className="min-h-screen">
      <AppHeader
        companies={companies}
        selectedCompanyId={selectedCompanyId}
        onSelectCompany={setSelectedCompanyId}
        onManageCompanies={() => setCompanyManagerOpen(true)}
      />

      <main className="mx-auto w-full max-w-6xl px-4 py-6">
        {selectedCompanyId ? (
          <ProductTable
            products={visibleProducts}
            categories={categories}
            search={search}
            onSearchChange={setSearch}
            filterCategoryId={filterCategoryId}
            onFilterCategoryChange={setFilterCategoryId}
            onManageCategories={() => setCategoryManagerOpen(true)}
            onAddProduct={openCreateProduct}
            onView={openView}
            onEdit={openEditProduct}
            onStock={openStock}
            onDelete={openDelete}
          />
        ) : (
          <Empty className="mt-12 border">
            <EmptyHeader>
              <EmptyMedia variant="icon">
                <Building2 />
              </EmptyMedia>
              <EmptyTitle>Şirket seçilmedi</EmptyTitle>
              <EmptyDescription>
                Ürünleri görüntülemek için yukarıdan bir şirket seçin veya yeni
                bir şirket ekleyin.
              </EmptyDescription>
            </EmptyHeader>
          </Empty>
        )}
      </main>

      {/* Dialoglar */}
      <CompanyManagerDialog
        open={companyManagerOpen}
        onOpenChange={setCompanyManagerOpen}
        companies={companies}
        onCreate={createCompany}
        onUpdate={updateCompany}
        onDelete={deleteCompany}
      />

      <CategoryManagerDialog
        open={categoryManagerOpen}
        onOpenChange={setCategoryManagerOpen}
        categories={categories}
        onCreate={createCategory}
        onUpdate={updateCategory}
        onDelete={deleteCategory}
      />

      <ProductFormDialog
        open={productFormOpen}
        onOpenChange={setProductFormOpen}
        mode={productFormMode}
        product={activeProduct}
        categories={categories}
        onSubmit={submitProduct}
      />

      <ProductDetailDialog
        open={detailOpen}
        onOpenChange={setDetailOpen}
        product={activeProduct}
        categoryName={activeCategoryName}
      />

      <StockMovementDialog
        open={stockOpen}
        onOpenChange={setStockOpen}
        type={stockType}
        product={activeProduct}
        onSubmit={submitStock}
      />

      <DeleteProductDialog
        open={deleteOpen}
        onOpenChange={setDeleteOpen}
        product={activeProduct}
        onConfirm={confirmDelete}
      />
    </div>
  )
}
