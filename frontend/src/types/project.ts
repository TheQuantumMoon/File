export type ProjectPhase = 'WERKVERSIE' | 'FINAAL';

export interface HwtProject {
  id: string;
  title: string;
  description: string;
  sharepointUrl?: string;
  phase: ProjectPhase;
  ckanPublished: boolean;
  uploadedAt: string;
  fileName?: string;
  projectCode?: string;
  typeAnalysis?: string;
  locationsCount?: number;
  measurementsCount?: number;
  importData?: ImportTemplateResponseDto;
}

export interface ImportMetadataDto {
  projectCode: string;
  title: string;
  typeAnalysis: string;
  sharepointUrl?: string | null;
  isHistoric: boolean;
  versionNumber: number;
  status: string;
  templateType: string;
  sourceFileName: string;
  uploadedBy: string;
}

export interface ImportLocationDto {
  code?: string;
  waterBodyName?: string;
  name?: string;
  waterType?: string;
  gpsLat?: number | string | null;
  gpsLon?: number | string | null;
  xCoord?: number | null;
  yCoord?: number | null;
  comment?: string | null;
  description?: string | null;
}

export interface FysicoChemMeasurementDto {
  locationCode?: string;
  dateTime?: string;
  sampleDate?: string;
  filterStatus?: string;
  measureInstance?: string;
  parameterCode?: string;
  parameter?: string;
  value?: number | string | null;
  rawTextValue?: string | null;
  unit?: string | null;
}

export interface BioMeasurementDto {
  locationCode?: string;
  dateTime?: string;
  sampleDate?: string;
  samplingMethod?: string;
  taxonCode?: string;
  taxonName?: string;
  taxonOrIndex?: string;
  organismCount?: number | string | null;
  finalMmifScore?: number | string | null;
  value?: number | null;
  comment?: string | null;
}

export interface ImportTemplateResponseDto {
  metaData: ImportMetadataDto;
  locations: ImportLocationDto[];
  fysicoChemMeasurements: FysicoChemMeasurementDto[];
  bioMeasurements: BioMeasurementDto[];
}