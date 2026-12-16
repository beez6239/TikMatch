export function DisplayErrors(errors) {
    var errorspans = document.querySelectorAll('.errorspan');
    if (errorspans) {
        errorspans.forEach((s, i) => {
            s.style.visibility = 'hidden';
            if (!s.classList.contains('hidden'))
                s.classList.add('hidden');
        });
    }
    if (errors) {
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
//# sourceMappingURL=error.js.map