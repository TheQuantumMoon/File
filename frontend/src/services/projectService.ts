import type { HwtProject, ImportTemplateResponseDto, ProjectPhase } from '../types/project';
import { getOidcAccessToken } from './importService';

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? 'https://localhost:7019/api';
const BACKEND_ORIGIN = API_BASE_URL.replace(/\/api\/?$/, '');
const STORAGE_KEY = 'hwt_projects_cache';

interface BackendProjectDto {
  id?: number | string;
  titel?: string;
  title?: string;
  beschrijvingMetadata?: string | null;
  description?: string;
  sharepointUrl?: string | null;
  ckanPackageId?: string | null;
  isHistorisch?: boolean;
  phase?: ProjectPhase;
  ckanPublished?: boolean;
  uploadedAt?: string;
  fileName?: string;
}

export interface UploadProjectOptions {
  file: File;
  description: string;
  sharepointUrl?: string;
}

export interface UploadProjectResult {
  project: HwtProject;
  importSummary: ImportTemplateResponseDto | null;
  isOfflineFallback?: boolean;
}

function authHeaders(extra?: Record<string, string>): Record<string, string> {
  const token = getOidcAccessToken();
  return { ...(token ? { Authorization: `Bearer ${token}` } : {}), ...extra };
}

function mapToHwtProject(raw: BackendProjectDto): HwtProject {
  const ckanPublished = raw.ckanPublished ?? Boolean(raw.ckanPackageId);
  return {
    id: String(raw.id ?? `proj-${Date.now()}`),
    title: raw.titel ?? raw.title ?? 'Onbekend project',
    description: raw.beschrijvingMetadata ?? raw.description ?? '',
    sharepointUrl: raw.sharepointUrl ?? undefined,
    phase: raw.phase ?? (raw.isHistorisch || ckanPublished ? 'FINAAL' : 'WERKVERSIE'),
    ckanPublished,
    uploadedAt: raw.uploadedAt ?? new Date().toISOString(),
    fileName: raw.fileName,
  };
}

const INITIAL_SEED_PROJECTS: HwtProject[] = [
  {
    id: 'proj-1',
    title: 'Monitoring Schelde-estuarium 2026',
    description: 'Fysicochemische en biologische staalnames langs 12 meetpunten tussen Gent en Antwerpen.',
    sharepointUrl: 'https://hogent.sharepoint.com/sites/HWT-Data/Shared%20Documents/Schelde-2026',
    phase: 'FINAAL',
    ckanPublished: false,
    uploadedAt: '2026-11-24T10:15:00Z',
    fileName: 'HWT_Schelde_2026.xlsx',
  },
  {
    id: 'proj-2',
    title: 'Bodemkwaliteit Leievallei Q4',
    description: 'Eerste veldmetingen pH, geleidbaarheid en macro-invertebraten (in verwerking).',
    sharepointUrl: 'https://hogent.sharepoint.com/sites/HWT-Data/Shared%20Documents/Leievallei-Q4',
    phase: 'WERKVERSIE',
    ckanPublished: false,
    uploadedAt: '2026-11-25T09:30:00Z',
    fileName: 'HWT_Leievallei_Q4.xlsx',
  },
];

function getLocalProjects(): HwtProject[] {
  const raw = sessionStorage.getItem(STORAGE_KEY);
  if (!raw) {
    sessionStorage.setItem(STORAGE_KEY, JSON.stringify(INITIAL_SEED_PROJECTS));
    return INITIAL_SEED_PROJECTS;
  }
  return JSON.parse(raw) as HwtProject[];
}

function saveLocalProjects(projects: HwtProject[]): void {
  sessionStorage.setItem(STORAGE_KEY, JSON.stringify(projects));
}

function prependLocalProject(project: HwtProject): void {
  saveLocalProjects([project, ...getLocalProjects()]);
}

function formatFileNameAsTitle(fileName: string): string {
  return fileName.replace(/\.(xlsx|xls|csv)$/i, '').replace(/[_-]+/g, ' ');
}

async function extractUploadError(response: Response): Promise<string> {
  const fallback = `Upload mislukt (HTTP ${response.status}).`;
  try {
    const errBody = (await response.json()) as { message?: string; detail?: string };
    if (!errBody.message) return fallback;
    return errBody.detail ? `${errBody.message} (${errBody.detail})` : errBody.message;
  } catch {
    return fallback;
  }
}

function resolveSharepointUrl(
  overrideUrl: string | undefined,
  dtoUrl?: string | null
): string | undefined {
  if (overrideUrl?.trim()) return overrideUrl.trim();
  if (dtoUrl && dtoUrl !== '*SharePoint Link*') return dtoUrl;
  return undefined;
}

function buildProjectFromDto(
  dto: ImportTemplateResponseDto,
  options: UploadProjectOptions
): HwtProject {
  const locationsCount = dto.locations?.length ?? 0;
  const measurementsCount =
    (dto.fysicoChemMeasurements?.length ?? 0) + (dto.bioMeasurements?.length ?? 0);
  const typeAnalysis = dto.metaData?.typeAnalysis || 'Import';

  return {
    id: `proj-${Date.now()}`,
    title: dto.metaData?.title?.trim() || formatFileNameAsTitle(options.file.name),
    description:
      options.description.trim() ||
      `${typeAnalysis} (${locationsCount} locaties, ${measurementsCount} metingen)`,
    sharepointUrl: resolveSharepointUrl(options.sharepointUrl, dto.metaData?.sharepointUrl),
    phase: dto.metaData?.status?.toUpperCase() === 'FINAAL' ? 'FINAAL' : 'WERKVERSIE',
    ckanPublished: false,
    uploadedAt: new Date().toISOString(),
    fileName: options.file.name,
    projectCode: dto.metaData?.projectCode,
    typeAnalysis: dto.metaData?.typeAnalysis,
    locationsCount,
    measurementsCount,
    importData: dto,
  };
}

function buildFallbackProject(options: UploadProjectOptions): HwtProject {
  return {
    id: `proj-${Date.now()}`,
    title: formatFileNameAsTitle(options.file.name),
    description: options.description.trim() || 'Geïmporteerd HWT meetproject (offline opgeslagen).',
    sharepointUrl: options.sharepointUrl?.trim() || undefined,
    phase: 'WERKVERSIE',
    ckanPublished: false,
    uploadedAt: new Date().toISOString(),
    fileName: options.file.name,
  };
}

async function syncProjectPut(
  projectId: string,
  ckanPackageId: string | null,
  isHistorisch: boolean
): Promise<void> {
  const current = getLocalProjects().find((p) => p.id === projectId);
  if (!/^\d+$/.test(projectId) || !current) return;

  try {
    await fetch(`${API_BASE_URL}/Project/${projectId}`, {
      method: 'PUT',
      headers: authHeaders({ 'Content-Type': 'application/json' }),
      body: JSON.stringify({
        aangemaaktDoorId: 1,
        projectCode: `PRJ-${projectId}`,
        titel: current.title,
        typeAnalyse: 'Fysico_Chemie',
        beschrijvingMetadata: current.description,
        sharepointUrl: current.sharepointUrl ?? null,
        ckanPackageId,
        isHistorisch,
      }),
    });
  } catch {
    // Fallback lokaal
  }
}

export const projectService = {
  // 1. Haal alle projecten op
  async getAll(): Promise<HwtProject[]> {
    const local = getLocalProjects();
    try {
      const response = await fetch(`${API_BASE_URL}/Project`, {
        headers: authHeaders(),
      });
      if (response.ok) {
        const data = (await response.json()) as BackendProjectDto[];
        const mapped = Array.isArray(data) ? data.map(mapToHwtProject) : [];
        if (mapped.length > 0) {
          const seen = new Set(mapped.map((p) => p.id));
          return [...mapped, ...local.filter((p) => !seen.has(p.id))];
        }
      }
    } catch {
      // Backend nog niet actief -> gebruik lokale cache
    }
    return local;
  },

  // 2. Upload nieuw project-template (POST /import)
  async uploadProject(
    fileOrOptions: File | UploadProjectOptions,
    description = '',
    sharepointUrl?: string
  ): Promise<UploadProjectResult> {
    const options: UploadProjectOptions =
      fileOrOptions instanceof File
        ? { file: fileOrOptions, description, sharepointUrl }
        : fileOrOptions;

    const formData = new FormData();
    formData.append('file', options.file);

    try {
      const response = await fetch(`${BACKEND_ORIGIN}/import`, {
        method: 'POST',
        headers: authHeaders(),
        body: formData,
      });

      if (!response.ok) {
        throw new Error(await extractUploadError(response));
      }

      const dto = (await response.json()) as ImportTemplateResponseDto;
      const project = buildProjectFromDto(dto, options);
      prependLocalProject(project);
      return { project, importSummary: dto };
    } catch (error) {
      if (error instanceof Error && error.message !== 'Failed to fetch') {
        throw error;
      }
      const fallbackProject = buildFallbackProject(options);
      prependLocalProject(fallbackProject);
      return { project: fallbackProject, importSummary: null, isOfflineFallback: true };
    }
  },

  // 3. Wissel tussen WERKVERSIE en FINAAL
  async updatePhase(projectId: string, newPhase: ProjectPhase): Promise<void> {
    const current = getLocalProjects().find((p) => p.id === projectId);
    const ckanId =
      newPhase === 'WERKVERSIE' ? null : current?.ckanPublished ? `ckan-${projectId}` : null;

    await syncProjectPut(projectId, ckanId, newPhase === 'FINAAL');

    const updated = getLocalProjects().map((p) =>
      p.id === projectId
        ? { ...p, phase: newPhase, ckanPublished: newPhase === 'WERKVERSIE' ? false : p.ckanPublished }
        : p
    );
    saveLocalProjects(updated);
  },

  // 4. Publiceer finaal project naar CKAN
  async publishToCkan(projectId: string): Promise<void> {
    await syncProjectPut(projectId, `ckan-${projectId}`, true);

    const updated = getLocalProjects().map((p) =>
      p.id === projectId ? { ...p, ckanPublished: true } : p
    );
    saveLocalProjects(updated);
  },
};