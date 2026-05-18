import React, { JSX, SyntheticEvent } from 'react';

interface Props {
  onSerachSubmit: (e: SyntheticEvent) => void;
  search: string | undefined;
  handleSearchChange: (e: React.ChangeEvent<HTMLInputElement>) => void;
}

const Search: React.FC<Props> = ({ onSerachSubmit, search, handleSearchChange }: Props): JSX.Element => {
  return (
    <div className="container mt-4">
      <form onSubmit={onSerachSubmit} className="row justify-content-center">
        <div className="col-md-6 d-flex">
          <input
            type="text"
            className="form-control me-2"
            placeholder="Search for a stock symbol..."
            value={search || ''}
            onChange={handleSearchChange}
          />
          <button type="submit" className="btn btn-outline-primary">
            Search
          </button>
        </div>
      </form>
    </div>
  );
};

export default Search;
