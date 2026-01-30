import { Outlet } from "react-router-dom";
import Header from "../components/Header";

const RootLayout = () => {
  return (
    <>
      <Header />
      <main className="pt-24 min-h-screen bg-[#bec9d3]">
        <Outlet />
      </main>
    </>
  );
};

export default RootLayout;
