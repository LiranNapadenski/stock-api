import React, { FormEventHandler, SyntheticEvent } from 'react'
import './AddPortfolio.css';

interface Props{
    onPotfolioCreate : (e : SyntheticEvent) => void,
    symbol : string
}

const AddPortfolio = ({onPotfolioCreate, symbol}: Props) => {
  return (
    <form onSubmit={onPotfolioCreate}>
        <input readOnly={true} hidden={true} value={symbol}/>
        <button type='submit'>Add</button>
    </form>
  )
}

export default AddPortfolio