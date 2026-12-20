declare const axios: typeof import("axios").default;

import type { InternalAxiosRequestConfig, AxiosResponse, AxiosError } from "axios";

import { HideLoader, ShowLoader } from "./loader.js";
import { ClearErrors, DisplayErrors } from "./error.js";

interface CustomAxiosConfig extends InternalAxiosRequestConfig
{
    _retry?: boolean
    _redirectUrl : string
}

const api = axios.create({
    baseURL : 'https://localhost:7196',
    timeout: 30000,
    withCredentials : true,
    headers : {'Content-Type': 'application/json'}
});




api.interceptors.response.use((response: AxiosResponse) => response , async (error: AxiosError) => {

     const originalrequest = error.config as CustomAxiosConfig;

     const url = originalrequest.url ?? '';
     const isAuthPath = url.includes('/login') || url.includes('/refresh');
     
     
     if(error.response?.status == 401 && originalrequest && !isAuthPath && originalrequest && !originalrequest._retry)
     {
         originalrequest._retry = true;

         try 
         {
           await axios.post('https://localhost:7169', {}, {withCredentials : true});

           return api(originalrequest);

         }catch(RequestError)
         {
           window.location.href = '/login'; 
          
            return Promise.reject(RequestError);
         }
     }

     return Promise.reject(error);

});

export default api;


export class SendRequest {
  async ProcessPostRequest<TRequest, TResponse = any>(
    item: TRequest | any,
    button: HTMLButtonElement,
    endpoint: string,
  ): Promise<AxiosResponse<TResponse> | null> {
    const text = button.innerHTML;

    try {
      ShowLoader(button);
      ClearErrors();
      const response = await api.post(`${endpoint}`, item);
      return response;
    } catch (requestError) {
        if(axios.isAxiosError(requestError))
        {
             DisplayErrors(requestError.response?.data || requestError.message);
      
        }else 
        {
            console.log('unexpected error', requestError);
        }
        
        return null;

    } finally {
      HideLoader(button, text); 
    }
  }
}
