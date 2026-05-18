import { CompanySearch } from "./compant"
import axios, { AxiosResponse } from 'axios';

interface SearchResponse{
    data: CompanySearch[];
}

export const searchCompanies = async (query: string) => {
    try{
        const data = await axios.get<SearchResponse>(
            `https://financialmodelingprep.com/stable/search-symbol?query=${query}&apikey=${process.env.REACT_APP_API_KEY}`
        );
        return data;
    } catch(error: unknown) {
        if (axios.isAxiosError(error)) {
        console.error("Axios error message: ",error.message);
        return error.message;
        } else {
        console.error("Unknown error:", error);
        return "Unknown error!";
        }
    }
}