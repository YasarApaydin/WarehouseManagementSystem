"use client"

import { useState } from "react"
import { Check, Pencil, Plus, Tag, Trash2, X } from "lucide-react"
import type { Category } from "@/lib/types"
import { Button } from "@/components/ui/button"
import { Input } from "@/components/ui/input"
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog"
import {
  Empty,
  EmptyDescription,
  EmptyHeader,
  EmptyMedia,
  EmptyTitle,
} from "@/components/ui/empty"

type CategoryManagerDialogProps = {
  open: boolean
  onOpenChange: (open: boolean) => void
  categories: Category[]
  onCreate: (name: string) => void
  onUpdate: (id: string, name: string) => void
  onDelete: (id: string) => void
}

export function CategoryManagerDialog({
  open,
  onOpenChange,
  categories,
  onCreate,
  onUpdate,
  onDelete,
}: CategoryManagerDialogProps) {
  const [newName, setNewName] = useState("")
  const [editingId, setEditingId] = useState<string | null>(null)
  const [editingName, setEditingName] = useState("")

  function handleCreate() {
    const name = newName.trim()
    if (!name) return
    onCreate(name)
    setNewName("")
  }

  function startEdit(category: Category) {
    setEditingId(category.id)
    setEditingName(category.name)
  }

  function saveEdit() {
    const name = editingName.trim()
    if (!editingId || !name) return
    onUpdate(editingId, name)
    setEditingId(null)
    setEditingName("")
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="sm:max-w-md">
        <DialogHeader>
          <DialogTitle>Kategoriler</DialogTitle>
          <DialogDescription>
            Kategori ekleyin, düzenleyin veya silin.
          </DialogDescription>
        </DialogHeader>

        <div className="flex items-center gap-2">
          <Input
            placeholder="Yeni kategori adı"
            value={newName}
            onChange={(e) => setNewName(e.target.value)}
            onKeyDown={(e) => e.key === "Enter" && handleCreate()}
          />
          <Button onClick={handleCreate} disabled={!newName.trim()}>
            <Plus data-icon="inline-start" />
            Ekle
          </Button>
        </div>

        <div className="max-h-72 overflow-y-auto rounded-lg border">
          {categories.length === 0 ? (
            <Empty className="py-8">
              <EmptyHeader>
                <EmptyMedia variant="icon">
                  <Tag />
                </EmptyMedia>
                <EmptyTitle>Henüz kategori yok</EmptyTitle>
                <EmptyDescription>
                  İlk kategorinizi yukarıdan ekleyin.
                </EmptyDescription>
              </EmptyHeader>
            </Empty>
          ) : (
            <ul className="divide-y">
              {categories.map((category) => (
                <li
                  key={category.id}
                  className="flex items-center gap-2 px-3 py-2"
                >
                  {editingId === category.id ? (
                    <>
                      <Input
                        value={editingName}
                        onChange={(e) => setEditingName(e.target.value)}
                        onKeyDown={(e) => e.key === "Enter" && saveEdit()}
                        autoFocus
                        className="h-8"
                      />
                      <Button size="icon-sm" onClick={saveEdit}>
                        <Check />
                        <span className="sr-only">Kaydet</span>
                      </Button>
                      <Button
                        size="icon-sm"
                        variant="ghost"
                        onClick={() => setEditingId(null)}
                      >
                        <X />
                        <span className="sr-only">İptal</span>
                      </Button>
                    </>
                  ) : (
                    <>
                      <span className="flex-1 truncate text-sm">
                        {category.name}
                      </span>
                      <Button
                        size="icon-sm"
                        variant="ghost"
                        onClick={() => startEdit(category)}
                      >
                        <Pencil />
                        <span className="sr-only">Düzenle</span>
                      </Button>
                      <Button
                        size="icon-sm"
                        variant="ghost"
                        className="text-destructive"
                        onClick={() => onDelete(category.id)}
                      >
                        <Trash2 />
                        <span className="sr-only">Sil</span>
                      </Button>
                    </>
                  )}
                </li>
              ))}
            </ul>
          )}
        </div>
      </DialogContent>
    </Dialog>
  )
}
