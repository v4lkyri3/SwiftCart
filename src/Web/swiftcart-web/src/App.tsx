import { Link,Routes,Route, useNavigate } from 'react-router-dom'
import './App.css'
import LoginPage from './pages/LoginPage'
import RegisterPage from './pages/RegisterPage'
import MePage from './pages/MePage'
import ProtectedRoute from './auth/ProtectedRoute'
import { UseAuth } from './auth/AuthContext'

function App() {
    const {token ,logout} = UseAuth();
    const navigate = useNavigate();

    function handleLogout(){
      logout();
      navigate('/login');
    }

    return (
      <div>
        <nav>
          {token ? (
            <>
              <Link to="/me">Me</Link> |{' '}
              <button onClick={handleLogout}>Logout</button>
            </>
          ) : (
            <>
              <Link to="/login">Login</Link> |{' '}
              <Link to="/register">Register</Link> |{' '}
            </>
          )}
        </nav>

        <Routes>
          <Route path="/login" element={<LoginPage/>} />
          <Route path="/register" element={<RegisterPage/>} />
          <Route path="/me" element={
            <ProtectedRoute>
              <MePage/>
            </ProtectedRoute>} />
        </Routes>
      </div>
    );
}

export default App
