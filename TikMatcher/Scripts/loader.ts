export function ShowLoader(button: HTMLButtonElement) {
  if (button) {
    button.disabled = true;
    button.innerHTML = '<span class="spinner"></span> Loading...';
  }
}



export function HideLoader(button: HTMLButtonElement, text : string) {
  if (button) {
    button.disabled = false;
    button.innerHTML = text;
  }
}