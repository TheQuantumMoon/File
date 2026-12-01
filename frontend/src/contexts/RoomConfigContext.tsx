import { createContext } from "react";
import type { RoomConfigDto } from "../types/RoomConfigModel";

export interface RoomConfigContextType {
  roomConfig: RoomConfigDto | null;
  isLoading: boolean;
  error: string | null;
  fetchRoomConfig: () => Promise<void>;
}

export const RoomConfigContext = createContext<RoomConfigContextType | undefined>(
  undefined,
);
