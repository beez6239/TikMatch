var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
const api = axios.create({
    baseURL: 'https://localhost:7196',
    timeout: 30000,
    withCredentials: true,
    headers: { 'Content-Type': 'application/json' }
});
// api.interceptors.request.use((config: InternalAxiosRequestConfig) => {
//      config.headers.set()
//     return config;
// });
api.interceptors.response.use((response) => response, (error) => __awaiter(void 0, void 0, void 0, function* () {
    var _a;
    const originalrequest = error.config;
    if (((_a = error.response) === null || _a === void 0 ? void 0 : _a.status) == 401 && originalrequest && originalrequest && !originalrequest._retry) {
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
//# sourceMappingURL=api.js.map