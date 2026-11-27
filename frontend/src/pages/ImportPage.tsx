import { useRef, useState, type FormEvent } from 'react';
import { Link } from 'react-router-dom';
import { downloadExcelTemplate } from '../services/importService';
import { projectService, type UploadProjectResult } from '../services/projectService';

export function ImportPage() {
  const [isDownloading, setIsDownloading] = useState(false);
  const [isUploading, setIsUploading] = useState(false);

  const fileInputRef = useRef<HTMLInputElement | null>(null);
  const [selectedFile, setSelectedFile] = useState<File | null>(null);
  const [description, setDescription] = useState('');
  const [sharepointUrl, setSharepointUrl] = useState('');

  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [downloadSuccess, setDownloadSuccess] = useState<string | null>(null);
  const [uploadResult, setUploadResult] = useState<UploadResultState | null>(null);

  function resetUploadForm() {
    setSelectedFile(null);
    if (fileInputRef.current) fileInputRef.current.value = '';
    setDescription('');
    setSharepointUrl('');
  }

  async function handleDownloadTemplate() {
    setIsDownloading(true);
    setErrorMessage(null);
    setDownloadSuccess(null);

    try {
      await downloadExcelTemplate('physicochemical');
      setDownloadSuccess('Het HWT Excel-sjabloon is succesvol gedownload.');
    } catch (error) {
      setErrorMessage(
        error instanceof Error
          ? error.message
          : 'Downloaden van het Excel-sjabloon is mislukt.',
      );
    } finally {
      setIsDownloading(false);
    }
  }

  async function handleUploadProject(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!selectedFile) {
      setErrorMessage('Selecteer eerst een ingevuld Excel-sjabloon (.xlsx).');
      return;
    }

    setIsUploading(true);
    setErrorMessage(null);
    setUploadResult(null);

    try {
      const result = await projectService.uploadProject({
        file: selectedFile,
        description,
        sharepointUrl,
      });
      setUploadResult(result);
      resetUploadForm();
    } catch (error) {
      setErrorMessage(
        error instanceof Error
          ? error.message
          : 'Uploaden van het projectbestand is mislukt.',
      );
    } finally {
      setIsUploading(false);
    }
  }

  return (
    <div className="space-y-6">
      <section className="rounded-lg border border-slate-200 bg-white p-6 shadow-sm">
        <div className="flex flex-col justify-between gap-4 lg:flex-row lg:items-center">
          <div>
            <h1 className="text-lg font-bold text-slate-900">
              Data importeren (Oppervlaktewater P1 &amp; P2)
            </h1>
            <p className="mt-1 text-sm text-slate-600">
              Download het gestandaardiseerde Excel-sjabloon met de 4 verplichte
              tabbladen (
              <code className="rounded bg-slate-100 px-1.5 py-0.5 text-xs font-semibold text-slate-800">
                1_Project_Metadata
              </code>
              ,{' '}
              <code className="rounded bg-slate-100 px-1.5 py-0.5 text-xs font-semibold text-slate-800">
                2_Locaties
              </code>
              ,{' '}
              <code className="rounded bg-slate-100 px-1.5 py-0.5 text-xs font-semibold text-slate-800">
                3_Metingen_Fysico_Chemie
              </code>{' '}
              en{' '}
              <code className="rounded bg-slate-100 px-1.5 py-0.5 text-xs font-semibold text-slate-800">
                4_Biologie_MMIF
              </code>
              ) om meetgegevens en projectmetadata correct aan te leveren.
            </p>
          </div>

          <button
            type="button"
            onClick={handleDownloadTemplate}
            disabled={isDownloading}
            className="inline-flex shrink-0 items-center justify-center rounded-md bg-sky-800 px-4 py-2 text-sm font-semibold text-white shadow-sm hover:bg-sky-900 disabled:cursor-not-allowed disabled:opacity-50"
          >
            {isDownloading
              ? 'Sjabloon ophalen...'
              : 'Download HWT Sjabloon (.xlsx)'}
          </button>
        </div>

        {downloadSuccess && (
          <div
            role="status"
            className="mt-4 rounded-md border border-emerald-200 bg-emerald-50 p-3 text-sm text-emerald-800"
          >
            {downloadSuccess}
          </div>
        )}
      </section>

      <section className="rounded-lg border border-slate-200 bg-white p-6 shadow-sm">
        <h2 className="text-base font-bold text-slate-900">
          Project opladen
        </h2>
        <p className="mt-1 text-sm text-slate-600">
          Laad een ingevuld <code className="font-mono text-xs">.xlsx</code>-sjabloon
          op. De projectmetadata wordt automatisch ingelezen uit tabblad{' '}
          <span className="font-semibold text-slate-800">1_Project_Metadata</span>{' '}
          (standaard in <span className="font-semibold text-slate-800">Werkfase</span>).
        </p>

        <form onSubmit={handleUploadProject} className="mt-4 space-y-4">
          <div>
            <label
              htmlFor="project-file"
              className="block text-sm font-medium text-slate-700"
            >
              Excel-bestand (.xlsx) *
            </label>
            <input
              ref={fileInputRef}
              id="project-file"
              type="file"
              accept=".xlsx"
              onChange={(e) => setSelectedFile(e.target.files?.[0] ?? null)}
              className="mt-1 block w-full rounded-md border border-slate-300 bg-slate-50 px-3 py-2 text-sm text-slate-700 file:mr-4 file:rounded file:border-0 file:bg-sky-800 file:px-3 file:py-1.5 file:text-xs file:font-semibold file:text-white hover:file:bg-sky-900"
            />
          </div>

          <div>
            <label
              htmlFor="project-description"
              className="block text-sm font-medium text-slate-700"
            >
              Korte projectbeschrijving (optioneel)
            </label>
            <input
              id="project-description"
              type="text"
              value={description}
              onChange={(e) => setDescription(e.target.value)}
              placeholder="Bijv. Staalname Schelde-estuarium voorjaar 2026"
              className="mt-1 block w-full rounded-md border border-slate-300 px-3 py-2 text-sm text-slate-900 shadow-sm focus:border-sky-700 focus:outline-none"
            />
          </div>

          <div>
            <label
              htmlFor="project-sharepoint"
              className="block text-sm font-medium text-slate-700"
            >
              SharePoint-link (optioneel — overschrijft Excel-veld B5)
            </label>
            <input
              id="project-sharepoint"
              type="url"
              value={sharepointUrl}
              onChange={(e) => setSharepointUrl(e.target.value)}
              placeholder="https://hogent.sharepoint.com/..."
              className="mt-1 block w-full rounded-md border border-slate-300 px-3 py-2 text-sm text-slate-900 shadow-sm focus:border-sky-700 focus:outline-none"
            />
          </div>

          <div className="pt-1">
            <button
              type="submit"
              disabled={isUploading || !selectedFile}
              className="inline-flex items-center justify-center rounded-md bg-emerald-700 px-4 py-2 text-sm font-semibold text-white shadow-sm hover:bg-emerald-800 disabled:cursor-not-allowed disabled:opacity-50"
            >
              {isUploading ? 'Bezig met uploaden...' : 'Project uploaden'}
            </button>
          </div>
        </form>

        {errorMessage && (
          <div
            role="alert"
            className="mt-4 rounded-md border border-red-200 bg-red-50 p-3 text-sm text-red-800"
          >
            {errorMessage}
          </div>
        )}

        {uploadResult && (
          <div
            role="status"
            className="mt-4 space-y-3 rounded-md border border-emerald-200 bg-emerald-50 p-4 text-sm text-emerald-900"
          >
            <div className="flex flex-wrap items-center justify-between gap-2">
              <span>
                <strong>Data geüpload!</strong>{' '}
                {uploadResult.isOfflineFallback
                  ? 'Backend niet bereikbaar — het project is tijdelijk lokaal opgeslagen als '
                  : 'Het project is ingelezen en toegevoegd als '}
                <em>
                  {uploadResult.project.phase === 'FINAAL'
                    ? 'Finaal'
                    : 'Werkfase'}
                </em>
                .
              </span>
              <Link
                to="/projects"
                className="font-semibold text-emerald-800 underline hover:text-emerald-950"
              >
                Ga naar Projecten →
              </Link>
            </div>

            {uploadResult.importSummary && (
              <div className="rounded border border-emerald-200 bg-white/80 p-3 text-xs text-slate-700">
                <p className="font-semibold text-slate-900">
                  Ingelezen samenvatting ({uploadResult.importSummary.metaData.projectCode} —{' '}
                  {uploadResult.importSummary.metaData.title})
                </p>
                <ul className="mt-1.5 grid gap-1 sm:grid-cols-2">
                  <li>
                    <span className="font-medium">Type analyse:</span>{' '}
                    {uploadResult.importSummary.metaData.typeAnalysis}
                  </li>
                  <li>
                    <span className="font-medium">Opgeladen door:</span>{' '}
                    {uploadResult.importSummary.metaData.uploadedBy}
                  </li>
                  <li>
                    <span className="font-medium">Locaties (tab 2):</span>{' '}
                    {uploadResult.importSummary.locations.length}
                  </li>
                  <li>
                    <span className="font-medium">Metingen (tab 3 &amp; 4):</span>{' '}
                    {uploadResult.importSummary.fysicoChemMeasurements.length}{' '}
                    fysicochemisch,{' '}
                    {uploadResult.importSummary.bioMeasurements.length} biologisch
                  </li>
                </ul>
              </div>
            )}
          </div>
        )}
      </section>
    </div>
  );
}

type UploadResultState = UploadProjectResult;