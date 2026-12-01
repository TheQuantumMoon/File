import type { i18n as I18nInstance, TFunction } from "i18next";
import { describe, expect, it, vi } from "vitest";
import { resolveLocalizedText } from "../../../src/utils/resolveLocalizedText";

describe("resolveLocalizedText", () => {
  it("resolves known i18n keys using the active namespace and interpolation", () => {
    const t = vi.fn((key: string, opts?: Record<string, unknown>) => {
      if (key === "characters.char1.name") return "Nina";
      if (key === "events.holiday.value" && opts?.ns === "eventData") {
        return `- (${opts.val} x aantal gezinsleden)`;
      }
      return String(opts?.defaultValue ?? key);
    }) as unknown as TFunction<readonly string[]>;

    const i18n = {
      exists: vi.fn((key: string, opts?: { ns?: string }) => {
        if (opts?.ns === "eventData") return key === "events.holiday.value";
        return key === "characters.char1.name";
      }),
    } as unknown as Pick<I18nInstance, "exists">;

    expect(resolveLocalizedText("characters.char1.name", t, i18n)).toBe("Nina");
    expect(
      resolveLocalizedText("events.holiday.value", t, i18n, "eventData", { val: "€ 500" }),
    ).toBe("- (€ 500 x aantal gezinsleden)");
  });

  it("returns custom supervisor free text verbatim without invoking t()", () => {
    const t = vi.fn() as unknown as TFunction<readonly string[]>;
    const i18n = {
      exists: vi.fn(() => false),
    } as unknown as Pick<I18nInstance, "exists">;

    const customText = "Dr. Peeters: 10:00 — Nieuwe tekst";
    expect(resolveLocalizedText(customText, t, i18n)).toBe(customText);
    expect(t).not.toHaveBeenCalled();
  });

  it("handles null, undefined, and missing i18n.exists safely", () => {
    const t = vi.fn((_key: string, opts?: { defaultValue?: string }) => opts?.defaultValue ?? "") as unknown as TFunction<readonly string[]>;

    expect(resolveLocalizedText(null, t)).toBe("");
    expect(resolveLocalizedText(undefined, t)).toBe("");
    expect(resolveLocalizedText("Aangepaste titel", t)).toBe("Aangepaste titel");
  });
});
