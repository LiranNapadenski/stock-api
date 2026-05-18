import React, { SyntheticEvent } from 'react'
import CardPortfolio from '../Cardportfolio/CardPortfolio'
import './ListPortfolio.css';


interface Props{
    portfolioValues : string[],
    onPortfolioDelete : (e : SyntheticEvent) => void
}

const ListPortfolio = ({portfolioValues, onPortfolioDelete}: Props) => {
  return (
    <>
        <h3>my portfolio</h3>
        <ul>
            {portfolioValues &&
            portfolioValues.map((portfolioValue) => {
                return <CardPortfolio portfolioValue={portfolioValue} onPortfolioDelete={onPortfolioDelete}/>
            })}
        </ul>
    </>
  )
}

export default ListPortfolio