declare const signalR: typeof import("@microsoft/signalr");

export function InitStreamModal() {

  const container = document.getElementById("tiktok-stream") as HTMLDivElement;

  if (!container) {
    console.log("container not found");
    return; 

  }

  const canvas = document.createElement("canvas") as HTMLCanvasElement;

  canvas.className = "h-full w-full block";

  //match the canvas with the container size

  function resizeContainer() {
    const rect = container.getBoundingClientRect() as DOMRect;

    canvas.width = rect.width;
    canvas.height = rect.height;

    console.log(`width: ${canvas.width}`);
    console.log(`height: ${canvas.height}`);

    container.replaceChildren(canvas);
  }

  resizeContainer();

  function GetOrCreateSession(): string {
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

  
    async function StartStream() {
    const sessionId = GetOrCreateSession();

    try {
      await connection.start();

      
      await connection.invoke("AddSessionToGroupHub", sessionId);

      console.log("connected");

      const stream = connection.stream(
        "RequestStream",
        sessionId,
        "https://tiktok.com/login",
      );

      const ctx = canvas.getContext("2d");

      stream.subscribe({
        next: (frame: string | Uint8Array) => {
          const bytes =
            typeof frame === "string"
              ? Uint8Array.from(atob(frame), (character) =>
                  character.charCodeAt(0),
                )
              : frame;
          const blob = new Blob([bytes], { type: "image/jpeg" });
          const url = URL.createObjectURL(blob);

          const img = new Image();

          img.onload = () => {
            ctx?.drawImage(img, 0, 0, canvas.width, canvas.height);
            URL.revokeObjectURL(url);
          };

          img.onerror = (error) => {
            URL.revokeObjectURL(url);
            console.error("Failed to decode streamed JPEG frame", error);
          };

          img.src = url;
        },
        error: (err: object) => {
          console.error("stream error", err);
        },
        complete: () => {
          console.log("stream complete");
        },
      });

      container.addEventListener('keydown', ( e : KeyboardEvent | any) => {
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

        if(!value) return; 
        
        connection.invoke("CreatorType", value);
      }); 


      container.addEventListener("click", (e: PointerEvent) => {
        var rect = container.getBoundingClientRect() as DOMRect;

        //get initial box height & width
        const clientheight = container.clientHeight as number;

        const clientwidth = container.clientWidth as number;

        //get coords
        const x = Math.round(
          ((e.clientX - rect.left) / rect.width) * clientwidth,
        ) as number;
        const y = Math.round(
          ((e.clientY - rect.top) / rect.height) * clientheight,
        ) as number;

        connection.invoke("CreatorClick", x, y);
      });


      
      let scrollX = 0;
      let scrollY = 0;
      let ticking = false;
      container.addEventListener("wheel", (e: WheelEvent) => {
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
      }, { passive : false}); 


    } catch (error) {
      console.error("Failed to start SignalR stream", error);
    }
  }

  void StartStream();
}
