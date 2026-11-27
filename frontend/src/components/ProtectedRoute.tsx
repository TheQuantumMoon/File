import type { ReactNode } from 'react';
import useUserData from '../context/useUserData';

interface ProtectedRouteProps {
  children: ReactNode;
  allowedRoles?: string[];
}

export function ProtectedRoute({ children, allowedRoles }: ProtectedRouteProps) {
  const {role} = useUserData()


  if (allowedRoles &&role&& !allowedRoles.includes(role)) {
    return (
      <div
        role="alert"
        className="mx-auto mt-12 max-w-lg rounded-lg border border-red-200 bg-red-50 p-6 text-red-900 shadow-sm"
      >
        <h2 className="text-lg font-semibold">Geen toegang</h2>
        <p className="mt-2 text-sm">
          Je bent aangemeld als <strong>{role}</strong>, maar hebt onvoldoende rechten om deze pagina te bekijken.
        </p>
      </div>
    );
  }

  return <>{children}</>;
}