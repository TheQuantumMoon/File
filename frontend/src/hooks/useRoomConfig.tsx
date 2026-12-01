import { useContext } from "react";
import { RoomConfigContext } from "../contexts/RoomConfigContext";

export const useRoomConfig = () => {
  const context = useContext(RoomConfigContext);

  if (context === undefined) {
    throw new Error(
      "useRoomConfig moet binnen een RoomConfigProvider gebruikt worden",
    );
  }

  return context;
};
