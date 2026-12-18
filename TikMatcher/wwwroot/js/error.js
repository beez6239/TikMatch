export function DisplayErrors(errors) {
    ClearErrors();
    var errors = Array.isArray(errors) ? errors : errors ? [errors] : [];
    if (errors.length) {
        errors.forEach((error, index) => {
            const span = document.getElementById(error);
            if (span) {
                if (span.classList.contains('hidden'))
                    span.classList.remove('hidden');
                span.style.visibility = 'visible';
            }
        });
    }
}
export function ClearErrors() {
    var errorspans = document.querySelectorAll(".errorspan");
    if (errorspans) {
        errorspans.forEach((s, i) => {
            s.style.visibility = "hidden";
            if (!s.classList.contains("hidden"))
                s.classList.add("hidden");
        });
    }
}
//# sourceMappingURL=error.js.map