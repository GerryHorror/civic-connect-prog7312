/**
 * Issue Create Form - Interactive Validation and Progress Tracking
 */
(() => {
    'use strict';

    // ========== DOM Element References ==========
    const elements = {
        location: document.getElementById('Location'),
        category: document.getElementById('Category'),
        description: document.getElementById('Description'),
        file: document.getElementById('File'),
        form: document.getElementById('issueCreateForm'),
        submitBtn: document.getElementById('submitBtn'),
        locationCount: document.getElementById('locationCount'),
        descriptionCount: document.getElementById('descriptionCount'),
        stepper: document.getElementById('stepper'),
        progressBar: document.getElementById('createProgress'),
        progressLabel: document.getElementById('progressLabel'),
        fileError: document.getElementById('fileError')
    };

    // Get all step elements
    const steps = elements.stepper
        ? Array.from(elements.stepper.querySelectorAll('.cc-step'))
        : [];

    // ========== Configuration Constants ==========
    const CONFIG = {
        MAX_LOCATION_LENGTH: 200,
        MAX_DESCRIPTION_LENGTH: 2000,
        MAX_FILE_SIZE: 5 * 1024 * 1024, // 5 MB
        ALLOWED_FILE_TYPES: ['image/png', 'image/jpeg', 'application/pdf'],
        MIN_LOCATION_LENGTH: 3,
        MIN_DESCRIPTION_LENGTH: 10,
        PROGRESS_WEIGHTS: {
            location: 40,
            category: 30,
            description: 30
        }
    };

    // ========== Character Counter Functions ==========
    /**
     * Updates character count display for input fields
     * @param {HTMLElement} element - The input element
     * @param {HTMLElement} output - The output element for the counter
     * @param {number} maxLength - Maximum allowed length
     */
    function updateCharacterCount(element, output, maxLength) {
        if (!element || !output) return;

        const currentLength = (element.value || '').length;
        output.textContent = `${currentLength}/${maxLength}`;

        // Visual feedback for approaching limit
        if (currentLength > maxLength * 0.9) {
            output.style.color = 'var(--cc-secondary)';
        } else if (currentLength > maxLength * 0.95) {
            output.style.color = 'var(--cc-red)';
        } else {
            output.style.color = 'var(--cc-accent)';
        }
    }

    // ========== File Validation ==========
    /**
     * Validates the uploaded file against type and size constraints
     * @returns {boolean} True if file is valid or no file selected
     */
    function validateFile() {
        const fileInput = elements.file;
        const errorDisplay = elements.fileError;

        if (!fileInput || !errorDisplay) return true;
        if (!fileInput.files || fileInput.files.length === 0) {
            errorDisplay.textContent = '';
            return true;
        }

        const file = fileInput.files[0];

        // Validate file type
        if (!CONFIG.ALLOWED_FILE_TYPES.includes(file.type)) {
            errorDisplay.textContent = 'Only PNG, JPEG, or PDF files are allowed.';
            return false;
        }

        // Validate file size
        if (file.size > CONFIG.MAX_FILE_SIZE) {
            errorDisplay.textContent = `File is too large (max ${CONFIG.MAX_FILE_SIZE / 1024 / 1024} MB).`;
            return false;
        }

        // File is valid
        errorDisplay.textContent = '';
        return true;
    }

    // ========== Form Field Validation ==========
    /**
     * Checks if location field meets minimum requirements
     * @returns {boolean}
     */
    function isLocationValid() {
        return elements.location &&
               (elements.location.value || '').trim().length >= CONFIG.MIN_LOCATION_LENGTH;
    }

    /**
     * Checks if category is selected
     * @returns {boolean}
     */
    function isCategoryValid() {
        return elements.category && !!elements.category.value;
    }

    /**
     * Checks if description meets minimum requirements
     * @returns {boolean}
     */
    function isDescriptionValid() {
        return elements.description &&
               (elements.description.value || '').trim().length >= CONFIG.MIN_DESCRIPTION_LENGTH;
    }

    // ========== Progress Calculation ==========
    /**
     * Calculates overall form completion percentage
     * @returns {number} Completion percentage (0-100)
     */
    function calculateCompletion() {
        let completionPercentage = 0;

        if (isLocationValid()) {
            completionPercentage += CONFIG.PROGRESS_WEIGHTS.location;
        }
        if (isCategoryValid()) {
            completionPercentage += CONFIG.PROGRESS_WEIGHTS.category;
        }
        if (isDescriptionValid()) {
            completionPercentage += CONFIG.PROGRESS_WEIGHTS.description;
        }

        return Math.min(100, completionPercentage);
    }

    // ========== Step State Management ==========
    /**
     * Updates the visual state of the step indicator
     */
    function updateStepState() {
        if (steps.length < 3) return;

        const [step1, step2, step3] = steps;
        const locationComplete = isLocationValid();
        const detailsComplete = isCategoryValid() && isDescriptionValid();

        // Step 1: Location
        step1.classList.toggle('is-done', locationComplete);
        step1.classList.toggle('is-active', !locationComplete);

        // Step 2: Details (Category + Description)
        step2.classList.toggle('is-active', locationComplete && !detailsComplete);
        step2.classList.toggle('is-done', detailsComplete);

        // Step 3: Attach & Submit
        step3.classList.toggle('is-active', detailsComplete);
        step3.classList.toggle('is-done', false); // Never marked as done until submission
    }

    // ========== Progress Bar Rendering ==========
    /**
     * Updates the progress bar and label
     */
    function renderProgressBar() {
        const completion = calculateCompletion();
        const progressBar = elements.progressBar;
        const progressLabel = elements.progressLabel;

        if (progressBar) {
            progressBar.style.width = `${completion}%`;
            progressBar.setAttribute('aria-valuenow', String(completion));

            // Change color to green when 100% complete
            if (completion >= 100) {
                progressBar.style.background = 'linear-gradient(90deg, var(--cc-green), #059669)';
                progressBar.classList.add('complete');
            } else {
                progressBar.style.background = 'linear-gradient(90deg, var(--cc-primary), var(--cc-primary-light))';
                progressBar.classList.remove('complete');
            }
        }

        if (progressLabel) {
            progressLabel.textContent = `Completion: ${completion}%`;
        }
    }

    // ========== Main UI Update Function ==========
    /**
     * Updates all UI elements (counters, steps, progress)
     */
    function updateUI() {
        updateCharacterCount(
            elements.location,
            elements.locationCount,
            CONFIG.MAX_LOCATION_LENGTH
        );
        updateCharacterCount(
            elements.description,
            elements.descriptionCount,
            CONFIG.MAX_DESCRIPTION_LENGTH
        );
        updateStepState();
        renderProgressBar();
    }

    // ========== Event Listeners ==========
    /**
     * Attach input event listeners to form fields
     */
    function attachEventListeners() {
        // Track changes to main form fields
        [elements.location, elements.category, elements.description].forEach(element => {
            if (element) {
                element.addEventListener('input', updateUI);
            }
        });

        // Validate file on change
        if (elements.file) {
            elements.file.addEventListener('change', validateFile);
        }

        // Form submission handling
        if (elements.form) {
            elements.form.addEventListener('submit', handleFormSubmit);
        }
    }

    // ========== Form Submission Handler ==========
    /**
     * Handles form submission with validation and UI feedback
     * @param {Event} event - The submit event
     */
    function handleFormSubmit(event) {
        // Validate file before submission
        if (!validateFile()) {
            event.preventDefault();
            elements.file?.focus();
            return;
        }

        // Disable submit button to prevent double submission
        if (elements.submitBtn) {
            elements.submitBtn.disabled = true;
            elements.submitBtn.dataset.originalText = elements.submitBtn.textContent || 'Submit';
            elements.submitBtn.textContent = 'Submitting...';
        }
    }

    // ========== Initialization ==========
    /**
     * Initialize the form interactions
     */
    function init() {
        attachEventListeners();
        updateUI(); // Initial paint
    }

    // Run initialization when DOM is ready
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
})();
