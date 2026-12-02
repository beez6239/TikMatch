var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
import { InitTikTokLoginModal } from "./tiktokmodal.js";
import { InitStreamModal } from "./stream.js";
const connectBtn = document.querySelector("#connectBtn");
if (connectBtn) {
    connectBtn.addEventListener("click", (event) => __awaiter(void 0, void 0, void 0, function* () {
        try {
            const response = yield fetch("/ConnectAccount", { method: "Get" });
            if (!response.ok)
                return;
            const connectiondiv = document.querySelector("#connectionmodal");
            let content = yield response.text();
            if (!content)
                return null;
            if (connectiondiv) {
                connectiondiv.innerHTML = content.toString();
                var modalsession = InitTikTokLoginModal(connectiondiv);
                modalsession === null || modalsession === void 0 ? void 0 : modalsession.open();
                InitStreamModal();
                modalsession === null || modalsession === void 0 ? void 0 : modalsession.setStatus("", "loading");
            }
        }
        catch (err) {
            //Todo error
        }
    }));
}
//# sourceMappingURL=account.js.map