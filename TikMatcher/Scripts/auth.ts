declare const axios : typeof import('axios').default

import { Axios, AxiosResponse } from "axios";
import api, { SendRequest } from "./api.js";
import { DisplayErrors } from "./error.js";

type RegisterData = {
  Email: string | null;
  Username: string | null;
  Password: string | null;
  ConfirmPassword: string | null;
};

type LoginData = {
  Username: string | null;
  Password: string | null;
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



function GetLoginData(): LoginData | null {

  const username = document.getElementById("loginusername") as HTMLInputElement;
  const password = document.getElementById("loginpassword") as HTMLInputElement;


  var formdata: LoginData | null;
  formdata = {
    Username: username.value,
    Password: password.value,
  };

  return formdata;
}


//registration
const proceedbtn = document.getElementById("proceedbtn") as HTMLButtonElement;

//login 
const loginproceedbtn = document.getElementById("loginproceedbtn") as HTMLButtonElement;

 var sendreq = new SendRequest();

if (proceedbtn) {
  proceedbtn.addEventListener("click", async (event: MouseEvent) => {
    const formdata = GetRegistationData();
     var response = await sendreq.ProcessPostRequest<RegisterData, AxiosResponse>(formdata, proceedbtn, "/register" );
     if(response && response != undefined)
         window.location.href = `${response?.data}`;
     
  });
}else if(loginproceedbtn)
{
    loginproceedbtn.addEventListener("click", async (event: MouseEvent) => {
    const formdata = GetLoginData();
    var response = await sendreq.ProcessPostRequest<LoginData, AxiosResponse>(formdata, loginproceedbtn, "/login" );
     if(response && response != undefined)
     window.location.href = `${response?.data}`;
     
  });
}