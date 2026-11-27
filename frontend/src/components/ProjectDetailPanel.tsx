import type { HwtProject } from '../types/project';
import { ProjectDetailTabs } from './ProjectDetailTabs';

interface ProjectDetailPanelProps {
  project: HwtProject;
  onClose: () => void;
}

export function ProjectDetailPanel({ project, onClose }: ProjectDetailPanelProps) {
  const meta = project.importData?.metaData;
  const formattedDate = new Date(project.uploadedAt).toLocaleString('nl-BE', {
    dateStyle: 'medium',
    timeStyle: 'short',
  });

  return (
    <div
      role="region"
      aria-label={`Details van ${project.title}`}
      className="mt-4 border-t border-slate-200 pt-4 text-sm text-slate-700"
    >
      <div className="mb-3 flex items-center justify-between">
        <h3 className="text-xs font-bold uppercase tracking-wide text-slate-500">
          Projectmetadata &amp; Auditoverzicht
        </h3>
        <button
          type="button"
          onClick={onClose}
          className="text-xs font-semibold text-slate-500 hover:text-slate-800"
        >
          Sluiten ✕
        </button>
      </div>

      <dl className="grid gap-3 rounded-md border border-slate-200 bg-slate-50 p-4 text-xs sm:grid-cols-2 lg:grid-cols-4">
        <div>
          <dt className="font-semibold text-slate-500">Projectcode &amp; Versie</dt>
          <dd className="mt-0.5 font-mono text-slate-900">
            {meta?.projectCode || project.projectCode || project.id}
            {meta?.versionNumber ? ` (v${meta.versionNumber})` : ''}
          </dd>
        </div>

        <div>
          <dt className="font-semibold text-slate-500">Opgeladen door</dt>
          <dd className="mt-0.5 text-slate-900">{meta?.uploadedBy || 'Onbekend'}</dd>
        </div>

        <div>
          <dt className="font-semibold text-slate-500">Type analyse / Sjabloon</dt>
          <dd className="mt-0.5 text-slate-900">
            {meta?.typeAnalysis || project.typeAnalysis || 'Niet gespecificeerd'}
            {meta?.templateType ? ` · ${meta.templateType}` : ''}
          </dd>
        </div>

        <div>
          <dt className="font-semibold text-slate-500">Historische dataset</dt>
          <dd className="mt-0.5 text-slate-900">
            {meta ? (meta.isHistoric ? 'Ja (historisch)' : 'Nee (actueel)') : 'Onbekend'}
          </dd>
        </div>

        <div>
          <dt className="font-semibold text-slate-500">Bronbestand</dt>
          <dd className="mt-0.5 truncate font-mono text-slate-900">
            {meta?.sourceFileName || project.fileName || 'Onbekend bestand'}
          </dd>
        </div>

        <div>
          <dt className="font-semibold text-slate-500">Meetlocaties</dt>
          <dd className="mt-0.5 text-slate-900">
            {project.locationsCount ?? project.importData?.locations?.length ?? 0} locaties
          </dd>
        </div>

        <div>
          <dt className="font-semibold text-slate-500">Metingen (totaal)</dt>
          <dd className="mt-0.5 text-slate-900">
            {project.measurementsCount ?? 0} metingen
          </dd>
        </div>

        <div>
          <dt className="font-semibold text-slate-500">Opgeladen op</dt>
          <dd className="mt-0.5 text-slate-900">{formattedDate}</dd>
        </div>
      </dl>

      {project.importData ? (
        <ProjectDetailTabs importData={project.importData} />
      ) : (
        <p className="mt-3 rounded-md border border-dashed border-slate-200 bg-slate-50 px-3 py-2 text-xs text-slate-500">
          Geen ingelezen Excel-rijen beschikbaar voor dit bestaande voorbeelddocument. Upload een nieuw .xlsx-sjabloon via Import om alle tabbladen hier te inspecteren.
        </p>
      )}
    </div>
  );
}