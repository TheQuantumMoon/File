const API_BASE_URL: string =
  import.meta.env.VITE_API_BASE_URL ?? "https://localhost:7019/api";

export const TOKEN_STORAGE_KEY = "hwt_token";
export const USER_STORAGE_KEY = "hwt_user";

export class ApiError extends Error {
  public readonly status: number;

  constructor(status: number, message: string) {
    super(message);
    this.name = "ApiError";
    this.status = status;
  }
}

export const getStoredToken = (): string | null => {
  return localStorage.getItem(TOKEN_STORAGE_KEY);
};

export const apiRequest = async <T>(
  endpoint: string,
  options: RequestInit = {}
): Promise<T> => {
  const token = getStoredToken();
  const headers = new Headers(options.headers);

  if (!headers.has("Content-Type") && options.body) {
    headers.set("Content-Type", "application/json");
  }

  if (token) {
    headers.set("Authorization", `Bearer ${token}`);
  }

  const response = await fetch(`${API_BASE_URL}${endpoint}`, {
    ...options,
    headers,
  });

  if (response.status === 401) {
    throw new ApiError(401, "Niet geauthenticeerd of ongeldige inloggegevens.");
  }

  if (response.status === 403) {
    throw new ApiError(
      403,
      "Je beschikt niet over de vereiste rechten voor deze actie."
    );
  }

  if (!response.ok) {
    throw new ApiError(
      response.status,
      `Serverfout bij aanroep van ${endpoint} (HTTP ${response.status}).`
    );
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return (await response.json()) as T;
};