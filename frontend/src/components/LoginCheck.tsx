import { useAuth } from 'react-oidc-context';
import { type PropsWithChildren } from 'react';




export function LoginCheck({children}:PropsWithChildren) {
  const { isAuthenticated, signinRedirect } = useAuth();
  

 
  if (!isAuthenticated){

  return (
    <div className="flex min-h-screen items-center justify-center bg-slate-50 px-4">
      <div className="w-full max-w-md rounded-lg border border-slate-200 bg-white p-8 shadow-sm">
        <h1 className="text-xl font-bold text-slate-900">HWT Data Platform</h1>
       

      
             

          <button
           onClick={()=>signinRedirect()}
            className="w-full rounded-md bg-sky-800 px-4 py-2 text-sm font-semibold text-white shadow-sm hover:bg-sky-900 focus:outline-none focus:ring-2 focus:ring-sky-600/20 disabled:cursor-not-allowed disabled:opacity-50"
          >
            Inloggen
          </button>
       
      </div>
    </div>
  )}
  else{
    return children
  }
}