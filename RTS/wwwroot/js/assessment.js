(() => {
                const form = document.querySelector('[data-assessment-form]');
                if (!form) return;
                const steps = [...form.querySelectorAll('[data-assessment-step]')];
                const progress = form.querySelector('[data-assessment-progress]');
                const title = form.querySelector('[data-assessment-step-title]');
                const progressBar = form.querySelector('[data-assessment-progress-bar]');
                let activeIndex = 0;
                const validateStep = step => {
                    const invalid = [...step.querySelectorAll('input, select, textarea')].find(input => !input.checkValidity());
                    if (!invalid) return true;
                    invalid.reportValidity();
                    return false;
                };

                const showStep = (index) => {
                    activeIndex = Math.max(0, Math.min(index, steps.length - 1));
                    steps.forEach((step, stepIndex) => {
                        step.hidden = stepIndex !== activeIndex;
                        step.querySelectorAll('[data-step-required]').forEach(input => input.required = stepIndex === activeIndex);
                        const radioGroups = new Map();
                        step.querySelectorAll('[data-assessment-radio]').forEach(input => {
                            const key = input.dataset.assessmentRadio;
                            if (!radioGroups.has(key)) radioGroups.set(key, input);
                            input.required = stepIndex === activeIndex && radioGroups.get(key) === input;
                        });
                    });
                    progress.textContent = `مرحله ${activeIndex + 1} از ${steps.length}`;
                    title.textContent = steps[activeIndex].dataset.stepTitle;
                    progressBar.max = steps.length;
                    progressBar.value = activeIndex + 1;
                };

                form.querySelectorAll('[data-assessment-next]').forEach(button => button.addEventListener('click', () => {
                    const step = steps[activeIndex];
                    if (!validateStep(step)) return;
                    showStep(activeIndex + 1);
                    steps[activeIndex].querySelector('input, select, button')?.focus();
                }));

                form.querySelectorAll('[data-assessment-back]').forEach(button => button.addEventListener('click', () => showStep(activeIndex - 1)));

                form.addEventListener('submit', event => {
                    for (let index = 0; index < steps.length; index++) {
                        showStep(index);
                        if (!validateStep(steps[index])) {
                            event.preventDefault();
                            return;
                        }
                    }
                });

                showStep(0);
            })();
