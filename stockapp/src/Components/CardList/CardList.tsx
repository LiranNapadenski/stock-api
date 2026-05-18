import React, { JSX, SyntheticEvent } from 'react'
import Card from '../Card/Card'
import { CompanySearch } from '../../compant'
import { v4 as uuidv4 } from "uuid";
import './CardList.css';

interface Props{
  searchResult : CompanySearch[];
  onPotfolioCreate : (e : SyntheticEvent) => void
}

const CardList: React.FC<Props> = ({ searchResult, onPotfolioCreate }: Props): JSX.Element => {
  return (
    <div className="container my-4">
      <div className="row justify-content-center">
        {searchResult.length > 0 ? (
          searchResult.map((result) => (
            <div className="col-md-4 mb-4" key={uuidv4()}>
              <Card
                id={result.symbol}
                searchResult={result}
                onPotfolioCreate={onPotfolioCreate}
              />
            </div>
          ))
        ) : (
          <h3 className="text-center mt-5">No results found</h3>
        )}
      </div>
    </div>
  );
};

export default CardList