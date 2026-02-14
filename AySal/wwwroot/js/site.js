// Site.js - S&A Flix
document.addEventListener('DOMContentLoaded', function () {
    // Initialiser les compteurs
    initCounters();

    // Initialiser les effets de carte
    initCardEffects();

    // Initialiser les boutons de thème
    initThemeButtons();
});

function initCounters() {
    const counters = document.querySelectorAll('.counter');
    counters.forEach(counter => {
        const target = parseInt(counter.textContent.replace(/,/g, '')) || 0;
        if (target > 0) {
            animateCounter(counter, target, 2000);
        }
    });
}

function animateCounter(element, target, duration) {
    let start = 0;
    const increment = target / (duration / 16);
    const timer = setInterval(() => {
        start += increment;
        if (start >= target) {
            element.textContent = target.toLocaleString();
            clearInterval(timer);
        } else {
            element.textContent = Math.floor(start).toLocaleString();
        }
    }, 16);
}

function initCardEffects() {
    const cards = document.querySelectorAll('.glass-card');
    cards.forEach(card => {
        card.addEventListener('mouseenter', () => {
            card.style.transform = 'translateY(-10px) scale(1.02)';
        });

        card.addEventListener('mouseleave', () => {
            card.style.transform = 'translateY(0) scale(1)';
        });
    });
}

function initThemeButtons() {
    // Salma Theme
    document.querySelectorAll('.btn-salma').forEach(btn => {
        btn.addEventListener('click', function (e) {
            if (!this.getAttribute('href')) {
                e.preventDefault();
                setTheme('salma');
            }
        });
    });

    // Aymane Theme
    document.querySelectorAll('.btn-aymane').forEach(btn => {
        btn.addEventListener('click', function (e) {
            if (!this.getAttribute('href')) {
                e.preventDefault();
                setTheme('aymane');
            }
        });
    });
}

function setTheme(theme) {
    document.body.className = 'animated-bg';

    if (theme === 'salma') {
        document.body.classList.add('salma-theme-active');
        showNotification('Salma\'s Vision activated!', 'salma');
    } else if (theme === 'aymane') {
        document.body.classList.add('aymane-theme-active');
        showNotification('Aymane\'s Vision activated!', 'aymane');
    } else {
        document.body.classList.add('dual-theme-active');
        showNotification('Dual Vision activated!', 'dual');
    }

    // Sauvegarder le thème
    localStorage.setItem('sa-theme', theme);
}

function showNotification(message, type) {
    // Créer une notification simple
    const notification = document.createElement('div');
    notification.className = `notification ${type}-notification`;
    notification.innerHTML = `
        <div class="notification-content">
            <strong>${message}</strong>
        </div>
    `;

    document.body.appendChild(notification);

    // Supprimer après 3 secondes
    setTimeout(() => {
        notification.remove();
    }, 3000);
}