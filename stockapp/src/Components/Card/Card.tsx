import React, { FormEventHandler, JSX, SyntheticEvent } from 'react'
import { CompanySearch } from '../../compant'
import AddPortfolio from '../Portfolio/AddPortfolio/AddPortfolio'
import { Link } from 'react-router'

interface Props {
  id : string,
  searchResult : CompanySearch,
  onPotfolioCreate : (e : SyntheticEvent) => void
};

const Card: React.FC<Props> = ({ id, searchResult, onPotfolioCreate }: Props): JSX.Element => {
  return (
    <div className="card shadow-sm mb-4 h-100 d-flex flex-column align-items-center text-center">
      <img
        src={`https://logo.clearbit.com/${searchResult.symbol.toLowerCase()}.com`}
        alt="company logo"
        className="card-img-top mt-3"
        style={{ width: '80px', height: '80px', objectFit: 'contain' }}
      />

      <div className="card-body w-100">
        <h5 className="card-title">
          <Link to={`/company/${searchResult.symbol}`} className="text-decoration-none text-primary">
            {searchResult.name} ({searchResult.symbol})
          </Link>
        </h5>

        <p className="card-text text-muted mb-1">{searchResult.currency}</p>

        <p className="card-text small text-secondary mb-3">
          {searchResult.exchangeFullName} – {searchResult.exchange}
        </p>

        <AddPortfolio onPotfolioCreate={onPotfolioCreate} symbol={searchResult.symbol} />
      </div>
    </div>
  );
};

export default Card;