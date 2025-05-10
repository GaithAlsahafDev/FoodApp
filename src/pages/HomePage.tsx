// src/pages/HomePage.tsx

import FoodList from "../components/FoodList";

const HomePage = () => {
  return (
    <div className="p-8">
      <h1 className="text-3xl font-bold mb-8 text-center">Welcome to Our Restaurant</h1>
      <FoodList />
    </div>
  );
};

export default HomePage;
