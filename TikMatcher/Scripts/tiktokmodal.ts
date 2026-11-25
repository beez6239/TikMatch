type ModalStatusState = "loading" | "success" | "error";

let activeModal : TikTokModalController | null;

export interface TikTokModalController {
  open: () => void;
  close: () => void;
  setVerifyEnabled: (enable: boolean) => void;
  setStatus: (text: string, state: ModalStatusState) => void;
  VerifyButton: HTMLButtonElement | null;
}

export function InitTikTokLoginModal(modaldiv: HTMLDivElement ): TikTokModalController | null {
  const modal = modaldiv.querySelector<HTMLDivElement>("#connect-tiktok-modal");
  if (!modal) return null;

  const dialog = modal.querySelector<HTMLElement>('[role="dialog"]');
  const verifyBtn = modal.querySelector<HTMLButtonElement>("#tiktok-verify");
  const verifyIcon = modal.querySelector<HTMLElement>("#tiktok-verify-icon");
  const statusIcon = modal.querySelector<HTMLElement>("#tiktok-status-icon");
  const statusText = modal.querySelector<HTMLElement>("#tiktok-status-text");
  const closeButtons = modal.querySelectorAll<HTMLButtonElement>("[data-close-modal]");

  let lastFocus: HTMLElement | null;

  function open() {
    lastFocus = document.activeElement as HTMLElement | null;
    modal!.classList.remove("hidden");
    modal!.classList.add("flex");
    modal!.setAttribute("aria-hidden", "false");
    document.body.style.overflow = "hidden";
    dialog!.focus();
    modal!.dispatchEvent(new CustomEvent("modal:open"));
  }

  function close() {
    modal!.classList.add("hidden");
    modal!.classList.remove("flex");
    modal!.setAttribute("aria-hidden", "true");
    document.body.style.overflow = "";
    if (lastFocus && lastFocus.focus) lastFocus.focus();
    modal!.dispatchEvent(new CustomEvent("modal:close"));
  }

  closeButtons.forEach((button) => {
    button.addEventListener("click", close);
  });

  function setVerifyEnabled(on: boolean) {
    verifyBtn!.disabled = !on;
    verifyIcon!.classList.toggle("hidden", on);
  }

  function setStatus(text: string | null, state: ModalStatusState = "loading") {
    if (statusText) {
      statusText.textContent = text;
    }

    const map: Record<ModalStatusState, [string, string]> = {
      loading: ["lucide:loader-circle", "animate-spin text-lg text-primary"],
      success: ["lucide:circle-check", "text-lg text-primary"],
      error: ["lucide:circle-alert", "text-lg text-destructive"],
    };
    const [iconName, className] = map[state] ?? map.loading;

    if (statusIcon) {
      statusIcon.setAttribute("icon", iconName);
      statusIcon.className = className;
    }
  }
  activeModal = {
    open,
    close,
    setVerifyEnabled,
    setStatus,
    VerifyButton: verifyBtn,
  };

  return activeModal;
}

export function GetCurrentModalInstance() : TikTokModalController | null 
{
   return activeModal;
}
