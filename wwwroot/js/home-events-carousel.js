// Home Events Carousel
(function() {
    'use strict';

    const carousel = document.getElementById('eventsCarousel');
    const prevBtn = document.getElementById('carouselPrev');
    const nextBtn = document.getElementById('carouselNext');
    const dotsContainer = document.getElementById('carouselDots');

    if (!carousel) return;

    const cards = carousel.querySelectorAll('.event-card-featured');
    const dots = dotsContainer ? dotsContainer.querySelectorAll('.carousel-indicator') : [];

    let currentIndex = 0;
    let autoPlayInterval;
    const autoPlayDelay = 5000; // 5 seconds

    // Navigate to a specific slide
    function goToSlide(index) {
        if (index < 0) {
            currentIndex = cards.length - 1;
        } else if (index >= cards.length) {
            currentIndex = 0;
        } else {
            currentIndex = index;
        }

        // Scroll to the current card
        const scrollAmount = currentIndex * (cards[0].offsetWidth + 24); // 24px is the gap
        carousel.scrollTo({
            left: scrollAmount,
            behavior: 'smooth'
        });

        // Update dots
        updateDots();
    }

    // Update active dot
    function updateDots() {
        dots.forEach((dot, index) => {
            if (index === currentIndex) {
                dot.classList.add('active');
            } else {
                dot.classList.remove('active');
            }
        });
    }

    // Navigate to previous slide
    function prevSlide() {
        goToSlide(currentIndex - 1);
        resetAutoPlay();
    }

    // Navigate to next slide
    function nextSlide() {
        goToSlide(currentIndex + 1);
        resetAutoPlay();
    }

    // Start auto-play
    function startAutoPlay() {
        if (cards.length <= 1) return;

        autoPlayInterval = setInterval(() => {
            nextSlide();
        }, autoPlayDelay);
    }

    // Stop auto-play
    function stopAutoPlay() {
        if (autoPlayInterval) {
            clearInterval(autoPlayInterval);
        }
    }

    // Reset auto-play (stop and start again)
    function resetAutoPlay() {
        stopAutoPlay();
        startAutoPlay();
    }

    // Event listeners
    if (prevBtn) {
        prevBtn.addEventListener('click', prevSlide);
    }

    if (nextBtn) {
        nextBtn.addEventListener('click', nextSlide);
    }

    // Dot click handlers
    dots.forEach((dot, index) => {
        dot.addEventListener('click', () => {
            goToSlide(index);
            resetAutoPlay();
        });
    });

    // Pause on hover
    carousel.addEventListener('mouseenter', stopAutoPlay);
    carousel.addEventListener('mouseleave', startAutoPlay);

    // Keyboard navigation
    document.addEventListener('keydown', (e) => {
        if (!carousel.matches(':hover')) return;

        if (e.key === 'ArrowLeft') {
            prevSlide();
        } else if (e.key === 'ArrowRight') {
            nextSlide();
        }
    });

    // Touch/swipe support for mobile
    let touchStartX = 0;
    let touchEndX = 0;

    carousel.addEventListener('touchstart', (e) => {
        touchStartX = e.changedTouches[0].screenX;
        stopAutoPlay();
    });

    carousel.addEventListener('touchend', (e) => {
        touchEndX = e.changedTouches[0].screenX;
        handleSwipe();
        startAutoPlay();
    });

    function handleSwipe() {
        const swipeThreshold = 50;
        const diff = touchStartX - touchEndX;

        if (Math.abs(diff) > swipeThreshold) {
            if (diff > 0) {
                // Swipe left - go to next
                nextSlide();
            } else {
                // Swipe right - go to previous
                prevSlide();
            }
        }
    }

    // Initialize
    updateDots();
    startAutoPlay();

    // Cleanup on page unload
    window.addEventListener('beforeunload', stopAutoPlay);
})();
