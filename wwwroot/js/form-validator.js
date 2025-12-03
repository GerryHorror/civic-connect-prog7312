/**
 * Form Validation Enhancement
 * Real-time validation with visual feedback
 */

window.FormValidator = (() => {
    'use strict';

    /**
     * Add character counter to textarea or input
     * @param {HTMLElement} element - Input or textarea element
     * @param {number} maxLength - Maximum character length
     */
    function addCharacterCounter(element, maxLength) {
        if (!element) return;

        const currentLength = element.value.length;
        const counter = document.createElement('div');
        counter.className = 'form-counter';
        counter.innerHTML = `
            <span class="form-counter-text"></span>
            <span class="form-counter-value">${currentLength}/${maxLength}</span>
        `;

        element.parentNode.appendChild(counter);

        // Update counter on input
        element.addEventListener('input', () => {
            const length = element.value.length;
            const counterValue = counter.querySelector('.form-counter-value');
            counterValue.textContent = `${length}/${maxLength}`;

            // Color warning states
            if (length > maxLength * 0.9) {
                counterValue.className = 'form-counter-value counter-danger';
            } else if (length > maxLength * 0.75) {
                counterValue.className = 'form-counter-value counter-warning';
            } else {
                counterValue.className = 'form-counter-value';
            }
        });
    }

    /**
     * Add password strength indicator
     * @param {HTMLElement} passwordInput - Password input element
     */
    function addPasswordStrength(passwordInput) {
        if (!passwordInput) return;

        const strengthContainer = document.createElement('div');
        strengthContainer.innerHTML = `
            <div class="password-strength">
                <div class="password-strength-bar"></div>
            </div>
            <div class="password-strength-text"></div>
        `;

        passwordInput.parentNode.appendChild(strengthContainer);

        const strengthBar = strengthContainer.querySelector('.password-strength-bar');
        const strengthText = strengthContainer.querySelector('.password-strength-text');

        passwordInput.addEventListener('input', () => {
            const password = passwordInput.value;
            const strength = calculatePasswordStrength(password);

            strengthBar.className = `password-strength-bar strength-${strength.level}`;
            strengthText.className = `password-strength-text strength-${strength.level}`;
            strengthText.textContent = strength.text;
        });
    }

    /**
     * Calculates password strength based on multiple security criteria.
     * Scoring system (5 conditions, each adds 1 point):
     * 1. Length ≥ 8 characters (+1 point)
     * 2. Length ≥ 12 characters (+1 additional point)
     * 3. Mixed case (both lowercase and uppercase) (+1 point)
     * 4. Contains digits (+1 point)
     * 5. Contains special characters (!@#$%^&* etc.) (+1 point)
     *
     * Strength thresholds:
     * - Score ≤ 2: Weak (insufficient security criteria met)
     * - Score 3-4: Medium (meets most but not all criteria)
     * - Score 5: Strong (meets all security criteria)
     *
     * Security rationale: Combines multiple character types to increase entropy
     * and resistance to brute-force and dictionary attacks.
     *
     * @param {string} password - Password string to evaluate
     * @returns {Object} Strength level ('weak'|'medium'|'strong') and display text
     */
    function calculatePasswordStrength(password) {
        if (!password) {
            return { level: 'weak', text: '' };
        }

        let score = 0;

        // Length criteria: rewards longer passwords (higher entropy)
        if (password.length >= 8) score++;   // Minimum recommended length
        if (password.length >= 12) score++;  // Preferred length for strong passwords

        // Mixed case: prevents simple lowercase-only dictionary attacks
        if (/[a-z]/.test(password) && /[A-Z]/.test(password)) score++;

        // Numeric characters: adds numeric space to character set
        if (/\d/.test(password)) score++;

        // Special characters: significantly increases character set size
        if (/[^A-Za-z0-9]/.test(password)) score++;

        // Map score to strength levels
        if (score <= 2) {
            return { level: 'weak', text: 'Weak password' };
        } else if (score <= 4) {
            return { level: 'medium', text: 'Medium strength' };
        } else {
            return { level: 'strong', text: 'Strong password' };
        }
    }

    /**
     * Validate email format
     * @param {string} email - Email string
     * @returns {boolean} Valid or not
     */
    function isValidEmail(email) {
        const re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        return re.test(email);
    }

    /**
     * Add real-time validation to input
     * @param {HTMLElement} input - Input element
     * @param {Function} validationFn - Validation function
     * @param {string} errorMessage - Error message to show
     */
    function addRealTimeValidation(input, validationFn, errorMessage) {
        if (!input) return;

        let feedbackElement = input.parentNode.querySelector('.invalid-feedback');

        if (!feedbackElement) {
            feedbackElement = document.createElement('div');
            feedbackElement.className = 'invalid-feedback';
            input.parentNode.appendChild(feedbackElement);
        }

        // Validate on blur
        input.addEventListener('blur', () => {
            const value = input.value.trim();

            if (!value) {
                input.classList.remove('is-valid', 'is-invalid');
                return;
            }

            if (validationFn(value)) {
                input.classList.remove('is-invalid');
                input.classList.add('is-valid');
            } else {
                input.classList.remove('is-valid');
                input.classList.add('is-invalid');
                feedbackElement.textContent = errorMessage;
            }
        });

        // Clear validation on focus
        input.addEventListener('focus', () => {
            input.classList.remove('is-valid', 'is-invalid');
        });
    }

    /**
     * Shake form on validation failure
     * @param {HTMLElement} form - Form element
     */
    function shakeForm(form) {
        if (!form) return;

        form.classList.add('form-shake');
        setTimeout(() => {
            form.classList.remove('form-shake');
        }, 500);
    }

    /**
     * Set form submitting state
     * @param {HTMLElement} form - Form element
     * @param {boolean} submitting - Submitting state
     */
    function setFormSubmitting(form, submitting) {
        if (!form) return;

        if (submitting) {
            form.classList.add('form-submitting');

            // Disable all inputs and buttons
            const inputs = form.querySelectorAll('input, select, textarea, button');
            inputs.forEach(input => {
                input.dataset.wasDisabled = input.disabled;
                input.disabled = true;
            });
        } else {
            form.classList.remove('form-submitting');

            // Restore disabled state
            const inputs = form.querySelectorAll('input, select, textarea, button');
            inputs.forEach(input => {
                if (input.dataset.wasDisabled === 'false') {
                    input.disabled = false;
                }
                delete input.dataset.wasDisabled;
            });
        }
    }

    /**
     * Initialize form with enhanced validation
     * @param {HTMLElement|string} form - Form element or selector
     * @param {Object} options - Configuration options
     */
    function enhanceForm(form, options = {}) {
        const formElement = typeof form === 'string' ? document.querySelector(form) : form;
        if (!formElement) return;

        const {
            realTimeValidation = true,
            shakeOnError = true,
            showToastOnSuccess = true,
            showToastOnError = true
        } = options;

        // Add character counters to textareas with maxlength
        const textareas = formElement.querySelectorAll('textarea[maxlength]');
        textareas.forEach(textarea => {
            const maxLength = parseInt(textarea.getAttribute('maxlength'));
            addCharacterCounter(textarea, maxLength);
        });

        // Add password strength indicators
        const passwordInputs = formElement.querySelectorAll('input[type="password"]');
        passwordInputs.forEach(input => {
            // Only add to password fields, not confirm password
            if (!input.name.includes('confirm') && !input.id.includes('confirm')) {
                addPasswordStrength(input);
            }
        });

        // Add real-time validation for emails
        if (realTimeValidation) {
            const emailInputs = formElement.querySelectorAll('input[type="email"]');
            emailInputs.forEach(input => {
                addRealTimeValidation(input, isValidEmail, 'Please enter a valid email address');
            });
        }

        // Handle form submission
        formElement.addEventListener('submit', async (e) => {
            // If form is invalid
            if (!formElement.checkValidity()) {
                e.preventDefault();
                e.stopPropagation();

                formElement.classList.add('was-validated');

                if (shakeOnError) {
                    shakeForm(formElement);
                }

                if (showToastOnError && window.Toast) {
                    Toast.error({
                        title: 'Validation Error',
                        message: 'Please check the form and correct any errors'
                    });
                }

                // Focus first invalid field
                const firstInvalid = formElement.querySelector(':invalid');
                if (firstInvalid) {
                    firstInvalid.focus();
                }

                return false;
            }
        });

        formElement.dataset.enhanced = 'true';
    }

    /**
     * Auto-enhance all forms on page
     */
    function enhanceAllForms() {
        const forms = document.querySelectorAll('form:not([data-enhanced="true"])');
        forms.forEach(form => enhanceForm(form));
    }

    // Auto-enhance forms on page load
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', enhanceAllForms);
    } else {
        enhanceAllForms();
    }

    // Public API
    return {
        enhanceForm,
        enhanceAllForms,
        addCharacterCounter,
        addPasswordStrength,
        addRealTimeValidation,
        shakeForm,
        setFormSubmitting,
        isValidEmail
    };
})();

// Make it globally accessible
if (typeof module !== 'undefined' && module.exports) {
    module.exports = FormValidator;
}
