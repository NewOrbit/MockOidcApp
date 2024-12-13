import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import './App.css'
import { getProfile, getLogin, getLogout } from './api'

function LoginButton() {
  const profile = useQuery({ queryKey: ['profile'], queryFn: getProfile });
  const queryClient = useQueryClient();
  const loginMutation = useMutation({
    mutationFn: getLogin,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['profile'] })
    },
  });
  const logoutMutation = useMutation({
    mutationFn: getLogout,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['profile'] })
    },
  });

  if (profile.data?.isAuthenticated) {
    return <p>Hello {profile.data.name} - <button onClick={() => {
      logoutMutation.mutate();
    }}>Logout</button></p>;
  }

  return (
    <button
        onClick={() => {
          loginMutation.mutate();
        }}
      >
        Login
      </button>
  );
}

export default LoginButton
