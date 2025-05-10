import { Link } from "react-router-dom";
import { useState } from "react";
import { useCart } from "../contexts/CartContext";
import { useAuth } from "../contexts/AuthContext";
import userManager from "../auth/auth-service";
import CartDropdown from "./CartDropdown";

const Header = () => {
  const { userName, role, isAuthenticated } = useAuth();
  const { getTotalPrice, getTotalQuantity, items } = useCart();
  const [isDropdownOpen, setIsDropdownOpen] = useState(false);

  const totalPrice = getTotalPrice().toFixed(2);
  const totalQuantity = getTotalQuantity();

  const handleCartClick = () => {
    if (totalQuantity > 0) {
      setIsDropdownOpen((prev) => !prev);
    }
  };

  const handleLogin = () => userManager.signinRedirect();
  const handleLogout = () => userManager.signoutRedirect();

  return (
    <header className="bg-blue-600 text-white py-4 relative">
      <div className="container mx-auto flex items-center justify-between px-4">
        {/* Left: Links */}
        <div className="flex items-center space-x-6">
          <Link to="/" className="hover:underline text-lg">
            Home
          </Link>
          {role === "Admin" && (
            <Link to="/admin" className="hover:underline text-lg">
              Admin Panel
            </Link>
          )}
        </div>

        {/* Center: Title */}
        <div className="text-2xl font-bold text-center flex-1">MovieBooking</div>

        {/* Right: Login/Logout + Cart */}
        <div className="flex items-center space-x-4">
          {isAuthenticated ? (
            <>
              <span className="text-lg font-semibold">{userName}</span>
              <button onClick={handleLogout} className="hover:underline text-lg">
                Logout
              </button>
            </>
          ) : (
            <button onClick={handleLogin} className="hover:underline text-lg">
              Login
            </button>
          )}

          {/* Cart */}
          <div className="relative">
            <button
              onClick={handleCartClick}
              className="flex items-center space-x-2 bg-blue-500 px-4 py-2 rounded hover:bg-blue-700"
            >
              <span>Cart</span>
              <span>| €{totalPrice}</span>
            </button>

            {isDropdownOpen && items.length > 0 && (
              <div className="absolute right-0 mt-2 z-10">
                <CartDropdown />
              </div>
            )}
          </div>
        </div>
      </div>
    </header>
  );
};

export default Header;
