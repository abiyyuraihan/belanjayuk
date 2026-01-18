function generateSlug(value) {
    return value
        .toLowerCase()
        .trim()
        .replace(/[^a-z0-9\s-]/g, '')
        .replace(/\s+/g, '-');
}

document.addEventListener("DOMContentLoaded", function () {
    const namaToko = document.getElementById("namaToko");
    const urlToko = document.getElementById("urlToko");

    if (!namaToko || !urlToko) return;

    namaToko.addEventListener("input", function () {
        if (!urlToko.dataset.edited) {
            urlToko.value = generateSlug(namaToko.value);
        }
    });

    urlToko.addEventListener("input", function () {
        urlToko.dataset.edited = "true";
    });
});
