var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
import { SendRequest } from "./api.js";
function GetRegistationData() {
    const email = document.getElementById("email");
    const username = document.getElementById("username");
    const password = document.getElementById("password");
    const confirmpassword = document.getElementById("confirmpassword");
    var formdata;
    formdata = {
        Email: email.value,
        Username: username.value,
        Password: password.value,
        ConfirmPassword: confirmpassword.value,
    };
    return formdata;
}
function GetLoginData() {
    const username = document.getElementById("loginusername");
    const password = document.getElementById("loginpassword");
    var formdata;
    formdata = {
        Email: username.value,
        Password: password.value,
    };
    return formdata;
}
const proceedbtn = document.getElementById("proceedbtn");
if (proceedbtn) {
    proceedbtn.addEventListener("click", (event) => __awaiter(void 0, void 0, void 0, function* () {
        const formdata = GetRegistationData();
        var sendreq = new SendRequest();
        sendreq.ProcessPostRequest(formdata, proceedbtn, "/register");
    }));
}
//# sourceMappingURL=auth.js.map