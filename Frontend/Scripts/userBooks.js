
    $(document).ready(function () {
            const urlParams = new URLSearchParams(window.location.search);
    const userId = urlParams.get('userId');

    console.log("Fetched userId:", userId);

    function fetchBooksByUserId(userId) {
        let api = `https://localhost:7028/api/Users/GetBooksWishList/${userId}`;
    console.log("API URL:", api);

    ajaxCall("GET", api, "", getBooksByUserIdSCB, getBooksByUserIdECB);

    function getBooksByUserIdSCB(books) {
        console.log("Books fetched from API:", books);

    if (!books || books.length === 0) {
        document.querySelector('#booksTable tbody').innerHTML = "<tr><td colspan='6'>No books found for this user.</td></tr>";
                    } else {
        let tableBody = '';
                        books.forEach(book => {
        console.log("Processing book:", book); 
    tableBody += `
    <tr>
        <td>${book.id}</td>
        <td>${book.title}</td>
        <td>${book.authors}</td>
        <td>${book.pageCount}</td>
        <td>${book.price}</td>
    </tr>`;
                        });
    document.querySelector('#booksTable tbody').innerHTML = tableBody;
                    }
                }

    function getBooksByUserIdECB(err) {
        console.error("Error fetching books for user:", err);
    document.querySelector('#booksTable tbody').innerHTML = "<tr><td colspan='6'>Error fetching books.</td></tr>";
                }
            }

    fetchBooksByUserId(userId);
        });


