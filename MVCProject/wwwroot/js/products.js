const loadButton = document.getElementById("loadProducts");
const searchInput = document.getElementById("searchInput");
const productsTable = document.getElementById("productsTable");

loadButton.addEventListener("click", async function () {

    try {

        loadButton.disabled = true;
        loadButton.textContent = "loading...";
        const searchValue = searchInput.value;

        const url = `/Products/Search?name=${encodeURIComponent(searchValue)}`;

        const response = await fetch(url);

        if (!response.ok) {
            throw new Error("Search failed");
        }

        const products = await response.json();

        productsTable.replaceChildren();

        products.forEach(product => {
            const row = document.createElement("tr");

            const idCell = document.createElement("td");
            idCell.textContent = product.id;

            const nameCell = document.createElement("td");
            nameCell.textContent = product.name;

            const priceCell = document.createElement("td");
            priceCell.textContent = product.price;

            row.append(idCell, nameCell, priceCell);

            productsTable.appendChild(row);
        })

    } catch (error) {
        console.log(error)
        alert("Error loading products!");
    }
    finally {
        loadButton.disabled = false;
        loadButton.textContent = "Load Products";
    }
});

// const form = document.getElementById("productForm");

// form.addEventListener("submit", async function (event) {

//     event.preventDefault();

//     const token = form.querySelector(
//         'input[name="__RequestVerificationToken"]'
//     ).value;

//     const formData = new FormData(form);

//     try {

//         const response = await fetch("/Products/Create", {
//             method: "POST",
//             headers: {
//                 "RequestVerificationToken": token
//             },
//             body: formData
//         });

//         if (!response.ok) {
//             throw new Error("Failed to save product");
//         }

//         alert("Product saved successfully!");

//     }
//     catch (error) {

//         console.error(error);
//         alert(error.message);

//     }

// });