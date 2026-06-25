"use client"

import { Boxes, Building2 } from "lucide-react"
import type { Company } from "@/lib/types"
import { Button } from "@/components/ui/button"
import {
  Select,
  SelectContent,
  SelectGroup,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select"

type AppHeaderProps = {
  companies: Company[]
  selectedCompanyId: string
  onSelectCompany: (id: string) => void
  onManageCompanies: () => void
}

export function AppHeader({
  companies,
  selectedCompanyId,
  onSelectCompany,
  onManageCompanies,
}: AppHeaderProps) {
  return (
    <header className="sticky top-0 z-30 border-b bg-background/95 backdrop-blur supports-backdrop-filter:bg-background/80">
      <div className="mx-auto flex h-16 w-full max-w-6xl items-center justify-between gap-4 px-4">
        <div className="flex items-center gap-3">
          <span className="flex size-9 items-center justify-center rounded-lg bg-primary text-primary-foreground">
            <Boxes className="size-5" />
          </span>
          <div className="flex flex-col">
            <span className="font-heading text-sm font-semibold leading-none">
              Depo Yönetimi
            </span>
            <span className="text-xs text-muted-foreground">
              Stok &amp; ürün paneli
            </span>
          </div>
        </div>

        <div className="flex items-center gap-2">
          <Select
            value={selectedCompanyId}
            onValueChange={(value) => onSelectCompany(value ?? "")}
            items={companies.map((c) => ({ value: c.companyId, label: c.companyName }))}
          >
            <SelectTrigger className="w-[180px] sm:w-[220px]">
              <Building2 className="size-4 text-muted-foreground" />
              <SelectValue placeholder="Şirket seçin" />
            </SelectTrigger>
            <SelectContent>
              <SelectGroup>
                {companies.map((c) => (
                  <SelectItem key={c.companyId} value={c.companyId}>
                    {c.companyName}
                  </SelectItem>
                ))}
              </SelectGroup>
            </SelectContent>
          </Select>

          <Button variant="outline" onClick={onManageCompanies}>
            <Building2 data-icon="inline-start" />
            <span className="hidden sm:inline">Şirketler</span>
          </Button>
        </div>
      </div>
    </header>
  )
}
