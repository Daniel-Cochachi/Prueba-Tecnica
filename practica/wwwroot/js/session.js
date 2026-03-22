// 
(function () {
    const TIMEOUT_WARNING = 2 * 60 * 1000; // 19 minutos - mostrar modal
    const COUNTDOWN_SECONDS = 60; // 1

    let inactivityTimer;
    let countdownInterval;
    let countdownValue = COUNTDOWN_SECONDS;
    let modal;

    function init() {
        modal = new bootstrap.Modal(document.getElementById('sessionModal'));
        resetTimer();

        // Eventos de actividad del usuario
        ['mousemove', 'keypress', 'click', 'scroll', 'touchstart'].forEach(event => {
            document.addEventListener(event, resetTimer, { passive: true });
        });
    }

    function resetTimer() {
        clearTimeout(inactivityTimer);
        inactivityTimer = setTimeout(showWarning, TIMEOUT_WARNING);
    }

    function showWarning() {
        countdownValue = COUNTDOWN_SECONDS;
        updateCountdown();
        modal.show();

        countdownInterval = setInterval(function () {
            countdownValue--;
            updateCountdown();

            if (countdownValue <= 0) {
                clearInterval(countdownInterval);
                modal.hide();
                // Redirigir al logout por expiración
                window.location.href = '/Account/Logout?reason=expired';
            }
        }, 1000);
    }

    function updateCountdown() {
        const el = document.getElementById('countdown');
        if (el) el.textContent = countdownValue;
    }

    // Función global para extender sesión
    window.extenderSesion = function () {
        clearInterval(countdownInterval);
        modal.hide();
        resetTimer();

        // Hacer un ping al servidor para extender la cookie
        fetch('/Perfil', { method: 'GET', credentials: 'same-origin' })
            .catch(() => { });
    };

    // Inicializar cuando el DOM esté listo
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
})();
