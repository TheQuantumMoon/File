import axios from 'axios';
import { useEffect, useState } from 'react';
import { useAuth } from 'react-oidc-context';

const ID_SERVER_BASE_URL = import.meta.env.VITE_ID_SERVER_BASE_URL ?? 'https://localhost:5001';
const API_BASE_URL = `${ID_SERVER_BASE_URL}/api/users`;

type User = {
  id: string;
  userName: string;
  email: string;
  roles: string[];
};

interface Props {
  setErrorMessage: (message: string | null) => void;
  setSuccessMessage: (message: string | null) => void;
}

export function UserViewer({ setErrorMessage, setSuccessMessage }: Props) {
  const auth = useAuth();
  const accessToken = auth.user?.access_token;

  const [users, setUsers] = useState<User[]>([]);
  const [nameFilter, setNameFilter] = useState('');
  const [emailFilter, setEmailFilter] = useState('');
  const [roleFilter, setRoleFilter] = useState('');

  useEffect(() => {
    if (!accessToken) return;

    async function loadUsers() {
      setErrorMessage(null);

      try {
        const response = await axios.get<User[]>(API_BASE_URL, {
          headers: { Authorization: `Bearer ${accessToken}` },
          params: {
            name: nameFilter || undefined,
            email: emailFilter || undefined,
            role: roleFilter || undefined,
          },
        });

        setUsers(response.data);
      } catch (error) {
        setErrorMessage(
          axios.isAxiosError(error)
            ? error.response?.data?.title ?? 'Gebruikers ophalen is mislukt.'
            : 'Gebruikers ophalen is mislukt.',
        );
      }
    }

    void loadUsers();
  }, [accessToken, nameFilter, emailFilter, roleFilter, setErrorMessage]);

async function handleDeleteUser(user: User) {
  if (!window.confirm(`Wil je gebruiker ${user.userName} verwijderen?`)) {
    return;
  }

  if (!accessToken) {
    setErrorMessage('Je bent niet aangemeld of er ontbreekt een toegangstoken.');
    return;
  }

  setErrorMessage(null);
  setSuccessMessage(null);

  try {
    await axios.delete(API_BASE_URL, {
      params: { email: user.email },
      headers: { Authorization: `Bearer ${accessToken}` },
    });

    setUsers((currentUsers) =>
      currentUsers.filter((item) => item.email !== user.email),
    );
    setSuccessMessage(`Gebruiker ${user.userName} is verwijderd.`);
  } catch (error) {
    setErrorMessage(
      axios.isAxiosError(error)
        ? error.response?.data?.title ??
          error.response?.data?.message ??
          'De gebruiker kon niet worden verwijderd.'
        : 'De gebruiker kon niet worden verwijderd.',
    );
  }
}

  return (
    <section className="rounded-lg border border-slate-200 bg-white p-6 shadow-sm">
      <div className="flex flex-col justify-between gap-4 sm:flex-row sm:items-center">
        <div>
          <h2 className="text-base font-bold text-slate-900">Gebruikers</h2>
          <p className="mt-1 text-sm text-slate-600">
            Zoek gebruikers op naam, e-mailadres of rol.
          </p>
        </div>
      </div>

      <div className="mt-4 grid gap-3 sm:grid-cols-3">
        <input
          value={nameFilter}
          onChange={(event) => setNameFilter(event.target.value)}
          placeholder="Filter op naam"
          aria-label="Filter op naam"
          className="rounded-md border border-slate-300 px-3 py-2 text-sm shadow-sm outline-none focus:border-sky-700 focus:ring-2 focus:ring-sky-100"
        />

        <input
          value={emailFilter}
          onChange={(event) => setEmailFilter(event.target.value)}
          placeholder="Filter op e-mail"
          aria-label="Filter op e-mail"
          className="rounded-md border border-slate-300 px-3 py-2 text-sm shadow-sm outline-none focus:border-sky-700 focus:ring-2 focus:ring-sky-100"
        />

        <select
          value={roleFilter}
          onChange={(event) => setRoleFilter(event.target.value)}
          aria-label="Filter op rol"
          className="rounded-md border border-slate-300 bg-white px-3 py-2 text-sm shadow-sm outline-none focus:border-sky-700 focus:ring-2 focus:ring-sky-100"
        >
          <option value="">Alle rollen</option>
          <option value="Admin">Admin</option>
          <option value="Student">Student</option>
          <option value="Onderzoeker">Onderzoeker</option>
        </select>
      </div>

      {users.length === 0 ? (
        <div className="mt-4 rounded-md border border-dashed border-slate-300 bg-slate-50 p-6 text-center">
          <p className="text-sm font-medium text-slate-700">Geen gebruikers gevonden.</p>
          <p className="mt-1 text-xs text-slate-500">
            Pas de filters aan of controleer of de API bereikbaar is.
          </p>
        </div>
      ) : (
        <ul className="mt-4 divide-y divide-slate-200">
          {users.map((user) => (
            <li
              key={user.id}
              className="flex flex-col justify-between gap-3 py-3 sm:flex-row sm:items-center"
            >
              <div className="min-w-0">
                <p className="truncate text-sm font-semibold text-slate-900">
                  {user.userName}
                </p>
                <p className="truncate text-xs text-slate-500">{user.email}</p>
                <p className="mt-1 text-xs text-slate-500">
                  Rollen: {user.roles?.join(', ') || 'Geen'}
                </p>
              </div>

              <button
                type="button"
                onClick={() => void handleDeleteUser(user)}
                className="inline-flex items-center justify-center rounded-md border border-red-200 bg-white px-3 py-2 text-sm font-semibold text-red-700 shadow-sm hover:bg-red-50"
              >
                Verwijderen
              </button>
            </li>
          ))}
        </ul>
      )}
    </section>
  );
}