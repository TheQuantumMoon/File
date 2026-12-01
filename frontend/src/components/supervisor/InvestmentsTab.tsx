import { useTranslation } from "react-i18next";
import type { InvestmentDataConfigDto } from "../../types/RoomConfigModel";
import { PercentInput } from "./EditorField";

interface InvestmentsTabProps {
  investments: InvestmentDataConfigDto;
  disabled: boolean;
  onChange: (updated: InvestmentDataConfigDto) => void;
}

export default function InvestmentsTab({
  investments,
  disabled,
  onChange,
}: InvestmentsTabProps) {
  const { t } = useTranslation();

  const updateConfig = (patch: Partial<InvestmentDataConfigDto["config"]>) => {
    onChange({
      ...investments,
      config: { ...investments.config, ...patch },
    });
  };

  const updateProfile = (
    index: number,
    patch: Partial<InvestmentDataConfigDto["profiles"][number]>,
  ) => {
    onChange({
      ...investments,
      profiles: investments.profiles.map((p, idx) =>
        idx === index ? { ...p, ...patch } : p,
      ),
    });
  };

  return (
    <div className="space-y-6">
      <section className="rounded-xl border border-slate-200 bg-white p-5 shadow-xs">
        <h3 className="mb-4 border-b border-slate-100 pb-2 text-sm font-black uppercase tracking-wider text-teal-800">
          {t("supervisor_editor.investments.general_title", "Algemene rente- en inflatieparameters")}
        </h3>

        <div className="grid gap-4 sm:grid-cols-3">
          <div className="flex flex-col gap-1.5 rounded-lg bg-slate-50 p-3">
            <span className="text-xs font-bold text-slate-600">
              {t("supervisor_editor.investments.savings_rate", "Spaarrente (jaarlijks)")}
            </span>
            <PercentInput
              decimalValue={investments.config.savingsRate}
              ariaLabel={t("supervisor_editor.investments.savings_rate", "Spaarrente (jaarlijks)")}
              disabled={disabled}
              onChange={(val) => updateConfig({ savingsRate: val })}
            />
          </div>

          <div className="flex flex-col gap-1.5 rounded-lg bg-slate-50 p-3">
            <span className="text-xs font-bold text-slate-600">
              {t("supervisor_editor.investments.inflation_rate", "Inflatiepercentage (jaarlijks)")}
            </span>
            <PercentInput
              decimalValue={investments.config.inflationRate}
              ariaLabel={t("supervisor_editor.investments.inflation_rate", "Inflatiepercentage (jaarlijks)")}
              disabled={disabled}
              onChange={(val) => updateConfig({ inflationRate: val })}
            />
          </div>

          <div className="flex flex-col gap-1.5 rounded-lg bg-slate-50 p-3">
            <span className="text-xs font-bold text-slate-600">
              {t("supervisor_editor.investments.horizon", "Beleggingslooptijd (jaren)")}
            </span>
            <div className="inline-flex items-center rounded-md border border-dashed border-slate-300 bg-amber-50/40 px-2 py-1 focus-within:border-solid focus-within:border-teal-600 focus-within:bg-white">
              <input
                type="number"
                min={1}
                max={100}
                step={1}
                aria-label={t("supervisor_editor.investments.horizon", "Beleggingslooptijd (jaren)")}
                disabled={disabled}
                value={investments.config.timeHorizonYears}
                onChange={(e) => {
                  const parsed = Math.max(1, Math.round(Number(e.target.value) || 1));
                  updateConfig({ timeHorizonYears: parsed });
                }}
                className="w-20 bg-transparent text-right text-sm font-semibold text-slate-800 outline-none disabled:cursor-not-allowed disabled:text-slate-400"
              />
              <span className="ml-1 text-xs font-bold text-slate-500">
                {t("supervisor_editor.investments.years_unit", "jaar")}
              </span>
            </div>
          </div>
        </div>
      </section>

      <section className="overflow-hidden rounded-xl border border-slate-200 bg-white shadow-xs">
        <header className="border-b border-slate-200 bg-teal-50/70 px-4 py-2.5">
          <h3 className="text-sm font-black uppercase tracking-wider text-teal-900">
            {t("supervisor_editor.investments.profiles_title", "Rendementen per beleggingsprofiel")}
          </h3>
        </header>

        <div className="overflow-x-auto">
          <table className="w-full border-collapse text-left text-xs">
            <thead>
              <tr className="border-b border-slate-100 bg-slate-50 text-[11px] uppercase tracking-wider text-slate-500">
                <th className="px-4 py-2 font-bold">
                  {t("supervisor_editor.investments.profile_col", "Profiel")}
                </th>
                <th className="px-3 py-2 text-right font-bold">
                  {t("supervisor_editor.investments.rate_col", "Jaarlijks rendement")}
                </th>
                <th className="px-3 py-2 text-right font-bold">
                  {t("supervisor_editor.investments.bull_col", "Bull-markt")}
                </th>
                <th className="px-3 py-2 text-right font-bold">
                  {t("supervisor_editor.investments.bear_col", "Bear-markt")}
                </th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {investments.profiles.map((profile, idx) => (
                <tr key={profile.id}>
                  <td className="px-4 py-2.5 font-bold capitalize text-slate-700">
                    {t(profile.nameKey, { defaultValue: profile.id })}
                  </td>
                  <td className="px-3 py-2 text-right">
                    <PercentInput
                      decimalValue={profile.rate}
                      ariaLabel={`${profile.id} rate`}
                      disabled={disabled}
                      onChange={(val) => updateProfile(idx, { rate: val })}
                    />
                  </td>
                  <td className="px-3 py-2 text-right">
                    <PercentInput
                      decimalValue={profile.bullModifier}
                      ariaLabel={`${profile.id} bull`}
                      disabled={disabled}
                      minPercent={-100}
                      maxPercent={100}
                      onChange={(val) => updateProfile(idx, { bullModifier: val })}
                    />
                  </td>
                  <td className="px-3 py-2 text-right">
                    <PercentInput
                      decimalValue={profile.bearModifier}
                      ariaLabel={`${profile.id} bear`}
                      disabled={disabled}
                      minPercent={-100}
                      maxPercent={100}
                      onChange={(val) => updateProfile(idx, { bearModifier: val })}
                    />
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </section>
    </div>
  );
}
