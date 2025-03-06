// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

document.addEventListener("DOMContentLoaded", function () {
    let alertBox = document.getElementById("alert-container");
    if (alertBox) {
        // Set initial opacity and position
        alertBox.style.opacity = "0";
        alertBox.style.transition = "opacity 0.5s ease-in-out, transform 0.5s ease-in-out";
        alertBox.style.transform = "translateY(-10px)"; // Moves it slightly up

        // Slide in effect
        setTimeout(() => {
            alertBox.style.opacity = "1";
            alertBox.style.transform = "translateY(0)";
        }, 100);

        // Slide out effect after 3 seconds
        setTimeout(() => {
            alertBox.style.opacity = "0";
            alertBox.style.transform = "translateY(-10px)";
            setTimeout(() => {
                alertBox.style.display = "none";
            }, 500);
        }, 3000);
    }
});



