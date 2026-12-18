var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
import { HideLoader, ShowLoader } from "./loader.js";
import { ClearErrors, DisplayErrors } from "./error.js";
const api = axios.create({
    baseURL: 'https://localhost:7196',
    timeout: 30000,
    withCredentials: true,
    headers: { 'Content-Type': 'application/json' }
});
api.interceptors.response.use((response) => response, (error) => __awaiter(void 0, void 0, void 0, function* () {
    var _a;
    var _b;
    const originalrequest = error.config;
    const url = (_b = originalrequest.url) !== null && _b !== void 0 ? _b : '';
    const isAuthPath = url.includes('/login') || url.includes('/refresh');
    if (((_a = error.response) === null || _a === void 0 ? void 0 : _a.status) == 401 && originalrequest && !isAuthPath && originalrequest && !originalrequest._retry) {
        originalrequest._retry = true;
        try {
            yield axios.post('https://localhost:7169', {}, { withCredentials: true });
            return api(originalrequest);
        }
        catch (RequestError) {
            window.location.href = '/login';
            return Promise.reject(RequestError);
        }
    }
    return Promise.reject(error);
}));
export default api;
export class SendRequest {
    ProcessPostRequest(item, button, endpoint) {
        return __awaiter(this, void 0, void 0, function* () {
            var _a;
            const text = button.innerHTML;
            try {
                ShowLoader(button);
                ClearErrors();
                const response = yield api.post(`${endpoint}`, item);
                return response;
            }
            catch (requestError) {
                if (axios.isAxiosError(requestError)) {
                    DisplayErrors(((_a = requestError.response) === null || _a === void 0 ? void 0 : _a.data) || requestError.message);
                }
                else {
                    console.log('unexpected error', requestError);
                }
                return null;
            }
            finally {
                HideLoader(button, text);
            }
        });
    }
}
//# sourceMappingURL=api.js.map