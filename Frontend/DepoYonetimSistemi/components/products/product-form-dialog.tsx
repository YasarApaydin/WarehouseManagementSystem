"use client"

import { useEffect, useState } from "react"
import type { Category, Product } from "@/lib/types"
import { Button } from "@/components/ui/button"
import { Input } from "@/components/ui/input"
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog"
import {
  Field,
  FieldGroup,
  FieldLabel,
  FieldDescription,
} from "@/components/ui/field"
import {
  Select,
  SelectContent,
  SelectGroup,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select"

export type ProductFormValues = {
  productName: string
  barcode: string
  description: string
  price: string
  stockQuantity: string
  categoryId: string
}

const emptyForm: ProductFormValues = {
  productName: "",
  barcode: "",
  description: "",
  price: "",
  stockQuantity: "",
  categoryId: "",
}

type ProductFormDialogProps = {
  open: boolean
  onOpenChange: (open: boolean) => void
  mode: "create" | "edit"
  product: Product | null
  categories: Category[]
  onSubmit: (values: ProductFormValues) => void
}

export function ProductFormDialog({
  open,
  onOpenChange,
  mode,
  product,
  categories,
  onSubmit,
}: ProductFormDialogProps) {
  const [form, setForm] = useState<ProductFormValues>(emptyForm)

  useEffect(() => {
    if (!open) return
    if (mode === "edit" && product) {
      setForm({
        productName: product.productName,
        barcode: product.barcode,
        description: product.description,
        price: String(product.price),
        stockQuantity: String(product.stockQuantity),
        categoryId: product.categoryId,
      })
    } else {
      setForm(emptyForm)
    }
  }, [open, mode, product])

  function update<K extends keyof ProductFormValues>(
    key: K,
    value: ProductFormValues[K]
  ) {
    setForm((prev) => ({ ...prev, [key]: value }))
  }

  const isCreate = mode === "create"
  const isValid =
    form.productName.trim() !== "" &&
    form.price.trim() !== "" &&
    (!isCreate || form.categoryId !== "")

  function handleSubmit() {
    if (!isValid) return
    onSubmit(form)
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>{isCreate ? "Yeni Ürün" : "Ürünü Düzenle"}</DialogTitle>
          <DialogDescription>
            {isCreate
              ? "Yeni ürün bilgilerini girin."
              : "Stok ve kategori, stok hareketleri ekranından yönetilir."}
          </DialogDescription>
        </DialogHeader>

        <FieldGroup>
          <Field>
            <FieldLabel htmlFor="productName">Ürün adı</FieldLabel>
            <Input
              id="productName"
              value={form.productName}
              onChange={(e) => update("productName", e.target.value)}
              placeholder="Örn. Vida M6"
            />
          </Field>

          <Field>
            <FieldLabel htmlFor="barcode">Barkod</FieldLabel>
            <Input
              id="barcode"
              value={form.barcode}
              onChange={(e) => update("barcode", e.target.value)}
              placeholder="868000000000"
            />
          </Field>

          <div className="grid grid-cols-2 gap-4">
            <Field>
              <FieldLabel htmlFor="price">Fiyat (₺)</FieldLabel>
              <Input
                id="price"
                type="number"
                min="0"
                step="0.01"
                value={form.price}
                onChange={(e) => update("price", e.target.value)}
                placeholder="0.00"
              />
            </Field>

            {isCreate && (
              <Field>
                <FieldLabel htmlFor="stock">Başlangıç stoğu</FieldLabel>
                <Input
                  id="stock"
                  type="number"
                  min="0"
                  value={form.stockQuantity}
                  onChange={(e) => update("stockQuantity", e.target.value)}
                  placeholder="0"
                />
              </Field>
            )}
          </div>

          {isCreate && (
            <Field>
              <FieldLabel>Kategori</FieldLabel>
              <Select
                value={form.categoryId}
                onValueChange={(value) => update("categoryId", value ?? "")}
                items={categories.map((c) => ({ value: c.id, label: c.name }))}
              >
                <SelectTrigger className="w-full">
                  <SelectValue placeholder="Kategori seçin" />
                </SelectTrigger>
                <SelectContent>
                  <SelectGroup>
                    {categories.map((c) => (
                      <SelectItem key={c.id} value={c.id}>
                        {c.name}
                      </SelectItem>
                    ))}
                  </SelectGroup>
                </SelectContent>
              </Select>
              {categories.length === 0 && (
                <FieldDescription>
                  Önce bir kategori eklemelisiniz.
                </FieldDescription>
              )}
            </Field>
          )}

          <Field>
            <FieldLabel htmlFor="description">Açıklama</FieldLabel>
            <Input
              id="description"
              value={form.description}
              onChange={(e) => update("description", e.target.value)}
              placeholder="Kısa açıklama"
            />
          </Field>
        </FieldGroup>

        <DialogFooter>
          <Button variant="outline" onClick={() => onOpenChange(false)}>
            İptal
          </Button>
          <Button onClick={handleSubmit} disabled={!isValid}>
            {isCreate ? "Oluştur" : "Kaydet"}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
