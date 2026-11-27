import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { ProjectDetailPanel } from '../components/ProjectDetailPanel';
import useUserData from '../context/useUserData';
import { projectService } from '../services/projectService';
import type { HwtProject, ProjectPhase } from '../types/project';

export function ProjectsPage() {
  const { role } = useUserData();
  const [projects, setProjects] = useState<HwtProject[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [feedback, setFeedback] = useState<string | null>(null);
  const [expandedProjectId, setExpandedProjectId] = useState<string | null>(null);

  const canManageProjects =
    role === 'Admin' || role === 'Beheerder' || role === 'Onderzoeker';

  useEffect(() => {
    let isMounted = true;

    async function fetchInitialProjects() {
      const data = await projectService.getAll();
      if (isMounted) {
        setProjects(data);
        setIsLoading(false);
      }
    }

    void fetchInitialProjects();

    return () => {
      isMounted = false;
    };
  }, []);

  async function refreshProjects() {
    const data = await projectService.getAll();
    setProjects(data);
  }

  async function handleTogglePhase(project: HwtProject) {
    const nextPhase: ProjectPhase =
      project.phase === 'WERKVERSIE' ? 'FINAAL' : 'WERKVERSIE';
    await projectService.updatePhase(project.id, nextPhase);
    setFeedback(
      `Project "${project.title}" staat nu op ${
        nextPhase === 'FINAAL' ? 'Finaalfase' : 'Werkfase'
      }.`,
    );
    await refreshProjects();
  }

  async function handleUploadToCkan(project: HwtProject) {
    await projectService.publishToCkan(project.id);
    setFeedback(`Project "${project.title}" is gepubliceerd naar CKAN.`);
    await refreshProjects();
  }

  function handleToggleDetails(projectId: string) {
    setExpandedProjectId((prev) => (prev === projectId ? null : projectId));
  }

  return (
    <div className="space-y-6">
      <section className="flex flex-wrap items-center justify-between gap-4 rounded-lg border border-slate-200 bg-white p-6 shadow-sm">
        <div>
          <h1 className="text-lg font-bold text-slate-900">
            Geüploade Projecten &amp; Datasets
          </h1>
          <p className="mt-1 text-sm text-slate-600">
            Beheer geïmporteerde meetprojecten, controleer de validatiefase en
            publiceer finale datasets naar CKAN.
          </p>
        </div>

        {canManageProjects && (
          <Link
            to="/import"
            className="inline-flex items-center justify-center rounded-md bg-sky-800 px-4 py-2 text-sm font-semibold text-white shadow-sm hover:bg-sky-900"
          >
            + Nieuw project uploaden
          </Link>
        )}
      </section>

      {feedback && (
        <div
          role="status"
          className="rounded-md border border-emerald-200 bg-emerald-50 p-3 text-sm text-emerald-800"
        >
          {feedback}
        </div>
      )}

      {isLoading ? (
        <p className="text-sm text-slate-600">Projecten laden...</p>
      ) : projects.length === 0 ? (
        <div className="rounded-lg border border-dashed border-slate-300 bg-white p-8 text-center text-sm text-slate-600">
          Nog geen projecten geüpload.
        </div>
      ) : (
        <div className="grid gap-4">
          {projects.map((project) => {
            const isFinal = project.phase === 'FINAAL';
            const isExpanded = expandedProjectId === project.id;

            return (
              <article
                key={project.id}
                className="rounded-lg border border-slate-200 bg-white p-6 shadow-sm"
              >
                <div className="flex flex-col justify-between gap-4 lg:flex-row lg:items-start">
                  <div className="space-y-2">
                    <div className="flex flex-wrap items-center gap-2.5">
                      <h2 className="text-base font-bold text-slate-900">
                        {project.title}
                      </h2>

                      <span
                        className={`rounded-full px-2.5 py-0.5 text-xs font-semibold ${
                          isFinal
                            ? 'bg-emerald-100 text-emerald-800'
                            : 'bg-amber-100 text-amber-800'
                        }`}
                      >
                        {isFinal ? 'Finaalfase' : 'Werkfase'}
                      </span>

                      {project.ckanPublished && (
                        <span className="rounded-full bg-sky-100 px-2.5 py-0.5 text-xs font-semibold text-sky-800">
                          Gepubliceerd op CKAN ✓
                        </span>
                      )}
                    </div>

                    <p className="text-sm text-slate-600">
                      {project.description}
                    </p>

                    <div className="flex flex-wrap items-center gap-4 pt-1 text-xs text-slate-500">
                      <span>
                        Geüpload op{' '}
                        {new Date(project.uploadedAt).toLocaleDateString('nl-BE')}
                      </span>

                      {project.sharepointUrl ? (
                        <a
                          href={project.sharepointUrl}
                          target="_blank"
                          rel="noopener noreferrer"
                          className="font-medium text-sky-700 underline hover:text-sky-900"
                        >
                          SharePoint-map openen ↗
                        </a>
                      ) : (
                        <span>Geen SharePoint-link</span>
                      )}
                    </div>
                  </div>

                  <div className="flex flex-wrap items-center gap-2.5">
                    {canManageProjects && (
                      <button
                        type="button"
                        onClick={() => handleTogglePhase(project)}
                        className="rounded-md border border-slate-300 bg-white px-3 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-50"
                      >
                        {isFinal
                          ? 'Terug naar Werkfase'
                          : 'Zet op Finaalfase'}
                      </button>
                    )}

                    {canManageProjects && isFinal && (
                      <button
                        type="button"
                        onClick={() => handleUploadToCkan(project)}
                        disabled={project.ckanPublished}
                        className="rounded-md bg-sky-800 px-3 py-1.5 text-xs font-semibold text-white shadow-sm hover:bg-sky-900 disabled:cursor-not-allowed disabled:opacity-50"
                      >
                        {project.ckanPublished
                          ? 'Op CKAN gepubliceerd'
                          : 'Upload to CKAN'}
                      </button>
                    )}

                    <button
                      type="button"
                      aria-expanded={isExpanded}
                      onClick={() => handleToggleDetails(project.id)}
                      className={`rounded-md border px-3 py-1.5 text-xs font-semibold transition-colors ${
                        isExpanded
                          ? 'border-sky-700 bg-sky-50 text-sky-900'
                          : 'border-slate-300 bg-white text-slate-700 hover:bg-slate-50'
                      }`}
                    >
                      {isExpanded ? 'Details verbergen ▲' : 'Details ▼'}
                    </button>
                  </div>
                </div>

                {isExpanded && (
                  <ProjectDetailPanel
                    project={project}
                    onClose={() => setExpandedProjectId(null)}
                  />
                )}
              </article>
            );
          })}
        </div>
      )}
    </div>
  );
}