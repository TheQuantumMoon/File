import { useState } from "react";
import { useTranslation } from "react-i18next";
import type { CharacterConfigDto, JobConfigDto } from "../../types/RoomConfigModel";
import { resolveLocalizedText } from "../../utils/resolveLocalizedText";
import { CurrencyInput } from "./EditorField";

interface WagesTabProps {
  characters: CharacterConfigDto[];
  currencySymbol: string;
  disabled: boolean;
  onJobChange: (
    characterIndex: number,
    jobIndex: number,
    field: keyof Pick<
      JobConfigDto,
      "brutStart" | "netStart" | "brutGrowth" | "netGrowth" | "pension"
    >,
    value: number,
  ) => void;
  onScaleAllWages: (factor: number) => void;
}

const WAGE_FIELDS: Array<{
  key: "brutStart" | "netStart" | "brutGrowth" | "netGrowth" | "pension";
  labelKey: string;
  fallback: string;
}> = [
  { key: "brutStart", labelKey: "supervisor_editor.wages.brut_start", fallback: "Bruto start" },
  { key: "netStart", labelKey: "supervisor_editor.wages.net_start", fallback: "Netto start" },
  { key: "brutGrowth", labelKey: "supervisor_editor.wages.brut_growth", fallback: "Bruto gem." },
  { key: "netGrowth", labelKey: "supervisor_editor.wages.net_growth", fallback: "Netto gem." },
  { key: "pension", labelKey: "supervisor_editor.wages.pension", fallback: "Pensioen" },
];

export default function WagesTab({
  characters,
  currencySymbol,
  disabled,
  onJobChange,
  onScaleAllWages,
}: WagesTabProps) {
  const { t, i18n } = useTranslation();
  const [factorInput, setFactorInput] = useState("1.10");

  const parsedFactor = Number(factorInput.replace(",", "."));
  const canApplyFactor = !disabled && Number.isFinite(parsedFactor) && parsedFactor > 0;

  const resolveLabel = (keyOrText: string) => resolveLocalizedText(keyOrText, t, i18n);

  return (
    <div className="space-y-6">
      {/* Bulk indexation toolbar */}
      <div className="flex flex-wrap items-center justify-between gap-4 rounded-xl border-2 border-amber-200 bg-amber-50/80 p-4">
        <div>
          <h3 className="text-sm font-black uppercase tracking-wider text-amber-900">
            {t("supervisor_editor.wages.bulk_title", "Bulk-indexatie lonen")}
          </h3>
          <p className="text-xs text-amber-800">
            {t(
              "supervisor_editor.wages.bulk_subtitle",
              "Vermenigvuldig alle loon- en pensioenbedragen in één klik (bv. 1.10 voor +10%).",
            )}
          </p>
        </div>

        <div className="flex items-center gap-3">
          <label className="flex items-center gap-2 text-xs font-bold text-slate-700">
            <span>{t("supervisor_editor.wages.factor_label", "Factor")}</span>
            <input
              type="number"
              min={0.01}
              step="0.01"
              aria-label={t("supervisor_editor.wages.factor_aria", "Loonindexatie factor")}
              disabled={disabled}
              value={factorInput}
              onChange={(e) => setFactorInput(e.target.value)}
              className="w-24 rounded-lg border border-amber-300 bg-white px-3 py-2 text-right text-sm font-bold text-slate-800 outline-none focus:border-teal-600 disabled:bg-slate-100"
            />
          </label>
          <button
            type="button"
            disabled={!canApplyFactor}
            onClick={() => onScaleAllWages(parsedFactor)}
            className="rounded-xl bg-amber-500 px-4 py-2 text-xs font-extrabold uppercase tracking-wider text-white shadow-sm transition hover:bg-amber-600 disabled:cursor-not-allowed disabled:bg-slate-300"
          >
            {t("supervisor_editor.wages.scale_button", "Alle lonen vermenigvuldigen")}
          </button>
        </div>
      </div>

      {/* Document-style character wage sheets */}
      <div className="space-y-4">
        {characters.map((character, charIndex) => (
          <section
            key={character.characterId}
            className="overflow-hidden rounded-xl border border-slate-200 bg-white shadow-xs"
          >
            <header className="flex items-center justify-between border-b border-slate-200 bg-teal-50/70 px-4 py-2.5">
              <div className="flex items-center gap-2">
                <span className="rounded bg-teal-700 px-2 py-0.5 text-[11px] font-black uppercase text-white">
                  {character.characterId}
                </span>
                <h4 className="font-bold text-teal-900">{resolveLabel(character.name)}</h4>
              </div>
              <span className="text-xs font-medium text-slate-500">
                {resolveLabel(character.education)}
              </span>
            </header>

            <div className="overflow-x-auto">
              <table className="w-full border-collapse text-left text-xs">
                <thead>
                  <tr className="border-b border-slate-100 bg-slate-50 text-[11px] uppercase tracking-wider text-slate-500">
                    <th className="px-4 py-2 font-bold">
                      {t("supervisor_editor.wages.job_header", "Job")}
                    </th>
                    {WAGE_FIELDS.map((field) => (
                      <th key={field.key} className="px-3 py-2 text-right font-bold">
                        {t(field.labelKey, field.fallback)}
                      </th>
                    ))}
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-100">
                  {character.jobs.map((job, jobIndex) => (
                    <tr key={`${character.characterId}-${job.jobId}-${jobIndex}`}>
                      <td className="px-4 py-2.5 font-semibold text-slate-700">
                        {resolveLabel(job.title)}
                      </td>
                      {WAGE_FIELDS.map((field) => (
                        <td key={field.key} className="px-3 py-2 text-right">
                          <CurrencyInput
                            value={job[field.key]}
                            currencySymbol={currencySymbol}
                            disabled={disabled}
                            ariaLabel={`${character.characterId} ${job.jobId} ${field.key}`}
                            onChange={(val) => onJobChange(charIndex, jobIndex, field.key, val)}
                          />
                        </td>
                      ))}
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </section>
        ))}
      </div>
    </div>
  );
}
