import React, { SyntheticEvent, useState } from 'react'
import Search from '../../Components/Search/Search'
import ListPortfolio from '../../Components/Portfolio/ListPortfolio/ListPortfolio'
import CardList from '../../Components/CardList/CardList'
import { CompanySearch } from '../../compant'
import { searchCompanies } from '../../api'

type Props = {}

const SearchPage = (props: Props) => {
    const [search, setSearch] =useState<string>("")
    const [searchResult, setSearchResult] = useState<CompanySearch[]>([]);
    const [ServerError, setServerError] = useState<string>("")
    const [portfolioValues, setPortfolioValues] = useState<string[]>([])

    const handleSearchChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        setSearch(e.target.value);
    }
    const onSerachSubmit = async (e : SyntheticEvent) => {
        e.preventDefault()
        const result = await searchCompanies(search);
        if( typeof result == "string"){
        setServerError(result)
        }else if (Array.isArray(result.data)){
        setSearchResult(result.data)
        setServerError("")
        }
        console.log(searchResult)
    }

    const onPotfolioCreate = (e : any) =>{
        e.preventDefault()
        const exists = portfolioValues.find((value) => value === e.target[0].value)
        if (!exists){
        const updatedPortfolio = [...portfolioValues, e.target[0].value]
        setPortfolioValues(updatedPortfolio);
        }
    }

    const onPortfolioDelete = (e : any) : void =>{
        e.preventDefault()
        const newPortfolioList = portfolioValues.filter((value) => {
        return value !== e.target[0].value;
        })
        setPortfolioValues(newPortfolioList)
    }
  return (
    <>
      <Search onSerachSubmit={onSerachSubmit} search={search} handleSearchChange={handleSearchChange}/>
      <ListPortfolio portfolioValues={portfolioValues} onPortfolioDelete={onPortfolioDelete}/>
      <CardList searchResult={searchResult} onPotfolioCreate={onPotfolioCreate}/>
      {ServerError && <div>Unable to connect to API</div>}
    </>
  )
}

export default SearchPage