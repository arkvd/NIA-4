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

function exportFilteredData() {
    console.log("Export button clicked! ✅");

    // ✅ Get values from filter inputs
    var searchQuery = document.querySelector('[name="SearchString"]')?.value.trim() || '';
    var department = document.querySelector('[name="ContactDepartment"]')?.value.trim() || '';
    var emailType = document.querySelector('[name="ContactEmailTypeID"]')?.value.trim() || '';

    // ✅ Build correct query string (matching controller parameters)
    var queryParams = new URLSearchParams({
        SearchString: searchQuery,
        ContactDepartment: department,
        ContactEmailTypeID: emailType
    });

    var exportUrl = `/Contact/Download?${queryParams.toString()}`;
    console.log("Redirecting to:", exportUrl);

    window.location.href = exportUrl;
}

// ✅ Attach event listener to Excel Button
document.addEventListener("DOMContentLoaded", function () {
    var exportBtn = document.getElementById('exportExcelBtn');
    if (exportBtn) {
        console.log("Export Button Found! ✅");
        exportBtn.addEventListener('click', function (event) {
            event.preventDefault();
            exportFilteredData();
        });
    } else {
        console.error("❌ Export Button NOT Found!");
    }
});




