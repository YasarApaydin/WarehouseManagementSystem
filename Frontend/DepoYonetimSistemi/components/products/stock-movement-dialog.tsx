"use client"

import { useEffect, useState } from "react"
import { ArrowDownToLine, ArrowUpFromLine } from "lucide-react"
import type { Product, StockMovementType } from "@/lib/types"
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
import { Field, FieldGroup, FieldLabel } from "@/components/ui/field"

type StockMovementDialogProps = {
  open: boolean
  onOpenChange: (open: boolean) => void
  type: StockMovementType
  product: Product | null
  onSubmit: (quantity: number) => void
}

export function StockMovementDialog({
  open,
  onOpenChange,
  type,
  product,
  onSubmit,
}: StockMovementDialogProps) {
  const [quantity, setQuantity] = useState("")

  useEffect(() => {
    if (open) setQuantity("")
  }, [open])

  const isIn = type === "in"
  const amount = Number(quantity)
  const valid = quantity.trim() !== "" && amount > 0
  const exceedsStock = !isIn && product != null && amount > product.stockQuantity

  function handleSubmit() {
    if (!valid || exceedsStock) return
    onSubmit(amount)
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="sm:max-w-sm">
        <DialogHeader>
          <DialogTitle className="flex items-center gap-2">
            {isIn ? (
              <ArrowDownToLine className="size-4 text-primary" />
            ) : (
              <ArrowUpFromLine className="size-4 text-destructive" />
            )}
            {isIn ? "Stok Girişi" : "Stok Çıkışı"}
          </DialogTitle>
          <DialogDescription>
            {product?.productName} — mevcut stok: {product?.stockQuantity ?? 0}
          </DialogDescription>
        </DialogHeader>

        <FieldGroup>
          <Field data-invalid={exceedsStock || undefined}>
            <FieldLabel htmlFor="quantity">Miktar</FieldLabel>
            <Input
              id="quantity"
              type="number"
              min="1"
              value={quantity}
              onChange={(e) => setQuantity(e.target.value)}
              onKeyDown={(e) => e.key === "Enter" && handleSubmit()}
              aria-invalid={exceedsStock || undefined}
              autoFocus
              placeholder="0"
            />
          </Field>
        </FieldGroup>

        <DialogFooter>
          <Button variant="outline" onClick={() => onOpenChange(false)}>
            İptal
          </Button>
          <Button
            variant={isIn ? "default" : "destructive"}
            onClick={handleSubmit}
            disabled={!valid || exceedsStock}
          >
            {isIn ? "Girişi Onayla" : "Çıkışı Onayla"}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
