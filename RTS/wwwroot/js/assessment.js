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
                    progress.textContent = `مرحله ${(activeIndex + 1).toLocaleString('fa-IR')} از ${steps.length.toLocaleString('fa-IR')}`;
                    title.textContent = steps[activeIndex].dataset.stepTitle;
                    progressBar.max = steps.length;
                    progressBar.value = activeIndex + 1;
                };

                const focusStep = () => {
                    const heading = steps[activeIndex].querySelector('h3');
                    if (heading) {
                        heading.tabIndex = -1;
                        heading.focus();
                    }
                };
                form.querySelectorAll('[data-assessment-next]').forEach(button => button.addEventListener('click', () => {
                    const step = steps[activeIndex];
                    if (!validateStep(step)) return;
                    showStep(activeIndex + 1);
                    focusStep();
                }));

                form.querySelectorAll('[data-assessment-back]').forEach(button => button.addEventListener('click', () => {
                    showStep(activeIndex - 1);
                    focusStep();
                }));

                form.addEventListener('submit', event => {
                    for (let index = 0; index < steps.length; index++) {
                        showStep(index);
                        if (!validateStep(steps[index])) {
                            event.preventDefault();
                            return;
                        }
                    }
                });

                const errorIndex = steps.findIndex(step => step.querySelector('.field-validation-error, .input-validation-error'));
                showStep(errorIndex < 0 ? 0 : errorIndex);
                if (errorIndex >= 0) steps[errorIndex].querySelector('.input-validation-error')?.focus();
            })();
