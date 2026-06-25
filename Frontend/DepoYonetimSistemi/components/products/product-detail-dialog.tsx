"use client"

import type { Product } from "@/lib/types"
import { Badge } from "@/components/ui/badge"
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog"

type ProductDetailDialogProps = {
  open: boolean
  onOpenChange: (open: boolean) => void
  product: Product | null
  categoryName: string
}

function Row({ label, value }: { label: string; value: React.ReactNode }) {
  return (
    <div className="flex items-start justify-between gap-4 py-2">
      <span className="text-sm text-muted-foreground">{label}</span>
      <span className="text-right text-sm font-medium">{value}</span>
    </div>
  )
}

const priceFormatter = new Intl.NumberFormat("tr-TR", {
  style: "currency",
  currency: "TRY",
})

export function ProductDetailDialog({
  open,
  onOpenChange,
  product,
  categoryName,
}: ProductDetailDialogProps) {
  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="sm:max-w-md">
        <DialogHeader>
          <DialogTitle>{product?.productName ?? "Ürün"}</DialogTitle>
          <DialogDescription>Ürün detayları</DialogDescription>
        </DialogHeader>

        {product && (
          <div className="divide-y">
            <Row label="Barkod" value={product.barcode || "—"} />
            <Row label="Kategori" value={product.categoryName || "—"} />
            <Row label="Fiyat" value={priceFormatter.format(product.price)} />
            <Row
              label="Stok"
              value={
                <Badge variant={product.stockQuantity > 0 ? "secondary" : "destructive"}>
                  {product.stockQuantity} adet
                </Badge>
              }
            />
            <div className="py-2">
              <p className="mb-1 text-sm text-muted-foreground">Açıklama</p>
              <p className="text-sm leading-relaxed">
                {product.description || "Açıklama girilmemiş."}
              </p>
            </div>
          </div>
        )}
      </DialogContent>
    </Dialog>
  )
}
