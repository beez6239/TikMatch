declare const axios : typeof import('axios').default

import api from "./api.js";
import { DisplayErrors } from "./error.js";

type RegisterData = {
  Email: string | null;
  Username: string | null;
  Password: string | null;
  ConfirmPassword: string | null;
};

function GetRegistationData(): RegisterData | null {
  const email = document.getElementById("email") as HTMLInputElement;
  const username = document.getElementById("username") as HTMLInputElement;
  const password = document.getElementById("password") as HTMLInputElement;
  const confirmpassword = document.getElementById(
    "confirmpassword",
  ) as HTMLInputElement;

  var formdata: RegisterData | null;
  formdata = {
    Email: email.value,
    Username: username.value,
    Password: password.value,
    ConfirmPassword: confirmpassword.value,
  };

  return formdata;
}

const proceedbtn = document.getElementById("proceedbtn") as HTMLButtonElement;

if (proceedbtn) {
  proceedbtn.addEventListener("click", async (event: MouseEvent) => {
    const formdata = GetRegistationData();

    try {
      const response = await api.post("/register", formdata);

    } catch (RequestError) {
      if(axios.isAxiosError(RequestError))
      {
          DisplayErrors(RequestError.response?.data || RequestError.message);
      }else 
      {
         console.log('unexpected error', RequestError);
      }
      
    }
  });
}