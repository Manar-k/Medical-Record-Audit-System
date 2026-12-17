document.addEventListener('DOMContentLoaded', function () {
    flatpickr("#assignedDate", {
        dateFormat: "d/m/Y",
        altInput: true,
        altFormat: "d/m/Y",
        allowInput: true,
    });
});