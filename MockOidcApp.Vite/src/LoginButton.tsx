import './App.css'
import { AuthenticatedTemplate, UnauthenticatedTemplate, useMsal } from '@azure/msal-react';
import { getLoginRequest } from './authConfig';

function LoginButton() {
  const { instance } = useMsal();

  const handleLogin = async () => {
      instance
          .loginRedirect({
              ...(await getLoginRequest()),
          })
          .catch((error) => console.log(error));
  };
  const account = instance.getActiveAccount();
  const handleLogout = () => {
    instance.logoutRedirect({ idTokenHint: account?.idToken });
  };


  return (
    <>
      <AuthenticatedTemplate>
        <p data-testid="welcome-message">Hello {account?.name}</p>
        <button data-testid="auth-button" onClick={handleLogout}>Logout</button>
      </AuthenticatedTemplate>
      <UnauthenticatedTemplate>
        <button data-testid="auth-button" onClick={handleLogin}>Login</button>
      </UnauthenticatedTemplate>
    </>
  );
}

export default LoginButton
