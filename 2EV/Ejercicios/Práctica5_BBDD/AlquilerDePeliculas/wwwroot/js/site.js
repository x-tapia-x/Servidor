// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

document.addEventListener("DOMContentLoaded", function () {
    // Selecciona todas las alertas de Bootstrap visibles en la página
    const alertas = document.querySelectorAll('.alert');

    alertas.forEach(function (alerta) {
        // Espera 4000 ms (4 segundos) y inicia el desvanecimiento
        setTimeout(function () {
            alerta.classList.remove('show'); // Activa la animación 'fade' de Bootstrap

            // Cuando termina la transición CSS (300ms), elimina el elemento del HTML
            setTimeout(function () {
                alerta.remove();
            }, 300);
        }, 4000); // <-- Cambia 4000 por 3000 (3s) o 5000 (5s) según prefieras
    });
});