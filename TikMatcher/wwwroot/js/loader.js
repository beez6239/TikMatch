export function ShowLoader(button) {
    if (button) {
        button.disabled = true;
        button.innerHTML = '<span class="spinner"></span> Loading...';
    }
}
export function HideLoader(button, text) {
    if (button) {
        button.disabled = false;
        button.innerHTML = text;
    }
}
//# sourceMappingURL=loader.js.map