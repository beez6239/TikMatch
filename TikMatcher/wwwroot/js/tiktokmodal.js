let activeModal;
export function InitTikTokLoginModal(modaldiv) {
    const modal = modaldiv.querySelector("#connect-tiktok-modal");
    if (!modal)
        return null;
    const dialog = modal.querySelector('[role="dialog"]');
    const verifyBtn = modal.querySelector("#tiktok-verify");
    const verifyIcon = modal.querySelector("#tiktok-verify-icon");
    const statusIcon = modal.querySelector("#tiktok-status-icon");
    const statusText = modal.querySelector("#tiktok-status-text");
    const closeButtons = modal.querySelectorAll("[data-close-modal]");
    let lastFocus;
    function open() {
        lastFocus = document.activeElement;
        modal.classList.remove("hidden");
        modal.classList.add("flex");
        modal.setAttribute("aria-hidden", "false");
        document.body.style.overflow = "hidden";
        dialog.focus();
        modal.dispatchEvent(new CustomEvent("modal:open"));
    }
    function close() {
        modal.classList.add("hidden");
        modal.classList.remove("flex");
        modal.setAttribute("aria-hidden", "true");
        document.body.style.overflow = "";
        if (lastFocus && lastFocus.focus)
            lastFocus.focus();
        modal.dispatchEvent(new CustomEvent("modal:close"));
    }
    closeButtons.forEach((button) => {
        button.addEventListener("click", close);
    });
    function setVerifyEnabled(on) {
        verifyBtn.disabled = !on;
        verifyIcon.classList.toggle("hidden", on);
    }
    function setStatus(text, state = "loading") {
        var _a;
        if (statusText) {
            statusText.textContent = text;
        }
        const map = {
            loading: ["lucide:loader-circle", "animate-spin text-lg text-primary"],
            success: ["lucide:circle-check", "text-lg text-primary"],
            error: ["lucide:circle-alert", "text-lg text-destructive"],
        };
        const [iconName, className] = (_a = map[state]) !== null && _a !== void 0 ? _a : map.loading;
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
export function GetCurrentModalInstance() {
    return activeModal;
}
//# sourceMappingURL=tiktokmodal.js.map