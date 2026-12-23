(() => {
    const form = document.querySelector('[data-pricing-form]');
    if (!form) return;

    const format = new Intl.NumberFormat('fa-IR', { maximumFractionDigits: 2 });
    const update = row => {
        const weight = Number(row.querySelector('[data-weight]')?.value);
        const amount = Number(row.querySelector('[data-amount]')?.value);
        const preview = row.querySelector('[data-preview]');
        if (!preview) return;
        preview.textContent = weight > 0 && amount > 0 && Number.isFinite(weight * amount)
            ? `هزینه مواد هر متر: ${format.format(weight * amount)} تومان`
            : '';
    };

    form.querySelectorAll('[data-pricing-row]').forEach(update);
    form.addEventListener('input', event => {
        const row = event.target.closest('[data-pricing-row]');
        if (row) update(row);
    });
})();
