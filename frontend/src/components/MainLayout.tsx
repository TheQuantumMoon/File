import { NavLink, Outlet } from 'react-router-dom';
import { useAuth } from 'react-oidc-context';
import useUserData from '../context/useUserData';

const ROLE_BADGE_STYLES: Record<string, string> = {
  'Admin': 'bg-purple-100 text-purple-800 border-purple-200',
  'Onderzoeker': 'bg-sky-100 text-sky-800 border-sky-200',
  'Student': 'bg-slate-100 text-slate-700 border-slate-200',
};

function getNavLinkClass({ isActive }: { isActive: boolean }) {
  return isActive
    ? 'border-b-2 border-sky-800 pb-1 text-sm font-semibold text-sky-900'
    : 'border-b-2 border-transparent pb-1 text-sm font-medium text-slate-600 hover:text-slate-900';
}

export function MainLayout() {
  const {role,email} = useUserData()
  const { user, signoutRedirect } = useAuth();

  function handleLogout() {
    void signoutRedirect();
  }

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <header className="border-b border-slate-200 bg-white">
        <div className="mx-auto flex max-w-6xl flex-wrap items-center justify-between gap-4 px-4 py-3">
          <div className="flex flex-wrap items-center gap-6">
            <span className="text-base font-bold tracking-tight text-sky-900">
              HWT Data Platform
            </span>

            <nav aria-label="Hoofdnavigatie" className="flex items-center gap-5">
              <NavLink to="/" end className={getNavLinkClass}>
                Projecten
              </NavLink>

              {(role === 'Admin' || role === 'Onderzoeker') && (
                <NavLink to="/import" className={getNavLinkClass}>
                  Data importeren
                </NavLink>
              )}
               {(role === 'Admin') && (
                <NavLink to="/userdashboard" className={getNavLinkClass}>
                  User Dashboard
                </NavLink>
              )}
            </nav>
          </div>

          {user &&role&& (
            <div className="flex flex-wrap items-center gap-3">
              <span className="text-sm text-slate-600">{email}</span>
              <span
                data-testid="active-role-badge"
                className={`rounded-full border px-2.5 py-0.5 text-xs font-semibold ${ROLE_BADGE_STYLES[role]}`}
              >
                {role}
              </span>
              <button
                type="button"
                onClick={handleLogout}
                className="rounded-md border border-slate-300 bg-white px-3 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-100 focus:outline-none focus:ring-2 focus:ring-sky-600/20"
              >
                Uitloggen
              </button>
            </div>
          )}
        </div>
      </header>

      <main className="mx-auto max-w-6xl px-4 py-6">
        <Outlet />
      </main>
    </div>
  );
}