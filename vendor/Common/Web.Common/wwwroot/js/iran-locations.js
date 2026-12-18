(() => {
    for (const widget of document.querySelectorAll('[data-iran-location]:not([data-initialized])')) {
        widget.dataset.initialized = 'true';
        const province = widget.querySelector('[data-location-province]');
        const city = widget.querySelector('[data-location-city]');
        const options = [...city.options].slice(1);
        const update = current => {
            city.length = 1;
            for (const option of options) {
                if (option.dataset.province === province.value) city.add(option);
            }
            city.value = current;
            if (city.selectedIndex < 0) city.selectedIndex = 0;
        };
        update(city.value);
        province.addEventListener('change', () => update(''));
    }
})();
