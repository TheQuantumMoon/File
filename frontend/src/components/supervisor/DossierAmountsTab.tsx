import { useState, type ReactNode } from "react";
import { useTranslation } from "react-i18next";
import type { DossierConfigDto } from "../../types/RoomConfigModel";
import { CurrencyInput, OptionalCurrencyInput } from "./EditorField";

interface DossierAmountsTabProps {
  dossierData: DossierConfigDto;
  currencySymbol: string;
  disabled: boolean;
  onChange: (updated: DossierConfigDto) => void;
}

type CategoryKey = "housing" | "mobility" | "living_costs" | "general_insurance" | "savings";

function replaceAt<T>(items: T[], idx: number, patch: Partial<T>): T[] {
  return items.map((item, i) => (i === idx ? { ...item, ...patch } : item));
}

function AccordionSection({
  title,
  isOpen,
  onToggle,
  children,
}: {
  title: string;
  isOpen: boolean;
  onToggle: () => void;
  children: ReactNode;
}) {
  return (
    <section className="overflow-hidden rounded-xl border border-slate-200 bg-white shadow-xs">
      <button
        type="button"
        onClick={onToggle}
        className="flex w-full items-center justify-between bg-teal-50/70 px-4 py-3 text-left text-sm font-black uppercase tracking-wider text-teal-900 hover:bg-teal-100/70"
      >
        <span>{title}</span>
        <span className="text-xs font-bold text-teal-700">{isOpen ? "▲" : "▼"}</span>
      </button>
      {isOpen && <div className="space-y-4 p-4">{children}</div>}
    </section>
  );
}

interface NumericColumn<T> {
  key: keyof T & string;
  header: string;
}

function CurrencyTable<T extends { id: string; nameKey: string }>({
  firstHeader,
  columns,
  rows,
  ariaPrefix,
  currencySymbol,
  disabled,
  getLabel,
  onUpdate,
}: {
  firstHeader: string;
  columns: Array<NumericColumn<T>>;
  rows: T[];
  ariaPrefix: string;
  currencySymbol: string;
  disabled: boolean;
  getLabel: (key: string) => string;
  onUpdate: (idx: number, patch: Partial<T>) => void;
}) {
  return (
    <div className="overflow-x-auto">
      <table className="w-full border-collapse text-left text-xs">
        <thead>
          <tr className="border-b border-slate-100 bg-slate-50 text-[11px] uppercase text-slate-500">
            <th className="px-3 py-2">{firstHeader}</th>
            {columns.map((col) => (
              <th key={col.key} className="px-2 py-2 text-right">
                {col.header}
              </th>
            ))}
          </tr>
        </thead>
        <tbody className="divide-y divide-slate-100">
          {rows.map((row, idx) => (
            <tr key={row.id}>
              <td className="px-3 py-2 font-semibold text-slate-700">{getLabel(row.nameKey)}</td>
              {columns.map((col) => (
                <td key={col.key} className="px-2 py-2 text-right">
                  <CurrencyInput
                    value={Number(row[col.key])}
                    currencySymbol={currencySymbol}
                    disabled={disabled}
                    ariaLabel={`${ariaPrefix} ${row.id} ${col.key}`}
                    onChange={(val) => onUpdate(idx, { [col.key]: val } as Partial<T>)}
                  />
                </td>
              ))}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

const LIVING_COLS: Array<NumericColumn<DossierConfigDto["living_costs"]["options"][number]>> = [
  { key: "no_children", header: "0 kinderen" },
  { key: "one_child", header: "1 kind" },
  { key: "two_children", header: "2 kinderen" },
  { key: "three_children", header: "3 kinderen" },
];

function LivingCostsTable({
  rows,
  currencySymbol,
  disabled,
  getLabel,
  onUpdate,
}: {
  rows: DossierConfigDto["living_costs"]["options"];
  currencySymbol: string;
  disabled: boolean;
  getLabel: (key: string) => string;
  onUpdate: (idx: number, patch: Partial<DossierConfigDto["living_costs"]["options"][number]>) => void;
}) {
  return (
    <div className="overflow-x-auto">
      <table className="w-full border-collapse text-left text-xs">
        <thead>
          <tr className="border-b border-slate-100 bg-slate-50 text-[11px] uppercase text-slate-500">
            <th className="px-3 py-2">Situatie</th>
            {LIVING_COLS.map((c) => (
              <th key={c.key} className="px-2 py-2 text-right">{c.header}</th>
            ))}
          </tr>
        </thead>
        <tbody className="divide-y divide-slate-100">
          {rows.map((opt, idx) => (
            <tr key={opt.id}>
              <td className="px-3 py-2 font-semibold text-slate-700">{getLabel(opt.nameKey)}</td>
              {LIVING_COLS.map((col) => (
                <td key={col.key} className="px-2 py-2 text-right">
                  <OptionalCurrencyInput
                    value={opt[col.key] as number | null}
                    currencySymbol={currencySymbol}
                    disabled={disabled}
                    ariaLabel={`living ${opt.id} ${col.key}`}
                    onChange={(val) => onUpdate(idx, { [col.key]: val })}
                  />
                </td>
              ))}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

function GeneralInsuranceList({
  options,
  currencySymbol,
  disabled,
  getLabel,
  onUpdate,
}: {
  options: DossierConfigDto["general_insurance"]["options"];
  currencySymbol: string;
  disabled: boolean;
  getLabel: (key: string) => string;
  onUpdate: (idx: number, patch: Partial<DossierConfigDto["general_insurance"]["options"][number]>) => void;
}) {
  return (
    <div className="space-y-3">
      {options.map((opt, idx) => (
        <div key={opt.id} className="rounded-lg border border-slate-100 bg-slate-50/70 p-3">
          <div className="mb-2 flex flex-wrap items-center justify-between gap-2">
            <span className="text-xs font-bold text-slate-800">{getLabel(opt.nameKey)}</span>
            <div className="flex items-center gap-2 text-xs text-slate-600">
              <span>Franchise</span>
              <CurrencyInput
                value={opt.franchise}
                currencySymbol={currencySymbol}
                disabled={disabled}
                step="0.5"
                ariaLabel={`gen_ins ${opt.id} franchise`}
                onChange={(v) => onUpdate(idx, { franchise: v })}
              />
            </div>
          </div>
          <div className="grid gap-2 sm:grid-cols-3">
            {Object.entries(opt.costs).map(([costKey, costVal]) => (
              <div key={costKey} className="flex items-center justify-between rounded bg-white px-2.5 py-1.5 text-xs">
                <span className="truncate font-medium text-slate-600">{costKey}</span>
                <CurrencyInput
                  value={costVal ?? 0}
                  currencySymbol={currencySymbol}
                  disabled={disabled}
                  step="0.5"
                  ariaLabel={`gen_ins ${opt.id} cost ${costKey}`}
                  onChange={(v) => onUpdate(idx, { costs: { ...opt.costs, [costKey]: v } })}
                />
              </div>
            ))}
          </div>
        </div>
      ))}
    </div>
  );
}

export default function DossierAmountsTab({
  dossierData,
  currencySymbol,
  disabled,
  onChange,
}: DossierAmountsTabProps) {
  const { t } = useTranslation(["translation", "dossier_info"]);
  const [openSection, setOpenSection] = useState<CategoryKey | null>("housing");

  const toggle = (key: CategoryKey) => setOpenSection((prev) => (prev === key ? null : key));
  const label = (key: string) => t(key, { ns: "dossier_info", defaultValue: key });
  const sh = dossierData.housing.rent.social_housing_conditions;

  return (
    <div className="space-y-3">
      <AccordionSection
        title={t("supervisor_editor.dossier.housing", "Huisvesting (Huur & Koop)")}
        isOpen={openSection === "housing"}
        onToggle={() => toggle("housing")}
      >
        <CurrencyTable
          firstHeader={t("supervisor_editor.dossier.rent", "Huurwoningen")}
          columns={[{ key: "monthly", header: "Maandelijkse huur" }]}
          rows={dossierData.housing.rent.options}
          ariaPrefix="rent"
          currencySymbol={currencySymbol}
          disabled={disabled}
          getLabel={label}
          onUpdate={(idx, patch) =>
            onChange({
              ...dossierData,
              housing: {
                ...dossierData.housing,
                rent: {
                  ...dossierData.housing.rent,
                  options: replaceAt(dossierData.housing.rent.options, idx, patch),
                },
              },
            })
          }
        />

        <div className="grid gap-3 rounded-lg bg-slate-50 p-3 sm:grid-cols-2">
          <div className="flex items-center justify-between gap-2 text-xs font-semibold text-slate-700">
            <span>Sociale woning max. inkomen</span>
            <CurrencyInput
              value={sh.maxIncome}
              currencySymbol={currencySymbol}
              disabled={disabled}
              ariaLabel="social housing maxIncome"
              onChange={(maxIncome) =>
                onChange({
                  ...dossierData,
                  housing: {
                    ...dossierData.housing,
                    rent: {
                      ...dossierData.housing.rent,
                      social_housing_conditions: { ...sh, maxIncome },
                    },
                  },
                })
              }
            />
          </div>
          <div className="flex items-center justify-between gap-2 text-xs font-semibold text-slate-700">
            <span>Kinderaftrek sociale woning</span>
            <CurrencyInput
              value={sh.childDeduction}
              currencySymbol={currencySymbol}
              disabled={disabled}
              ariaLabel="social housing childDeduction"
              onChange={(childDeduction) =>
                onChange({
                  ...dossierData,
                  housing: {
                    ...dossierData.housing,
                    rent: {
                      ...dossierData.housing.rent,
                      social_housing_conditions: { ...sh, childDeduction },
                    },
                  },
                })
              }
            />
          </div>
        </div>

        <CurrencyTable
          firstHeader={t("supervisor_editor.dossier.buy", "Koopwoningen")}
          columns={[
            { key: "price", header: "Prijs" },
            { key: "maxLoan", header: "Max lening" },
            { key: "oneTimeCosts", header: "Eenmalig" },
            { key: "startBudget", header: "Startbudget" },
            { key: "monthlyLoan", header: "Lening/mnd" },
          ]}
          rows={dossierData.housing.buy.options}
          ariaPrefix="buy"
          currencySymbol={currencySymbol}
          disabled={disabled}
          getLabel={label}
          onUpdate={(idx, patch) =>
            onChange({
              ...dossierData,
              housing: {
                ...dossierData.housing,
                buy: { options: replaceAt(dossierData.housing.buy.options, idx, patch) },
              },
            })
          }
        />
      </AccordionSection>

      <AccordionSection
        title={t("supervisor_editor.dossier.mobility", "Mobiliteit (Vervoer & Autoverzekering)")}
        isOpen={openSection === "mobility"}
        onToggle={() => toggle("mobility")}
      >
        <CurrencyTable
          firstHeader="Vervoermiddel"
          columns={[
            { key: "purchasePrice", header: "Aankoop" },
            { key: "monthlyPurchase", header: "Aankoop/mnd" },
            { key: "monthlyCost", header: "Gebruik/mnd" },
          ]}
          rows={dossierData.mobility.transport.options}
          ariaPrefix="transport"
          currencySymbol={currencySymbol}
          disabled={disabled}
          getLabel={label}
          onUpdate={(idx, patch) =>
            onChange({
              ...dossierData,
              mobility: {
                ...dossierData.mobility,
                transport: { options: replaceAt(dossierData.mobility.transport.options, idx, patch) },
              },
            })
          }
        />

        <CurrencyTable
          firstHeader="Autoverzekering"
          columns={[
            { key: "franchise", header: "Franchise" },
            { key: "yearlyCost", header: "Jaar" },
            { key: "monthlyCost", header: "Maand" },
            { key: "monthlyCostSports", header: "Sport/mnd" },
          ]}
          rows={dossierData.mobility.auto_insurance.options}
          ariaPrefix="auto_ins"
          currencySymbol={currencySymbol}
          disabled={disabled}
          getLabel={label}
          onUpdate={(idx, patch) =>
            onChange({
              ...dossierData,
              mobility: {
                ...dossierData.mobility,
                auto_insurance: {
                  options: replaceAt(dossierData.mobility.auto_insurance.options, idx, patch),
                },
              },
            })
          }
        />
      </AccordionSection>

      <AccordionSection
        title={t("supervisor_editor.dossier.living_costs", "Leefkosten")}
        isOpen={openSection === "living_costs"}
        onToggle={() => toggle("living_costs")}
      >
        <LivingCostsTable
          rows={dossierData.living_costs.options}
          currencySymbol={currencySymbol}
          disabled={disabled}
          getLabel={label}
          onUpdate={(idx, patch) =>
            onChange({
              ...dossierData,
              living_costs: { options: replaceAt(dossierData.living_costs.options, idx, patch) },
            })
          }
        />
      </AccordionSection>

      <AccordionSection
        title={t("supervisor_editor.dossier.general_insurance", "Algemene verzekeringen")}
        isOpen={openSection === "general_insurance"}
        onToggle={() => toggle("general_insurance")}
      >
        <GeneralInsuranceList
          options={dossierData.general_insurance.options}
          currencySymbol={currencySymbol}
          disabled={disabled}
          getLabel={label}
          onUpdate={(idx, patch) =>
            onChange({
              ...dossierData,
              general_insurance: {
                options: replaceAt(dossierData.general_insurance.options, idx, patch),
              },
            })
          }
        />
      </AccordionSection>

      <AccordionSection
        title={t("supervisor_editor.dossier.savings", "Sparen & Beleggen (categorieën)")}
        isOpen={openSection === "savings"}
        onToggle={() => toggle("savings")}
      >
        <p className="text-xs text-slate-600">
          {t(
            "supervisor_editor.dossier.savings_hint",
            "Rente- en rendementspercentages worden beheerd onder het tabblad 'Inflatie & Rentes'. Beschikbare spaaropties in dit dossier:",
          )}
        </p>
        <ul className="grid gap-2 sm:grid-cols-3">
          {dossierData.savings.options.map((opt) => (
            <li key={opt.id} className="rounded-lg border border-slate-200 bg-slate-50 px-3 py-2 text-xs font-bold text-teal-900">
              {label(opt.nameKey)}
            </li>
          ))}
        </ul>
      </AccordionSection>
    </div>
  );
}
