import axios from "axios";
import type { RoomConfigDto } from "../types/RoomConfigModel";

interface ValidationProblemPayload {
  title?: string;
  message?: string;
  errors?: Record<string, string[]>;
}

export class RoomConfigApiError extends Error {
  public readonly status?: number;
  public readonly fieldErrors: Record<string, string[]>;

  constructor(
    message: string,
    status?: number,
    fieldErrors: Record<string, string[]> = {},
  ) {
    super(message);
    this.name = "RoomConfigApiError";
    this.status = status;
    this.fieldErrors = fieldErrors;
  }
}

const getBaseUrl = (): string => import.meta.env.VITE_API_BASE_URL ?? "";

function toRoomConfigApiError(err: unknown, fallbackMessage: string): RoomConfigApiError {
  if (axios.isAxiosError<ValidationProblemPayload>(err)) {
    const status = err.response?.status;
    const data = err.response?.data;
    const fieldErrors = data?.errors ?? {};
    const message =
      data?.message ??
      data?.title ??
      (status === 409
        ? "De spelconfiguratie is vergrendeld omdat het spel al gestart is."
        : fallbackMessage);
    return new RoomConfigApiError(message, status, fieldErrors);
  }
  return new RoomConfigApiError(fallbackMessage);
}

export async function getRoomConfig(roomCode: string): Promise<RoomConfigDto> {
  try {
    const response = await axios.get<RoomConfigDto>(
      `${getBaseUrl()}/api/game/${encodeURIComponent(roomCode)}/config`,
    );
    return response.data;
  } catch (err) {
    throw toRoomConfigApiError(err, "Kon de spelconfiguratie niet ophalen.");
  }
}

export async function updateRoomConfig(
  roomCode: string,
  config: RoomConfigDto,
): Promise<RoomConfigDto> {
  try {
    const response = await axios.put<RoomConfigDto>(
      `${getBaseUrl()}/api/game/${encodeURIComponent(roomCode)}/config`,
      config,
    );
    return response.data;
  } catch (err) {
    throw toRoomConfigApiError(err, "Kon de spelconfiguratie niet opslaan.");
  }
}

export async function resetRoomConfig(roomCode: string): Promise<RoomConfigDto> {
  try {
    const response = await axios.post<RoomConfigDto>(
      `${getBaseUrl()}/api/game/${encodeURIComponent(roomCode)}/config/reset`,
    );
    return response.data;
  } catch (err) {
    throw toRoomConfigApiError(err, "Kon de standaardwaarden niet herstellen.");
  }
}

export function scaleAllWages(config: RoomConfigDto, factor: number): RoomConfigDto {
  if (!Number.isFinite(factor) || factor <= 0) {
    return config;
  }

  const scale = (amount: number): number => Math.max(0, Math.round(amount * factor));

  return {
    ...config,
    characters: config.characters.map((character) => ({
      ...character,
      jobs: character.jobs.map((job) => ({
        ...job,
        brutStart: scale(job.brutStart),
        netStart: scale(job.netStart),
        brutGrowth: scale(job.brutGrowth),
        netGrowth: scale(job.netGrowth),
        pension: scale(job.pension),
      })),
    })),
  };
}
