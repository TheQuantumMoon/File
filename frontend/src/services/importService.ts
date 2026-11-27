const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? 'https://localhost:7019/api';
const BACKEND_ORIGIN = API_BASE_URL.replace(/\/api\/?$/, '');
const TOKEN_STORAGE_KEY = 'hwt_token';

export type TemplateType = 'physicochemical' | 'biological';

const TEMPLATE_CONFIG: Record<
  TemplateType,
  { endpoint: string; fallbackFilename: string }
> = {
  physicochemical: {
    endpoint: '/import-template',
    fallbackFilename: 'import-template.xlsx',
  },
  biological: {
    endpoint: '/import-template',
    fallbackFilename: 'import-template.xlsx',
  },
};

export function getOidcAccessToken(explicitToken?: string): string | undefined {
  if (explicitToken) return explicitToken;
  for (let i = 0; i < sessionStorage.length; i++) {
    const key = sessionStorage.key(i);
    if (key?.startsWith('oidc.user:')) {
      try {
        const parsed = JSON.parse(sessionStorage.getItem(key) ?? '{}') as { access_token?: string };
        if (parsed.access_token) return parsed.access_token;
      } catch {
        // Negeer ongeldige sessie-entry
      }
    }
  }
  return localStorage.getItem(TOKEN_STORAGE_KEY) ?? undefined;
}

export async function downloadExcelTemplate(type: TemplateType, accessToken?: string): Promise<void> {
  const token = getOidcAccessToken(accessToken);
  const { endpoint, fallbackFilename } = TEMPLATE_CONFIG[type];

  const response = await fetch(`${BACKEND_ORIGIN}${endpoint}`, {
    method: 'GET',
    headers: token ? { Authorization: `Bearer ${token}` } : {},
  });

  if (!response.ok) {
    throw new Error(
      `Kon het Excel-sjabloon niet downloaden (status ${response.status}). Controleer of de backend actief is.`,
    );
  }

  const blob = await response.blob();
  const downloadUrl = window.URL.createObjectURL(blob);

  const link = document.createElement('a');
  link.href = downloadUrl;
  link.download = fallbackFilename;
  document.body.appendChild(link);
  link.click();
  link.remove();

  window.URL.revokeObjectURL(downloadUrl);
}