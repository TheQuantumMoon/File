import { useCallback, useEffect, useState, type ReactNode } from "react";
import axios from "axios";
import type { RoomConfigDto } from "../types/RoomConfigModel";
import { RoomConfigContext } from "./RoomConfigContext";

export const RoomConfigProvider = ({ children }: { children: ReactNode }) => {
  const [roomConfig, setRoomConfig] = useState<RoomConfigDto | null>(null);
  const [isLoading, setIsLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);

  const fetchRoomConfig = useCallback(async () => {
    const roomCode = localStorage.getItem("roomCode");
    if (!roomCode) {
      setIsLoading(false);
      return;
    }

    setIsLoading(true);
    setError(null);

    try {
      const response = await axios.get<RoomConfigDto>(
        `${import.meta.env.VITE_API_BASE_URL}/api/game/${roomCode}/config`,
      );
      setRoomConfig(response.data);
    } catch (err) {
      console.error("Fout bij ophalen van room-configuratie:", err);
      setError("Kon de spelconfiguratie niet ophalen.");
    } finally {
      setIsLoading(false);
    }
  }, []);

  useEffect(() => {
    void fetchRoomConfig();
  }, [fetchRoomConfig]);

  return (
    <RoomConfigContext.Provider
      value={{ roomConfig, isLoading, error, fetchRoomConfig }}
    >
      {children}
    </RoomConfigContext.Provider>
  );
};
