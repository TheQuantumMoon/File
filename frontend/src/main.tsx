import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import './index.css'
import App from './App.tsx'
import { AuthProvider } from 'react-oidc-context';
import type { UserManagerSettings } from 'oidc-client-ts';


const settings: UserManagerSettings = {
  authority: "https://localhost:5001",
  client_id: "webapp-client",
  client_secret: "webapp-secret",
  redirect_uri: "http://localhost:5173/",
  post_logout_redirect_uri:"http://localhost:5173/",
  response_type: "code",
  scope: "openid profile roles HWT.Scope.API",
  monitorSession: true,
  loadUserInfo: true,
};

const onSigninCallback = (): void => {
  window.history.replaceState({}, document.title, window.location.pathname);
};

createRoot(document.getElementById("root")!).render(
  <StrictMode>
    <AuthProvider {...settings} onSigninCallback={onSigninCallback}>
      <App />
    </AuthProvider>
  </StrictMode>
);