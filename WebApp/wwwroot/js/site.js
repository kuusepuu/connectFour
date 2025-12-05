// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.


function enableTableSearch(searchBoxId, tableId) {
    // Select all child items of the container (list-group-item divs)
    const rows = Array.from(document.querySelectorAll(`#${tableId} > .list-group-item`));
    const items = rows.map(r => ({ text: r.innerText.trim(), row: r }));

    const fuse = new Fuse(items, { keys: ["text"], threshold: 0.4 });

    document.getElementById(searchBoxId).addEventListener("input", function () {
        const query = this.value.trim();

        if (!query) {
            // Show all rows by removing the 'd-none' class if present
            rows.forEach(r => r.classList.remove('d-none'));
            return;
        }

        const results = fuse.search(query).map(r => r.item);

        // Hide ALL rows
        rows.forEach(r => r.classList.add('d-none'));

        // Show ONLY matches
        results.forEach(r => r.row.classList.remove('d-none'));
    });
}

// Simple test to verify Fuse is working
function testFuse() {
    const items = [
        { text: "Apple", value: 1 },
        { text: "Banana", value: 2 },
        { text: "Cherry", value: 3 }
    ];
    
    const fuse = new Fuse(items, { keys: ["text"], threshold: 0.4 });
    const results = fuse.search("app");
    console.log("Fuse test results:", results);
}
