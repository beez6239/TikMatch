import type { AxiosResponse } from "axios";
declare const api: import("axios").AxiosInstance;
export default api;
export declare class SendRequest {
    ProcessPostRequest<TRequest, TResponse = any>(item: TRequest | any, button: HTMLButtonElement, endpoint: string): Promise<AxiosResponse<TResponse> | null>;
}
//# sourceMappingURL=api.d.ts.map