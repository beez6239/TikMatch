var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
export function InitStreamModal() {
    const container = document.getElementById("tiktok-stream");
    if (!container) {
        console.log("container not found");
        return;
    }
    const canvas = document.createElement("canvas");
    canvas.className = "h-full w-full block";
    //match the canvas with the container size
    function resizeContainer() {
        const rect = container.getBoundingClientRect();
        canvas.width = rect.width;
        canvas.height = rect.height;
        console.log(`width: ${canvas.width}`);
        console.log(`height: ${canvas.height}`);
        container.replaceChildren(canvas);
    }
    resizeContainer();
    function GetOrCreateSession() {
        let sessionId = sessionStorage.getItem("sessionId");
        if (!sessionId) {
            sessionId = crypto.randomUUID();
            sessionStorage.setItem("sessionId", sessionId);
        }
        return sessionId;
    }
    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/streamhub")
        .withAutomaticReconnect()
        .build();
    function StartStream() {
        return __awaiter(this, void 0, void 0, function* () {
            const sessionId = GetOrCreateSession();
            try {
                yield connection.start();
                yield connection.invoke("AddSessionToGroupHub", sessionId);
                console.log("connected");
                const stream = connection.stream("RequestStream", sessionId, "https://tiktok.com/login");
                const ctx = canvas.getContext("2d");
                stream.subscribe({
                    next: (frame) => {
                        const bytes = typeof frame === "string"
                            ? Uint8Array.from(atob(frame), (character) => character.charCodeAt(0))
                            : frame;
                        const blob = new Blob([bytes], { type: "image/jpeg" });
                        const url = URL.createObjectURL(blob);
                        const img = new Image();
                        img.onload = () => {
                            ctx === null || ctx === void 0 ? void 0 : ctx.drawImage(img, 0, 0, canvas.width, canvas.height);
                            URL.revokeObjectURL(url);
                        };
                        img.onerror = (error) => {
                            URL.revokeObjectURL(url);
                            console.error("Failed to decode streamed JPEG frame", error);
                        };
                        img.src = url;
                    },
                    error: (err) => {
                        console.error("stream error", err);
                    },
                    complete: () => {
                        console.log("stream complete");
                    },
                });
                container.addEventListener('keydown', (e) => {
                    if (e.key === "Enter") {
                        connection.invoke("ClientKeyPress", "Enter");
                        return;
                    }
                    if (e.key === "Backspace") {
                        connection.invoke("ClientKeyPress", "Backspace");
                        return;
                    }
                    if (e.ctrlKey || e.metaKey || e.shiftKey || e.altKey) {
                        connection.invoke("ClientKeyShortCut", {
                            key: e.key,
                            ctrl: e.ctrlKey,
                            alt: e.altKey,
                            shift: e.shiftKey,
                            meta: e.metaKey
                        });
                        return;
                    }
                    const value = e.key;
                    if (!value)
                        return;
                    connection.invoke("CreatorType", value);
                });
                container.addEventListener("click", (e) => {
                    var rect = container.getBoundingClientRect();
                    //get initial box height & width
                    const clientheight = container.clientHeight;
                    const clientwidth = container.clientWidth;
                    //get coords
                    const x = Math.round(((e.clientX - rect.left) / rect.width) * clientwidth);
                    const y = Math.round(((e.clientY - rect.top) / rect.height) * clientheight);
                    connection.invoke("CreatorClick", x, y);
                });
                let scrollX = 0;
                let scrollY = 0;
                let ticking = false;
                container.addEventListener("wheel", (e) => {
                    e.preventDefault();
                    scrollX = e.deltaX;
                    scrollY = e.deltaY;
                    if (!ticking) {
                        requestAnimationFrame(() => {
                            connection.invoke("ClientWheel", scrollX, scrollY);
                            scrollX = 0;
                            scrollY = 0;
                            ticking = false;
                        });
                    }
                }, { passive: false });
            }
            catch (error) {
                console.error("Failed to start SignalR stream", error);
            }
        });
    }
    void StartStream();
}
//# sourceMappingURL=stream.js.map