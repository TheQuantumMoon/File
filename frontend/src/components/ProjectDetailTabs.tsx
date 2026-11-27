import { useState } from 'react';
import type { ImportTemplateResponseDto } from '../types/project';

type DetailTab = 'locations' | 'fysico' | 'bio';

interface ProjectDetailTabsProps {
  importData: ImportTemplateResponseDto;
}

const PREVIEW_LIMIT = 10;

export function ProjectDetailTabs({ importData }: ProjectDetailTabsProps) {
  const [activeTab, setActiveTab] = useState<DetailTab>('locations');
  const [showAllRows, setShowAllRows] = useState(false);

  const locations = importData.locations ?? [];
  const fysico = importData.fysicoChemMeasurements ?? [];
  const bio = importData.bioMeasurements ?? [];

  const activeRowsCount =
    activeTab === 'locations'
      ? locations.length
      : activeTab === 'fysico'
        ? fysico.length
        : bio.length;

  function switchTab(tab: DetailTab) {
    setActiveTab(tab);
    setShowAllRows(false);
  }

  return (
    <div className="mt-4 space-y-3">
      <div className="flex flex-wrap items-center justify-between gap-2 border-b border-slate-200 pb-2">
        <div className="flex flex-wrap gap-1.5" role="tablist">
          <button
            type="button"
            role="tab"
            aria-selected={activeTab === 'locations'}
            onClick={() => switchTab('locations')}
            className={`rounded-md px-3 py-1.5 text-xs font-semibold ${
              activeTab === 'locations'
                ? 'bg-sky-800 text-white'
                : 'bg-slate-100 text-slate-700 hover:bg-slate-200'
            }`}
          >
            Locaties ({locations.length})
          </button>
          <button
            type="button"
            role="tab"
            aria-selected={activeTab === 'fysico'}
            onClick={() => switchTab('fysico')}
            className={`rounded-md px-3 py-1.5 text-xs font-semibold ${
              activeTab === 'fysico'
                ? 'bg-sky-800 text-white'
                : 'bg-slate-100 text-slate-700 hover:bg-slate-200'
            }`}
          >
            Fysico-Chemie ({fysico.length})
          </button>
          <button
            type="button"
            role="tab"
            aria-selected={activeTab === 'bio'}
            onClick={() => switchTab('bio')}
            className={`rounded-md px-3 py-1.5 text-xs font-semibold ${
              activeTab === 'bio'
                ? 'bg-sky-800 text-white'
                : 'bg-slate-100 text-slate-700 hover:bg-slate-200'
            }`}
          >
            Biologie MMIF ({bio.length})
          </button>
        </div>

        {activeRowsCount > PREVIEW_LIMIT && (
          <button
            type="button"
            onClick={() => setShowAllRows((prev) => !prev)}
            className="text-xs font-semibold text-sky-700 hover:underline"
          >
            {showAllRows
              ? `Toon eerste ${PREVIEW_LIMIT} rijen`
              : `Toon alle ${activeRowsCount} rijen`}
          </button>
        )}
      </div>

      <div className="overflow-x-auto rounded-md border border-slate-200">
        {activeTab === 'locations' && (
          <table className="min-w-full divide-y divide-slate-200 text-left text-xs">
            <thead className="bg-slate-100 font-semibold text-slate-700">
              <tr>
                <th className="px-3 py-2">Code</th>
                <th className="px-3 py-2">Waterloop</th>
                <th className="px-3 py-2">Type</th>
                <th className="px-3 py-2">GPS (Lat / Lon)</th>
                <th className="px-3 py-2">Opmerking</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100 bg-white">
              {(showAllRows ? locations : locations.slice(0, PREVIEW_LIMIT)).map((loc, idx) => (
                <tr key={`${loc.code ?? 'loc'}-${idx}`}>
                  <td className="px-3 py-1.5 font-mono font-semibold text-slate-900">{loc.code || '-'}</td>
                  <td className="px-3 py-1.5">{loc.waterBodyName || loc.name || '-'}</td>
                  <td className="px-3 py-1.5">{loc.waterType || '-'}</td>
                  <td className="px-3 py-1.5 font-mono">
                    {loc.gpsLat ?? loc.xCoord ?? '-'} / {loc.gpsLon ?? loc.yCoord ?? '-'}
                  </td>
                  <td className="px-3 py-1.5 text-slate-600">{loc.comment || loc.description || '-'}</td>
                </tr>
              ))}
            </tbody>
          </table>
        )}

        {activeTab === 'fysico' && (
          <table className="min-w-full divide-y divide-slate-200 text-left text-xs">
            <thead className="bg-slate-100 font-semibold text-slate-700">
              <tr>
                <th className="px-3 py-2">Locatie</th>
                <th className="px-3 py-2">Datum &amp; tijd</th>
                <th className="px-3 py-2">Parameter</th>
                <th className="px-3 py-2">Waarde</th>
                <th className="px-3 py-2">Filterstatus</th>
                <th className="px-3 py-2">Instantie</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100 bg-white">
              {(showAllRows ? fysico : fysico.slice(0, PREVIEW_LIMIT)).map((m, idx) => (
                <tr key={`${m.locationCode ?? 'fc'}-${idx}`}>
                  <td className="px-3 py-1.5 font-mono font-semibold text-slate-900">{m.locationCode || '-'}</td>
                  <td className="px-3 py-1.5">{m.dateTime || m.sampleDate || '-'}</td>
                  <td className="px-3 py-1.5 font-mono">{m.parameterCode || m.parameter || '-'}</td>
                  <td className="px-3 py-1.5 font-semibold">{m.rawTextValue ?? m.value ?? '-'}</td>
                  <td className="px-3 py-1.5">{m.filterStatus || '-'}</td>
                  <td className="px-3 py-1.5">{m.measureInstance || '-'}</td>
                </tr>
              ))}
            </tbody>
          </table>
        )}

        {activeTab === 'bio' && (
          <table className="min-w-full divide-y divide-slate-200 text-left text-xs">
            <thead className="bg-slate-100 font-semibold text-slate-700">
              <tr>
                <th className="px-3 py-2">Locatie</th>
                <th className="px-3 py-2">Taxon</th>
                <th className="px-3 py-2">Aantal</th>
                <th className="px-3 py-2">MMIF-score</th>
                <th className="px-3 py-2">Methode</th>
                <th className="px-3 py-2">Opmerking</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100 bg-white">
              {(showAllRows ? bio : bio.slice(0, PREVIEW_LIMIT)).map((b, idx) => (
                <tr key={`${b.locationCode ?? 'bio'}-${idx}`}>
                  <td className="px-3 py-1.5 font-mono font-semibold text-slate-900">{b.locationCode || '-'}</td>
                  <td className="px-3 py-1.5">
                    {b.taxonName || b.taxonOrIndex || '-'}{' '}
                    {b.taxonCode && <span className="font-mono text-slate-500">({b.taxonCode})</span>}
                  </td>
                  <td className="px-3 py-1.5">{b.organismCount ?? '-'}</td>
                  <td className="px-3 py-1.5 font-semibold text-emerald-800">{b.finalMmifScore ?? b.value ?? '-'}</td>
                  <td className="px-3 py-1.5">{b.samplingMethod || '-'}</td>
                  <td className="px-3 py-1.5 text-slate-600">{b.comment || '-'}</td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>
    </div>
  );
}