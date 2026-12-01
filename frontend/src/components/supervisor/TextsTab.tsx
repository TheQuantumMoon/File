import { useMemo, useState } from "react";
import type { i18n as I18nInstance, TFunction } from "i18next";
import { useTranslation } from "react-i18next";
import type { CharacterConfigDto, EventCardConfigDto } from "../../types/RoomConfigModel";
import { resolveLocalizedText } from "../../utils/resolveLocalizedText";
import { InlineTextArea, InlineTextInput } from "./EditorField";

interface TextsTabProps {
  characters: CharacterConfigDto[];
  eventCards: EventCardConfigDto[];
  disabled: boolean;
  onCharacterChange: (index: number, patch: Partial<CharacterConfigDto>) => void;
  onEventCardChange: (index: number, patch: Partial<EventCardConfigDto>) => void;
}

interface TextFieldSpec {
  label: string;
  value: string;
  ariaLabel: string;
  multiline?: boolean;
  onChange: (value: string) => void;
}

function TextCardSection({
  badgeText,
  badgeClass,
  fields,
  disabled,
}: {
  badgeText: string;
  badgeClass: string;
  fields: TextFieldSpec[];
  disabled: boolean;
}) {
  return (
    <div className="space-y-2.5 rounded-xl border border-slate-200 bg-white p-4 shadow-xs">
      <div className="flex items-center justify-between gap-2">
        <span className={`rounded px-2 py-0.5 text-[11px] font-black uppercase text-white ${badgeClass}`}>
          {badgeText}
        </span>
      </div>

      {fields.map((field) => (
        <label key={field.ariaLabel} className="block space-y-1">
          <span className="text-[11px] font-bold uppercase text-slate-500">{field.label}</span>
          {field.multiline ? (
            <InlineTextArea
              value={field.value}
              disabled={disabled}
              ariaLabel={field.ariaLabel}
              onChange={field.onChange}
            />
          ) : (
            <InlineTextInput
              value={field.value}
              disabled={disabled}
              ariaLabel={field.ariaLabel}
              onChange={field.onChange}
            />
          )}
        </label>
      ))}
    </div>
  );
}

function matchesSearch(parts: string[], query: string): boolean {
  if (!query) return true;
  return parts.join(" ").toLowerCase().includes(query);
}

function buildCharacterFields(
  item: CharacterConfigDto,
  index: number,
  t: TFunction<readonly string[]>,
  i18n: I18nInstance,
  onCharacterChange: (index: number, patch: Partial<CharacterConfigDto>) => void,
): TextFieldSpec[] {
  const resolve = (val: string) => resolveLocalizedText(val, t, i18n);
  return [
    {
      label: t("supervisor_editor.texts.name_label", "Naam"),
      value: resolve(item.name),
      ariaLabel: `character ${item.characterId} name`,
      onChange: (name) => onCharacterChange(index, { name }),
    },
    {
      label: t("supervisor_editor.texts.education_label", "Opleiding"),
      value: resolve(item.education),
      ariaLabel: `character ${item.characterId} education`,
      onChange: (education) => onCharacterChange(index, { education }),
    },
    {
      label: t("supervisor_editor.texts.description_label", "Beschrijving"),
      value: resolve(item.description),
      ariaLabel: `character ${item.characterId} description`,
      multiline: true,
      onChange: (description) => onCharacterChange(index, { description }),
    },
    {
      label: t("supervisor_editor.texts.interests_label", "Interesses"),
      value: resolve(item.interests),
      ariaLabel: `character ${item.characterId} interests`,
      multiline: true,
      onChange: (interests) => onCharacterChange(index, { interests }),
    },
    {
      label: t("supervisor_editor.texts.experience_label", "Ervaring"),
      value: resolve(item.experience),
      ariaLabel: `character ${item.characterId} experience`,
      onChange: (experience) => onCharacterChange(index, { experience }),
    },
    {
      label: t("supervisor_editor.texts.perks_label", "Extra voordelen"),
      value: resolve(item.perks),
      ariaLabel: `character ${item.characterId} perks`,
      onChange: (perks) => onCharacterChange(index, { perks }),
    },
    ...item.jobs.map((job, jobIdx) => ({
      label: `${t("supervisor_editor.texts.job_label", "Job")} ${jobIdx + 1}`,
      value: resolve(job.title),
      ariaLabel: `character ${item.characterId} job ${jobIdx + 1} title`,
      onChange: (title: string) =>
        onCharacterChange(index, {
          jobs: item.jobs.map((j, ji) => (ji === jobIdx ? { ...j, title } : j)),
        }),
    })),
  ];
}

function buildEventFields(
  item: EventCardConfigDto,
  index: number,
  t: TFunction<readonly string[]>,
  i18n: I18nInstance,
  onEventCardChange: (index: number, patch: Partial<EventCardConfigDto>) => void,
): TextFieldSpec[] {
  const resolve = (val: string) => resolveLocalizedText(val, t, i18n, "eventData");
  return [
    {
      label: t("supervisor_editor.texts.title_label", "Titel"),
      value: resolve(item.title),
      ariaLabel: `event ${item.id} title`,
      onChange: (title) => onEventCardChange(index, { title }),
    },
    {
      label: t("supervisor_editor.texts.description_label", "Beschrijving"),
      value: resolve(item.description),
      ariaLabel: `event ${item.id} description`,
      multiline: true,
      onChange: (description) => onEventCardChange(index, { description }),
    },
    ...item.options.flatMap((opt, optIdx) => {
      const optFields: TextFieldSpec[] = [
        {
          label: `${t("supervisor_editor.texts.option_label", "Optie")} ${optIdx + 1}`,
          value: resolve(opt.labelKey),
          ariaLabel: `event ${item.id} option ${optIdx + 1} label`,
          onChange: (labelKey: string) =>
            onEventCardChange(index, {
              options: item.options.map((o, oi) => (oi === optIdx ? { ...o, labelKey } : o)),
            }),
        },
      ];

      const resolvedValue = resolve(opt.valueKey);
      if (resolvedValue.trim().length > 0 && !opt.amount) {
        optFields.push({
          label: `${t("supervisor_editor.texts.option_value_label", "Optie tekst")} ${optIdx + 1}`,
          value: resolvedValue,
          ariaLabel: `event ${item.id} option ${optIdx + 1} value`,
          onChange: (valueKey: string) =>
            onEventCardChange(index, {
              options: item.options.map((o, oi) => (oi === optIdx ? { ...o, valueKey } : o)),
            }),
        });
      }

      return optFields;
    }),
  ];
}

export default function TextsTab({
  characters,
  eventCards,
  disabled,
  onCharacterChange,
  onEventCardChange,
}: TextsTabProps) {
  const { t, i18n } = useTranslation(["translation", "eventData"]);
  const [query, setQuery] = useState("");
  const q = query.trim().toLowerCase();

  const filteredCharacters = useMemo(
    () =>
      characters
        .map((item, index) => ({ item, index }))
        .filter(({ item }) =>
          matchesSearch(
            [
              item.characterId,
              resolveLocalizedText(item.name, t, i18n),
              resolveLocalizedText(item.description, t, i18n),
              resolveLocalizedText(item.education, t, i18n),
              ...item.jobs.map((j) => resolveLocalizedText(j.title, t, i18n)),
            ],
            q,
          ),
        ),
    [characters, q, t, i18n],
  );

  const filteredEvents = useMemo(
    () =>
      eventCards
        .map((item, index) => ({ item, index }))
        .filter(({ item }) =>
          matchesSearch(
            [
              item.id,
              resolveLocalizedText(item.title, t, i18n, "eventData"),
              resolveLocalizedText(item.description, t, i18n, "eventData"),
              ...item.options.map((o) => resolveLocalizedText(o.labelKey, t, i18n, "eventData")),
            ],
            q,
          ),
        ),
    [eventCards, q, t, i18n],
  );

  return (
    <div className="space-y-6">
      <input
        type="search"
        aria-label={t("supervisor_editor.texts.search_aria", "Zoek personage of gebeurteniskaart")}
        placeholder={t(
          "supervisor_editor.texts.search_placeholder",
          "Zoek op naam, ID of tekst van personage of event card...",
        )}
        value={query}
        onChange={(e) => setQuery(e.target.value)}
        className="w-full rounded-xl border border-slate-300 bg-white px-4 py-2.5 text-sm text-slate-800 shadow-2xs outline-none focus:border-teal-600"
      />

      <section className="space-y-3">
        <h3 className="text-xs font-black uppercase tracking-wider text-teal-800">
          {t("supervisor_editor.texts.characters_heading", "Personages")} ({filteredCharacters.length})
        </h3>
        <div className="grid gap-3 md:grid-cols-2">
          {filteredCharacters.map(({ item, index }) => (
            <TextCardSection
              key={item.characterId}
              badgeText={item.characterId}
              badgeClass="bg-teal-700"
              fields={buildCharacterFields(item, index, t, i18n, onCharacterChange)}
              disabled={disabled}
            />
          ))}
        </div>
      </section>

      <section className="space-y-3">
        <h3 className="text-xs font-black uppercase tracking-wider text-teal-800">
          {t("supervisor_editor.texts.events_heading", "Gebeurteniskaarten (Event Cards)")} ({filteredEvents.length})
        </h3>
        <div className="grid gap-3 md:grid-cols-2">
          {filteredEvents.map(({ item, index }) => (
            <TextCardSection
              key={item.id}
              badgeText={item.id}
              badgeClass="bg-amber-500"
              fields={buildEventFields(item, index, t, i18n, onEventCardChange)}
              disabled={disabled}
            />
          ))}
        </div>
      </section>
    </div>
  );
}
