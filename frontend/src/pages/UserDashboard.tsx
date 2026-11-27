import { useState } from 'react';
import { useAuth } from 'react-oidc-context';
import DashboardMessageges from '../components/UserDashboardComponents/DashboardMessageges';
import UserCreator from '../components/UserDashboardComponents/UserCreator';
import { UserViewer } from '../components/UserDashboardComponents/UserViewer';




export default function UserDashboard() {
  const auth = useAuth();
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);


  



  if (!auth.isAuthenticated) {
    return (
      <div className="space-y-6">
        <section className="rounded-lg border border-slate-200 bg-white p-6 shadow-sm">
          <h1 className="text-lg font-bold text-slate-900">Gebruikers beheren</h1>
          <p className="mt-1 text-sm text-slate-600">
            Meld je aan om gebruikers te beheren.
          </p>
          <button
            type="button"
            onClick={() => void auth.signinRedirect()}
            className="mt-4 inline-flex items-center justify-center rounded-md bg-sky-800 px-4 py-2 text-sm font-semibold text-white shadow-sm hover:bg-sky-900"
          >
            Aanmelden
          </button>
        </section>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      <DashboardMessageges 
      successMessage={successMessage} 
      errorMessage={errorMessage} />

     <UserCreator 
     setErrorMessage={setErrorMessage} 
     setSuccessMessage={setSuccessMessage}/>
     <UserViewer setErrorMessage={setErrorMessage} 
     setSuccessMessage={setSuccessMessage}/>
    </div>
  );
}

