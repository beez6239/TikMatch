type ModalStatusState = "loading" | "success" | "error";
export interface TikTokModalController {
    open: () => void;
    close: () => void;
    setVerifyEnabled: (enable: boolean) => void;
    setStatus: (text: string, state: ModalStatusState) => void;
    VerifyButton: HTMLButtonElement | null;
}
export declare function InitTikTokLoginModal(modaldiv: HTMLDivElement): TikTokModalController | null;
export declare function GetCurrentModalInstance(): TikTokModalController | null;
export {};
//# sourceMappingURL=tiktokmodal.d.ts.map