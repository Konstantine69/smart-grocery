import { Link } from 'react-router-dom';

const Header = ({ user }) => {
  return (
    <nav className="navbar">
      <div className="logo">SmartGrocery</div>
      <div className="nav-links">
        <Link to="/">Catalog</Link>
        <Link to="/cart">Cart</Link>
        {user?.role === 'admin' && <Link to="/admin">Admin Panel</Link>}
        {user ? (
          <span className="user-info">Hi, {user.firstName}! <button>Logout</button></span>
        ) : (
          <Link to="/login" className="login-btn">Login</Link>
        )}
      </div>
    </nav>
  );
};

export default Header;