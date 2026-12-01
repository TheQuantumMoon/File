import type { i18n as I18nInstance, TFunction } from "i18next";

type ExistsCapableI18n = Pick<I18nInstance, "exists"> | undefined;

export function resolveLocalizedText(
  value: string | null | undefined,
  t: TFunction<readonly string[] | string>,
  i18n?: ExistsCapableI18n,
  namespace?: string,
  interpolation?: Record<string, unknown>,
): string {
  if (!value) return "";

  const options = {
    ...(namespace ? { ns: namespace } : {}),
    ...(interpolation ?? {}),
    defaultValue: value,
  };

  if (i18n && typeof i18n.exists === "function") {
    const hasKey = namespace
      ? i18n.exists(value, { ns: namespace })
      : i18n.exists(value);
    return hasKey ? String(t(value, options)) : value;
  }

  return String(t(value, options));
}
