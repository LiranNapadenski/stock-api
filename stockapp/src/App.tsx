import './App.css';
import { Outlet } from 'react-router';
import NavBar from './Components/NavBar/NavBar';

function App() {

  return (
  <div className="container mt-5 pt-5">
    <NavBar/>
    <Outlet/>
  </div>
  );
}

export default App;
