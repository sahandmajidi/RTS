(() => {
        const form = document.getElementById("tirche-estimate-form");
        if (!form) return;
        const numericFields = [...form.querySelectorAll('[data-role="length"], [data-role="quantity"]')];
        const asciiDigits = value => value.replace(/[۰-۹٠-٩]/g, digit => String(digit.charCodeAt(0) - (digit <= '٩' ? 0x660 : 0x6f0))).replace(/٫/g, '.');
        const persianDigits = value => value.replace(/[0-9٠-٩]/g, digit => '۰۱۲۳۴۵۶۷۸۹'[digit >= '٠' ? digit.charCodeAt(0) - 0x660 : Number(digit)]);
        numericFields.forEach(field => { field.value = persianDigits(field.value); });
        const getRate = role => {
            const select = form.querySelector(`[data-role="${role}"]`);
            const option = select?.selectedOptions[0];
            return option?.value ? Number(option.dataset.amount || 0) : 0;
        };
        const roundUpToThousand = amount => Math.ceil((amount - 0.000001) / 1000) * 1000;
        const percentOptions = new Set([55, 60, 70, 80, 90, 100]);
        const syncReinforcement = index => {
            const selection = form.querySelector(`[data-role="reinforcement${index}"]`);
            const percent = form.querySelector(`[data-role="reinforcement${index}-percent"]`);
            const group = form.querySelector(`[data-role="reinforcement${index}-percent-group"]`);
            const selected = Boolean(selection.value);
            group.classList.toggle("is-hidden", !selected);
            if (!selected) percent.value = "0";
            return !selected || percentOptions.has(Number(percent.value));
        };
        const update = () => {
            const reinforcement1Valid = syncReinforcement(1);
            const reinforcement2Valid = syncReinforcement(2);
            const length = Number(asciiDigits(form.querySelector('[data-role="length"]').value));
            const quantity = Number(asciiDigits(form.querySelector('[data-role="quantity"]').value));
            const zigzagSelect = form.querySelector('[data-role="zigzag"]');
            const zigzagOption = zigzagSelect.selectedOptions[0];
            const kilogramsPerTirche = Number(zigzagOption?.dataset.kilograms || 0);
            const reinforcement1 = getRate("reinforcement1") * Number(form.querySelector('[data-role="reinforcement1-percent"]').value || 0) / 100;
            const reinforcement2 = getRate("reinforcement2") * Number(form.querySelector('[data-role="reinforcement2-percent"]').value || 0) / 100;
            const hasRequiredRates = getRate("bottom-rebar") > 0 && getRate("top-rebar") > 0 &&
                getRate("zigzag") > 0 && kilogramsPerTirche > 0 && getRate("heel") > 0;
            const heightFactor = Number(form.querySelector('[data-role="height"]').selectedOptions[0]?.dataset.factor || NaN);
            const isReady = Number.isFinite(length) && length >= 1 && length <= 12 && Number.isFinite(heightFactor) &&
                Number.isInteger(quantity) && quantity >= 1 && quantity <= 500 && hasRequiredRates &&
                reinforcement1Valid && reinforcement2Valid;
            const preview = form.querySelector("#tirche-estimate-preview");
            const note = form.querySelector('[data-role="estimate-note"]');
            const status = form.querySelector('[data-role="estimate-status"]');
            if (status) status.hidden = isReady;
            preview.classList.toggle("is-hidden", !isReady);
            note.classList.toggle("is-hidden", !isReady);
            if (!isReady) {
                for (const key of ["meter", "piece", "total"])
                    form.querySelector(`[data-result="${key}"]`).textContent = "—";
                return;
            }
            const rawPerMeter = getRate("bottom-rebar") * 2 + getRate("top-rebar") + reinforcement1 + reinforcement2 +
                getRate("heel") + (getRate("zigzag") * kilogramsPerTirche);
            const perMeter = rawPerMeter * (1 + heightFactor);
            const values = { meter: perMeter, piece: perMeter * length, total: perMeter * length * quantity };
            for (const [key, amount] of Object.entries(values)) {
                form.querySelector(`[data-result="${key}"]`).textContent = Number.isFinite(amount) && amount > 0
                    ? roundUpToThousand(amount).toLocaleString("fa-IR")
                    : "—";
            }
        };
        form.addEventListener("input", event => {
            if (numericFields.includes(event.target)) {
                const position = event.target.selectionStart;
                event.target.value = persianDigits(event.target.value);
                event.target.setSelectionRange(position, position);
            }
            update();
        });
        form.addEventListener("submit", event => event.preventDefault());
        form.addEventListener("change", event => {
            if (event.target.matches('[data-role="reinforcement1"]') && !event.target.value) {
                form.querySelector('[data-role="reinforcement1-percent"]').value = "0";
            }
            if (event.target.matches('[data-role="reinforcement2"]') && !event.target.value) {
                form.querySelector('[data-role="reinforcement2-percent"]').value = "0";
            }
            update();
        });
        update();
    })();
