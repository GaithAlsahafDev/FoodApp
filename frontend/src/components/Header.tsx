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
    <header className="bg-[#D6EAF8] shadow-md fixed top-0 left-0 right-0 z-50">
      <div className="max-w-7xl mx-auto flex items-center justify-between px-6 py-4">
        <div className="flex items-center gap-6">
          <Link to="/" className="text-lg hover:underline">
            Home
          </Link>
          {role === "Admin" && (
            <Link to="/admin" className="text-lg hover:underline">
              Admin Panel
            </Link>
          )}
        </div>

        <div className="flex justify-center flex-1">
          <img
            src="/FoodApp.png"
            alt="FoodApp Logo"
            className="h-10 transform scale-150 object-contain"
          />

        </div>

        <div className="flex items-center gap-4">
          {isAuthenticated ? (
            <>
              <span className="font-semibold">{userName}</span>
              <button onClick={handleLogout} className="text-lg hover:underline">
                Logout
              </button>
            </>
          ) : (
            <button onClick={handleLogin} className="text-lg hover:underline">
              Login
            </button>
          )}

          <div className="relative">
            <button
              onClick={handleCartClick}
              className="flex items-center space-x-2 bg-blue-600 px-4 py-2 rounded text-white hover:bg-blue-700"
            >
              <span>Cart</span>
              <span>| €{totalPrice}</span>
            </button>

            {isDropdownOpen && items.length > 0 && (
              <div className="absolute right-0 mt-2 z-10">
                <CartDropdown onClose={() => setIsDropdownOpen(false)} />
              </div>
            )}
          </div>
        </div>
      </div>
    </header>
  );
};

export default Header;
