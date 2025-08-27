document.addEventListener('DOMContentLoaded', function () {
    // Start Date input'una Flatpickr ekle
    flatpickr("#startDate", {
        dateFormat: "d.m.Y", // Hedefteki "gg.aa.yyyy" formatına benzer
        locale: "tr" // Türkçe lokalizasyon için
        // Diğer seçenekler: https://flatpickr.js.org/options/
    });

    // End Date input'una Flatpickr ekle
    flatpickr("#endDate", {
        dateFormat: "d.m.Y",
        locale: "tr"
    });
});