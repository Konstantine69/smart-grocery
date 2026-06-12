import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import './Header.css';

const Header = ({ user }) => {
  const { logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/');
  };

  return (
    <nav className="navbar">
      <div className="navbar-container">
        <Link to="/" className="logo">
          🛒 SmartGrocery
        </Link>
        
        <div className="nav-links">
          {user?.role === 'Admin' && (
            <Link to="/admin" className="nav-link admin-link">⚙️ Admin Panel</Link>
          )}
          <Link to="/" className="nav-link">Catalog</Link>
          {user && <Link to="/cart" className="nav-link">🛒 Cart</Link>}
        </div>

        <div className="nav-auth">
          {user ? (
            <div className="user-menu">
              <span className="user-info">
                👤 {user.firstName}
              </span>
              <button onClick={handleLogout} className="logout-btn">
                Logout
              </button>
            </div>
          ) : (
            <div className="auth-links">
              <Link to="/login" className="login-btn">Login</Link>
              <Link to="/register" className="register-btn">Register</Link>
            </div>
          )}
        </div>
      </div>
    </nav>
  );
};

export default Header;