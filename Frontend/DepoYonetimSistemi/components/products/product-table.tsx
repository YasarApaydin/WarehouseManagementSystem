"use client"

import {
  ArrowDownToLine,
  ArrowUpFromLine,
  Eye,
  MoreHorizontal,
  Package,
  Pencil,
  Plus,
  Search,
  Tag,
  Trash2,
} from "lucide-react"
import type { Category, Product, StockMovementType } from "@/lib/types"
import { Button } from "@/components/ui/button"
import { Badge } from "@/components/ui/badge"
import { Input } from "@/components/ui/input"
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table"
import {
  Select,
  SelectContent,
  SelectGroup,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select"
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuGroup,
  DropdownMenuItem,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu"
import {
  Empty,
  EmptyDescription,
  EmptyHeader,
  EmptyMedia,
  EmptyTitle,
} from "@/components/ui/empty"

const ALL_CATEGORIES = "all"

const priceFormatter = new Intl.NumberFormat("tr-TR", {
  style: "currency",
  currency: "TRY",
})

type ProductTableProps = {
  products: Product[]
  categories: Category[]
  search: string
  onSearchChange: (value: string) => void
  filterCategoryId: string
  onFilterCategoryChange: (value: string) => void
  onManageCategories: () => void
  onAddProduct: () => void
  onView: (product: Product) => void
  onEdit: (product: Product) => void
  onStock: (product: Product, type: StockMovementType) => void
  onDelete: (product: Product) => void
}

export function ProductTable({
  products,
  categories,
  search,
  onSearchChange,
  filterCategoryId,
  onFilterCategoryChange,
  onManageCategories,
  onAddProduct,
  onView,
  onEdit,
  onStock,
  onDelete,
}: ProductTableProps) {
  const categoryName = (id: string) =>
    categories.find((c) => c.id === id)?.name ?? "—"

  return (
    <div className="flex flex-col gap-4">
      <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
        <div className="relative w-full sm:max-w-xs">
          <Search className="absolute top-1/2 left-2.5 size-4 -translate-y-1/2 text-muted-foreground" />
          <Input
            value={search}
            onChange={(e) => onSearchChange(e.target.value)}
            placeholder="Ürün ara..."
            className="pl-8"
          />
        </div>

        <div className="flex items-center gap-2">
          <Select
            value={filterCategoryId}
            onValueChange={(value) => onFilterCategoryChange(value ?? ALL_CATEGORIES)}
            items={[
              { value: ALL_CATEGORIES, label: "Tüm kategoriler" },
              ...categories.map((c) => ({ value: c.id, label: c.name })),
            ]}
          >
            <SelectTrigger className="w-[160px]">
              <SelectValue placeholder="Kategori" />
            </SelectTrigger>
            <SelectContent>
              <SelectGroup>
                <SelectItem value={ALL_CATEGORIES}>Tüm kategoriler</SelectItem>
                {categories.map((c) => (
                  <SelectItem key={c.id} value={c.id}>
                    {c.name}
                  </SelectItem>
                ))}
              </SelectGroup>
            </SelectContent>
          </Select>

          <Button variant="outline" onClick={onManageCategories}>
            <Tag data-icon="inline-start" />
            <span className="hidden sm:inline">Kategoriler</span>
          </Button>

          <Button onClick={onAddProduct}>
            <Plus data-icon="inline-start" />
            Ürün
          </Button>
        </div>
      </div>

      <div className="rounded-xl border">
        <Table>
          <TableHeader>
            <TableRow>
              <TableHead>Ürün</TableHead>
              <TableHead className="hidden md:table-cell">Barkod</TableHead>
              <TableHead className="hidden sm:table-cell">Kategori</TableHead>
              <TableHead className="text-right">Fiyat</TableHead>
              <TableHead className="text-right">Stok</TableHead>
              <TableHead className="w-12 text-right">İşlem</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {products.length === 0 ? (
              <TableRow className="hover:bg-transparent">
                <TableCell colSpan={6} className="p-0">
                  <Empty className="border-0 py-10">
                    <EmptyHeader>
                      <EmptyMedia variant="icon">
                        <Package />
                      </EmptyMedia>
                      <EmptyTitle>Ürün bulunamadı</EmptyTitle>
                      <EmptyDescription>
                        Bu filtreye uygun ürün yok. Yeni bir ürün ekleyin.
                      </EmptyDescription>
                    </EmptyHeader>
                  </Empty>
                </TableCell>
              </TableRow>
            ) : (
              products.map((product) => (
                <TableRow key={product.id}>
                  <TableCell className="font-medium">
                    {product.productName}
                  </TableCell>
                  <TableCell className="hidden font-mono text-xs text-muted-foreground md:table-cell">
                    {product.barcode || "—"}
                  </TableCell>
                  <TableCell className="hidden sm:table-cell">
                    {categoryName(product.categoryId)}
                  </TableCell>
                  <TableCell className="text-right tabular-nums">
                    {priceFormatter.format(product.price)}
                  </TableCell>
                  <TableCell className="text-right">
                    <Badge
                      variant={
                        product.stockQuantity > 0 ? "secondary" : "destructive"
                      }
                    >
                      {product.stockQuantity}
                    </Badge>
                  </TableCell>
                  <TableCell className="text-right">
                    <DropdownMenu>
                      <DropdownMenuTrigger
                        render={
                          <Button variant="ghost" size="icon-sm">
                            <MoreHorizontal />
                            <span className="sr-only">İşlemler</span>
                          </Button>
                        }
                      />
                      <DropdownMenuContent align="end">
                        <DropdownMenuGroup>
                          <DropdownMenuItem onClick={() => onView(product)}>
                            <Eye data-icon="inline-start" />
                            Görüntüle
                          </DropdownMenuItem>
                          <DropdownMenuItem onClick={() => onEdit(product)}>
                            <Pencil data-icon="inline-start" />
                            Düzenle
                          </DropdownMenuItem>
                        </DropdownMenuGroup>
                        <DropdownMenuSeparator />
                        <DropdownMenuGroup>
                          <DropdownMenuItem
                            onClick={() => onStock(product, "in")}
                          >
                            <ArrowDownToLine data-icon="inline-start" />
                            Stok girişi
                          </DropdownMenuItem>
                          <DropdownMenuItem
                            onClick={() => onStock(product, "out")}
                          >
                            <ArrowUpFromLine data-icon="inline-start" />
                            Stok çıkışı
                          </DropdownMenuItem>
                        </DropdownMenuGroup>
                        <DropdownMenuSeparator />
                        <DropdownMenuItem
                          variant="destructive"
                          onClick={() => onDelete(product)}
                        >
                          <Trash2 data-icon="inline-start" />
                          Sil
                        </DropdownMenuItem>
                      </DropdownMenuContent>
                    </DropdownMenu>
                  </TableCell>
                </TableRow>
              ))
            )}
          </TableBody>
        </Table>
      </div>
    </div>
  )
}
