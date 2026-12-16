declare const axios: typeof import("axios").default;

import type { InternalAxiosRequestConfig, AxiosResponse, AxiosError } from "axios";

interface CustomAxiosConfig extends InternalAxiosRequestConfig
{
    _retry?: boolean
}

const api = axios.create({
    baseURL : 'https://localhost:7196',
    timeout: 30000,
    withCredentials : true,
    headers : {'Content-Type': 'application/json'}
});


// api.interceptors.request.use((config: InternalAxiosRequestConfig) => {
//      config.headers.set()
//     return config;
// });

api.interceptors.response.use((response: AxiosResponse) => response , async (error: AxiosError) => {

     const originalrequest = error.config as CustomAxiosConfig;
     
     if(error.response?.status == 401 && originalrequest && originalrequest && !originalrequest._retry)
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
