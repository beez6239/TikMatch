declare const axios : typeof import('axios').default

import { InitTikTokLoginModal } from "./tiktokmodal.js"
import { InitStreamModal } from "./stream.js"
import api from "./api.js"; 

const connectBtn = document.querySelector<HTMLButtonElement>("#connectBtn");

if (connectBtn) {
  connectBtn.addEventListener("click", async (event: MouseEvent) => {
    try {
      const response = await api.get<string>("/ConnectAccount");

      const connectiondiv =
        document.querySelector<HTMLDivElement>("#connectionmodal");
      let content = response.data;
      if (!content) return null;

      if (connectiondiv) {
        connectiondiv.innerHTML = content.toString();
        var modalsession = InitTikTokLoginModal(connectiondiv);
        modalsession?.open();

        InitStreamModal();
        
        modalsession?.setStatus("", "loading");
      }
    } catch (err) {
      //Todo error
    }
  });
}

