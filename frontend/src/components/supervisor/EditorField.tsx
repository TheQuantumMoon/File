import type { ReactNode } from "react";

const FIELD_WRAPPER_CLASS =
  "inline-flex items-center rounded-md border border-dashed border-slate-300 bg-amber-50/40 px-2 py-1 focus-within:border-solid focus-within:border-teal-600 focus-within:bg-white";
const NUMERIC_INPUT_CLASS =
  "w-20 bg-transparent text-right text-sm font-semibold text-slate-800 outline-none placeholder:text-slate-400 disabled:cursor-not-allowed disabled:text-slate-400";
const TEXT_INPUT_CLASS =
  "w-full rounded-md border border-dashed border-slate-300 bg-amber-50/40 px-2.5 py-1.5 text-sm text-slate-800 outline-none focus:border-solid focus:border-teal-600 focus:bg-white disabled:cursor-not-allowed disabled:bg-slate-100 disabled:text-slate-400";

function FieldBox({ prefix, suffix, children }: { prefix?: string; suffix?: string; children: ReactNode }) {
  return (
    <div className={FIELD_WRAPPER_CLASS}>
      {prefix && <span className="mr-1 text-xs font-bold text-slate-500 select-none">{prefix}</span>}
      {children}
      {suffix && <span className="ml-1 text-xs font-bold text-slate-500 select-none">{suffix}</span>}
    </div>
  );
}

interface CurrencyInputProps {
  value: number;
  currencySymbol: string;
  ariaLabel: string;
  disabled?: boolean;
  step?: string;
  onChange: (value: number) => void;
}

export function CurrencyInput({
  value,
  currencySymbol,
  ariaLabel,
  disabled = false,
  step = "1",
  onChange,
}: CurrencyInputProps) {
  return (
    <FieldBox prefix={currencySymbol}>
      <input
        type="number"
        min={0}
        step={step}
        aria-label={ariaLabel}
        disabled={disabled}
        value={Number.isFinite(value) ? value : 0}
        onChange={(e) => {
          const parsed = Number(e.target.value);
          onChange(Number.isFinite(parsed) ? parsed : 0);
        }}
        className={NUMERIC_INPUT_CLASS}
      />
    </FieldBox>
  );
}

interface OptionalCurrencyInputProps {
  value: number | null;
  currencySymbol: string;
  ariaLabel: string;
  disabled?: boolean;
  onChange: (value: number | null) => void;
}

export function OptionalCurrencyInput({
  value,
  currencySymbol,
  ariaLabel,
  disabled = false,
  onChange,
}: OptionalCurrencyInputProps) {
  return (
    <FieldBox prefix={currencySymbol}>
      <input
        type="number"
        min={0}
        step="1"
        placeholder="/"
        aria-label={ariaLabel}
        disabled={disabled}
        value={value ?? ""}
        onChange={(e) => {
          if (e.target.value.trim() === "") return onChange(null);
          const parsed = Number(e.target.value);
          onChange(Number.isFinite(parsed) ? parsed : null);
        }}
        className={NUMERIC_INPUT_CLASS}
      />
    </FieldBox>
  );
}

interface PercentInputProps {
  decimalValue: number;
  ariaLabel: string;
  disabled?: boolean;
  minPercent?: number;
  maxPercent?: number;
  onChange: (decimalValue: number) => void;
}

export function PercentInput({
  decimalValue,
  ariaLabel,
  disabled = false,
  minPercent = -50,
  maxPercent = 100,
  onChange,
}: PercentInputProps) {
  const displayPercent = Math.round(decimalValue * 10000) / 100;

  return (
    <FieldBox suffix="%">
      <input
        type="number"
        min={minPercent}
        max={maxPercent}
        step="0.1"
        aria-label={ariaLabel}
        disabled={disabled}
        value={Number.isFinite(displayPercent) ? displayPercent : 0}
        onChange={(e) => {
          const parsed = Number(e.target.value);
          if (Number.isFinite(parsed)) onChange(Math.round(parsed * 100) / 10000);
        }}
        className={NUMERIC_INPUT_CLASS}
      />
    </FieldBox>
  );
}

interface InlineTextInputProps {
  value: string;
  ariaLabel: string;
  disabled?: boolean;
  onChange: (value: string) => void;
}

export function InlineTextInput({ value, ariaLabel, disabled = false, onChange }: InlineTextInputProps) {
  return (
    <input
      type="text"
      aria-label={ariaLabel}
      disabled={disabled}
      value={value}
      onChange={(e) => onChange(e.target.value)}
      className={TEXT_INPUT_CLASS}
    />
  );
}

export function InlineTextArea({ value, ariaLabel, disabled = false, onChange }: InlineTextInputProps) {
  return (
    <textarea
      rows={2}
      aria-label={ariaLabel}
      disabled={disabled}
      value={value}
      onChange={(e) => onChange(e.target.value)}
      className={TEXT_INPUT_CLASS}
    />
  );
}
