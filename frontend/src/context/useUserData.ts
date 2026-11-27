import { useAuth } from 'react-oidc-context';

const useUserData = () => {
  const { user, isAuthenticated } = useAuth();
  if (!isAuthenticated || !user?.profile) {
    return {};
  }

  const rawRole = user.profile.role;
  const role = Array.isArray(rawRole) ? rawRole[0] : rawRole;

  return {
    role: typeof role === 'string' ? role : undefined,
    email: typeof user.profile.email === 'string' ? user.profile.email : undefined,
  };
};

export default useUserData;