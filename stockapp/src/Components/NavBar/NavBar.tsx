import React from 'react';
import { NavLink } from 'react-router-dom';

const NavBar: React.FC = () => {
  return (
    <nav className="navbar navbar-expand-lg navbar-light bg-white border-bottom shadow-sm fixed-top px-4">
      <NavLink className="navbar-brand fw-bold text-primary" to="/">StockApp</NavLink>

      <button
        className="navbar-toggler"
        type="button"
        data-bs-toggle="collapse"
        data-bs-target="#navbarNav"
        aria-controls="navbarNav"
        aria-expanded="false"
        aria-label="Toggle navigation"
      >
        <span className="navbar-toggler-icon"></span>
      </button>

      <div className="collapse navbar-collapse" id="navbarNav">
        <ul className="navbar-nav ms-auto">
          <li className="nav-item">
            <NavLink className="nav-link" to="/search">Search</NavLink>
          </li>
          <li className="nav-item">
            <NavLink className="nav-link" to="/portfolio">Portfolio</NavLink>
          </li>
        </ul>
      </div>
    </nav>
  );
};

export default NavBar;
