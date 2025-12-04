// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.


function enableTableSearch(searchBoxId, tableId) {
    const rows = Array.from(document.querySelectorAll(`#${tableId} tbody tr`));
    const items = rows.map(r => ({ text: r.innerText.trim(), row: r }));

    const fuse = new Fuse(items, { keys: ["text"], threshold: 0.4 });

    document.getElementById(searchBoxId).addEventListener("input", function () {
        const query = this.value.trim();
        if (!query) {
            rows.forEach(r => r.style.display = "");
            return;
        }

        const results = fuse.search(query).map(r => r.item);
        rows.forEach(r => r.style.display = "none");
        results.forEach(r => r.row.style.display = "");
    });
}

