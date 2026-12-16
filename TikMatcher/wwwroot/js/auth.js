var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
import api from "./api.js";
import { DisplayErrors } from "./error.js";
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
const proceedbtn = document.getElementById("proceedbtn");
if (proceedbtn) {
    proceedbtn.addEventListener("click", (event) => __awaiter(void 0, void 0, void 0, function* () {
        var _a;
        const formdata = GetRegistationData();
        try {
            const response = yield api.post("/register", formdata);
        }
        catch (RequestError) {
            if (axios.isAxiosError(RequestError)) {
                DisplayErrors(((_a = RequestError.response) === null || _a === void 0 ? void 0 : _a.data) || RequestError.message);
            }
            else {
                console.log('unexpected error', RequestError);
            }
        }
    }));
}
//# sourceMappingURL=auth.js.map