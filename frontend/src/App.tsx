import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import { LoginCheck } from './components/LoginCheck';
import { MainLayout } from './components/MainLayout';
import { ProtectedRoute } from './components/ProtectedRoute';
import { ImportPage } from './pages/ImportPage';
import { ProjectsPage } from './pages/ProjectsPage';
import UserDashboard from './pages/UserDashboard';

export function AppRoutes() {
  return (
    <Routes>
      <Route
        element={
          <ProtectedRoute>
            <MainLayout />
          </ProtectedRoute>
        }
      >
        <Route path="/" element={<ProjectsPage />} />
        <Route path="/projects" element={<ProjectsPage />} />
        <Route
          path="/import"
          element={
            <ProtectedRoute allowedRoles={['Admin', 'Onderzoeker']}>
              <ImportPage />
            </ProtectedRoute>
          }
        />
        <Route
          path="/userdashboard"
          element={
            <ProtectedRoute allowedRoles={['Admin']}>
              <UserDashboard />
            </ProtectedRoute>
          }
        />
      </Route>

      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  );
}

export function App() {
  return (
    <LoginCheck>
      <BrowserRouter>
        <AppRoutes />
      </BrowserRouter>
    </LoginCheck>
  );
}

export default App;