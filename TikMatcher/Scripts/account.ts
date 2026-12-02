import { InitTikTokLoginModal } from "./tiktokmodal.js"
import { InitStreamModal } from "./stream.js"

const connectBtn = document.querySelector<HTMLButtonElement>("#connectBtn");

if (connectBtn) {
  connectBtn.addEventListener("click", async (event: MouseEvent) => {
    try {
      const response = await fetch("/ConnectAccount", { method: "Get" });

      if (!response.ok) return;

      const connectiondiv =
        document.querySelector<HTMLDivElement>("#connectionmodal");
      let content = await response.text();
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

