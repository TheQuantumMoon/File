import { useCallback, useEffect, useMemo, useState } from "react";
import { useTranslation } from "react-i18next";
import {
  getRoomConfig,
  resetRoomConfig,
  RoomConfigApiError,
  scaleAllWages,
  updateRoomConfig,
} from "../../services/roomConfigApi";
import type {
  CharacterConfigDto,
  EventCardConfigDto,
  JobConfigDto,
  RoomConfigDto,
} from "../../types/RoomConfigModel";
import DossierAmountsTab from "./DossierAmountsTab";
import InvestmentsTab from "./InvestmentsTab";
import TextsTab from "./TextsTab";
import WagesTab from "./WagesTab";

type EditorTab = "wages" | "investments" | "dossier" | "texts";

interface RoomConfigEditorProps {
  roomCode: string;
  isLocked: boolean;
  onClose: () => void;
}

const TABS: Array<{ id: EditorTab; labelKey: string; fallback: string }> = [
  { id: "wages", labelKey: "supervisor_editor.tabs.wages", fallback: "Lonen & Jobs" },
  { id: "investments", labelKey: "supervisor_editor.tabs.investments", fallback: "Inflatie & Rentes" },
  { id: "dossier", labelKey: "supervisor_editor.tabs.dossier", fallback: "Dossierbedragen" },
  { id: "texts", labelKey: "supervisor_editor.tabs.texts", fallback: "Teksten" },
];

function EditorHeader({
  roomCode,
  hasUnsavedChanges,
  effectiveLocked,
  onClose,
}: {
  roomCode: string;
  hasUnsavedChanges: boolean;
  effectiveLocked: boolean;
  onClose: () => void;
}) {
  const { t } = useTranslation();
  return (
    <header className="flex flex-wrap items-center justify-between gap-3 border-b border-slate-200 bg-white px-6 py-4">
      <div className="flex flex-wrap items-center gap-3">
        <h2 className="text-xl font-black tracking-tight text-teal-900">
          {t("supervisor_editor.title", "Speldata aanpassen")}
        </h2>
        <span className="rounded-full bg-teal-100 px-3 py-1 text-xs font-extrabold tracking-widest text-teal-800">
          {roomCode}
        </span>
        {hasUnsavedChanges && !effectiveLocked && (
          <span className="rounded-full bg-amber-100 px-3 py-1 text-xs font-bold text-amber-800">
            {t("supervisor_editor.unsaved_badge", "Onopgeslagen wijzigingen")}
          </span>
        )}
        {effectiveLocked && (
          <span className="rounded-full bg-rose-100 px-3 py-1 text-xs font-bold text-rose-700">
            {t("supervisor_editor.locked_badge", "Vergrendeld (spel gestart)")}
          </span>
        )}
      </div>

      <button
        type="button"
        onClick={onClose}
        className="rounded-full border border-slate-200 px-4 py-1.5 text-xs font-bold uppercase tracking-wider text-slate-600 hover:bg-slate-100"
      >
        {t("supervisor_editor.close", "Sluiten")}
      </button>
    </header>
  );
}

function EditorStatusBanners({
  statusMessage,
  errorMessage,
  fieldErrors,
}: {
  statusMessage: string | null;
  errorMessage: string | null;
  fieldErrors: Record<string, string[]>;
}) {
  if (!statusMessage && !errorMessage) return null;

  const flattened = Object.entries(fieldErrors).flatMap(([field, msgs]) =>
    msgs.map((msg) => `${field}: ${msg}`),
  );

  return (
    <div className="space-y-2 border-b border-slate-200 bg-white px-6 py-3">
      {statusMessage && (
        <div className="rounded-xl border border-teal-200 bg-teal-50 px-4 py-2 text-xs font-bold text-teal-800">
          {statusMessage}
        </div>
      )}
      {errorMessage && (
        <div
          role="alert"
          className="rounded-xl border border-rose-200 bg-rose-50 px-4 py-2 text-xs font-bold text-rose-700"
        >
          <p>{errorMessage}</p>
          {flattened.length > 0 && (
            <ul className="mt-1 list-disc pl-5 font-medium">
              {flattened.map((item) => (
                <li key={item}>{item}</li>
              ))}
            </ul>
          )}
        </div>
      )}
    </div>
  );
}

function EditorFooter({
  effectiveLocked,
  hasUnsavedChanges,
  isLoading,
  isSaving,
  isResetting,
  confirmReset,
  onRequestReset,
  onCancelReset,
  onConfirmReset,
  onCancelChanges,
  onSave,
}: {
  effectiveLocked: boolean;
  hasUnsavedChanges: boolean;
  isLoading: boolean;
  isSaving: boolean;
  isResetting: boolean;
  confirmReset: boolean;
  onRequestReset: () => void;
  onCancelReset: () => void;
  onConfirmReset: () => void;
  onCancelChanges: () => void;
  onSave: () => void;
}) {
  const { t } = useTranslation();
  return (
    <footer className="flex flex-wrap items-center justify-between gap-3 border-t border-slate-200 bg-white px-6 py-4">
      <div className="flex flex-wrap items-center gap-2">
        {!confirmReset ? (
          <button
            type="button"
            disabled={effectiveLocked || isLoading || isSaving || isResetting}
            onClick={onRequestReset}
            className="rounded-xl border border-rose-300 px-4 py-2 text-xs font-extrabold uppercase tracking-wider text-rose-600 transition hover:bg-rose-50 disabled:cursor-not-allowed disabled:opacity-40"
          >
            {t("supervisor_editor.actions.reset", "Reset naar standaardwaarden")}
          </button>
        ) : (
          <div className="flex items-center gap-2 rounded-xl border border-rose-300 bg-rose-50 px-3 py-1.5">
            <span className="text-xs font-bold text-rose-700">
              {t("supervisor_editor.actions.reset_confirm", "Zeker resetten?")}
            </span>
            <button
              type="button"
              disabled={isResetting}
              onClick={onConfirmReset}
              className="rounded-lg bg-rose-600 px-3 py-1 text-xs font-extrabold text-white hover:bg-rose-700 disabled:opacity-50"
            >
              {isResetting ? "..." : t("supervisor_editor.actions.confirm_yes", "Ja, reset")}
            </button>
            <button
              type="button"
              onClick={onCancelReset}
              className="rounded-lg border border-slate-300 bg-white px-3 py-1 text-xs font-bold text-slate-600 hover:bg-slate-100"
            >
              {t("supervisor_editor.actions.confirm_no", "Annuleer")}
            </button>
          </div>
        )}
      </div>

      <div className="flex flex-wrap items-center gap-3">
        <button
          type="button"
          disabled={!hasUnsavedChanges || effectiveLocked || isSaving}
          onClick={onCancelChanges}
          className="rounded-xl border border-slate-300 px-4 py-2 text-xs font-extrabold uppercase tracking-wider text-slate-600 transition hover:bg-slate-100 disabled:cursor-not-allowed disabled:opacity-40"
        >
          {t("supervisor_editor.actions.cancel", "Wijzigingen annuleren")}
        </button>
        <button
          type="button"
          disabled={!hasUnsavedChanges || effectiveLocked || isSaving}
          onClick={onSave}
          className="rounded-xl bg-teal-600 px-6 py-2 text-xs font-extrabold uppercase tracking-wider text-white shadow-sm transition hover:bg-teal-700 disabled:cursor-not-allowed disabled:bg-slate-300"
        >
          {isSaving
            ? t("supervisor_editor.actions.saving", "Opslaan...")
            : t("supervisor_editor.actions.save", "Opslaan")}
        </button>
      </div>
    </footer>
  );
}

export default function RoomConfigEditor({ roomCode, isLocked, onClose }: RoomConfigEditorProps) {
  const { t } = useTranslation();
  const [activeTab, setActiveTab] = useState<EditorTab>("wages");
  const [savedConfig, setSavedConfig] = useState<RoomConfigDto | null>(null);
  const [draftConfig, setDraftConfig] = useState<RoomConfigDto | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [isSaving, setIsSaving] = useState(false);
  const [isResetting, setIsResetting] = useState(false);
  const [confirmReset, setConfirmReset] = useState(false);
  const [statusMessage, setStatusMessage] = useState<string | null>(null);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [fieldErrors, setFieldErrors] = useState<Record<string, string[]>>({});

  const loadConfig = useCallback(async () => {
    setIsLoading(true);
    setErrorMessage(null);
    setFieldErrors({});
    try {
      const data = await getRoomConfig(roomCode);
      setSavedConfig(data);
      setDraftConfig(structuredClone(data));
    } catch (err) {
      setErrorMessage(err instanceof Error ? err.message : "Kon speldata niet laden.");
    } finally {
      setIsLoading(false);
    }
  }, [roomCode]);

  useEffect(() => {
    void loadConfig();
  }, [loadConfig]);

  const effectiveLocked = isLocked || Boolean(savedConfig?.isLocked);
  const currencySymbol = draftConfig?.currency?.symbol || "€";
  const hasUnsavedChanges = useMemo(
    () => Boolean(savedConfig && draftConfig && JSON.stringify(savedConfig) !== JSON.stringify(draftConfig)),
    [savedConfig, draftConfig],
  );

  const patchDraft = (updater: (prev: RoomConfigDto) => RoomConfigDto) => {
    setStatusMessage(null);
    setDraftConfig((prev) => (prev ? updater(prev) : prev));
  };

  const handleJobChange = (
    charIdx: number,
    jobIdx: number,
    field: keyof Pick<JobConfigDto, "brutStart" | "netStart" | "brutGrowth" | "netGrowth" | "pension">,
    value: number,
  ) =>
    patchDraft((prev) => ({
      ...prev,
      characters: prev.characters.map((c, ci) =>
        ci !== charIdx ? c : { ...c, jobs: c.jobs.map((j, ji) => (ji !== jobIdx ? j : { ...j, [field]: value })) },
      ),
    }));

  const handleCharacterChange = (index: number, patch: Partial<CharacterConfigDto>) =>
    patchDraft((prev) => ({
      ...prev,
      characters: prev.characters.map((c, i) => (i === index ? { ...c, ...patch } : c)),
    }));

  const handleEventCardChange = (index: number, patch: Partial<EventCardConfigDto>) =>
    patchDraft((prev) => ({
      ...prev,
      eventCards: prev.eventCards.map((e, i) => (i === index ? { ...e, ...patch } : e)),
    }));

  const handleSave = async () => {
    if (!draftConfig || effectiveLocked) return;
    setIsSaving(true);
    setErrorMessage(null);
    setFieldErrors({});
    setStatusMessage(null);
    try {
      const updated = await updateRoomConfig(roomCode, draftConfig);
      setSavedConfig(updated);
      setDraftConfig(structuredClone(updated));
      setStatusMessage(t("supervisor_editor.saved_success", "Wijzigingen succesvol opgeslagen."));
    } catch (err) {
      if (err instanceof RoomConfigApiError) {
        setErrorMessage(err.message);
        setFieldErrors(err.fieldErrors);
      } else {
        setErrorMessage(t("supervisor_editor.errors.save_failed", "Opslaan mislukt."));
      }
    } finally {
      setIsSaving(false);
    }
  };

  const handleConfirmReset = async () => {
    if (effectiveLocked) return;
    setIsResetting(true);
    setErrorMessage(null);
    setFieldErrors({});
    setStatusMessage(null);
    try {
      const fresh = await resetRoomConfig(roomCode);
      setSavedConfig(fresh);
      setDraftConfig(structuredClone(fresh));
      setConfirmReset(false);
      setStatusMessage(t("supervisor_editor.reset_success", "Standaardwaarden hersteld."));
    } catch (err) {
      setErrorMessage(err instanceof Error ? err.message : t("supervisor_editor.errors.reset_failed", "Reset mislukt."));
    } finally {
      setIsResetting(false);
    }
  };

  return (
    <div
      className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/60 p-4 backdrop-blur-xs"
      role="dialog"
      aria-modal="true"
      aria-label={t("supervisor_editor.title", "Speldata aanpassen")}
    >
      <div className="flex max-h-[92vh] w-full max-w-6xl flex-col overflow-hidden rounded-3xl border-2 border-teal-100 bg-slate-50 shadow-2xl">
        <EditorHeader
          roomCode={roomCode}
          hasUnsavedChanges={hasUnsavedChanges}
          effectiveLocked={effectiveLocked}
          onClose={onClose}
        />

        <nav className="flex flex-wrap gap-2 border-b border-slate-200 bg-white px-6 py-2.5">
          {TABS.map((tab) => (
            <button
              key={tab.id}
              type="button"
              onClick={() => setActiveTab(tab.id)}
              className={`rounded-full px-4 py-2 text-xs font-extrabold uppercase tracking-wider transition ${
                activeTab === tab.id
                  ? "bg-teal-600 text-white shadow-xs"
                  : "bg-slate-100 text-slate-600 hover:bg-teal-50 hover:text-teal-800"
              }`}
            >
              {t(tab.labelKey, tab.fallback)}
            </button>
          ))}
        </nav>

        <EditorStatusBanners statusMessage={statusMessage} errorMessage={errorMessage} fieldErrors={fieldErrors} />

        <div className="flex-1 overflow-y-auto p-6">
          {isLoading ? (
            <div className="py-16 text-center text-sm font-bold text-teal-700">
              {t("supervisor_editor.loading", "Spelconfiguratie laden...")}
            </div>
          ) : !draftConfig ? (
            <div className="py-16 text-center text-sm font-semibold text-rose-600">
              {errorMessage ?? t("supervisor_editor.errors.load_failed", "Kon speldata niet laden.")}
            </div>
          ) : (
            <div className="mx-auto max-w-5xl rounded-2xl border border-slate-200 bg-slate-50/50 p-4 sm:p-6">
              {activeTab === "wages" && (
                <WagesTab
                  characters={draftConfig.characters}
                  currencySymbol={currencySymbol}
                  disabled={effectiveLocked}
                  onJobChange={handleJobChange}
                  onScaleAllWages={(factor) => patchDraft((prev) => scaleAllWages(prev, factor))}
                />
              )}
              {activeTab === "investments" && (
                <InvestmentsTab
                  investments={draftConfig.investments}
                  disabled={effectiveLocked}
                  onChange={(investments) => patchDraft((prev) => ({ ...prev, investments }))}
                />
              )}
              {activeTab === "dossier" && (
                <DossierAmountsTab
                  dossierData={draftConfig.dossierData}
                  currencySymbol={currencySymbol}
                  disabled={effectiveLocked}
                  onChange={(dossierData) => patchDraft((prev) => ({ ...prev, dossierData }))}
                />
              )}
              {activeTab === "texts" && (
                <TextsTab
                  characters={draftConfig.characters}
                  eventCards={draftConfig.eventCards}
                  disabled={effectiveLocked}
                  onCharacterChange={handleCharacterChange}
                  onEventCardChange={handleEventCardChange}
                />
              )}
            </div>
          )}
        </div>

        <EditorFooter
          effectiveLocked={effectiveLocked}
          hasUnsavedChanges={hasUnsavedChanges}
          isLoading={isLoading}
          isSaving={isSaving}
          isResetting={isResetting}
          confirmReset={confirmReset}
          onRequestReset={() => setConfirmReset(true)}
          onCancelReset={() => setConfirmReset(false)}
          onConfirmReset={() => void handleConfirmReset()}
          onCancelChanges={() => {
            if (!savedConfig) return;
            setDraftConfig(structuredClone(savedConfig));
            setErrorMessage(null);
            setFieldErrors({});
            setStatusMessage(null);
          }}
          onSave={() => void handleSave()}
        />
      </div>
    </div>
  );
}
