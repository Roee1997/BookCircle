$(document).ready(function () {
    // Function to get query parameter from URL
    function getQueryParameter(name) {
        const urlParams = new URLSearchParams(window.location.search);
        return urlParams.get(name);
    }

    // Get book ID from URL
    const bookId = getQueryParameter('id');
    if (bookId) {
        fetchBookDetails(bookId); // Fetch book details by ID
    } else {
        console.error('Book ID not found in URL');
    }

    // Function to check if value is null and replace it
    function checkValue(value) {
        if (typeof value !== 'string') {
            value = value ? value.toString() : '';
        }
        return value.toLowerCase() !== "null" ? value : "Information not available";
    }

    //display book details
    function displayBookDetails(book) {
        const bookDetailsContainer = $('#bookDetailsContainer');
        bookDetailsContainer.empty();

        const title = checkValue(book.title);
        const authors = checkValue(book.authors);
        const publisher = checkValue(book.publisher);
        const publishDate = checkValue(book.publishDate);
        const description = checkValue(book.description);
        const imageReference = book.imageReference ? book.imageReference : "https://via.placeholder.com/150";
        const categories = checkValue(book.categories);
        const language = checkValue(book.language);
        const pageCount = checkValue(book.pageCount);
        const isEbook = book.isEbook ? "Yes" : "No";

        const bookDetails = `
                    <div class="row">
                        <div class="col-md-4">
                            <img src="${imageReference}" class="img-fluid" alt="${title}">
                        </div>
                        <div class="col-md-8">
                            <h2>${title}</h2>
                            <p><strong>Authors:</strong> ${authors}</p>
                            <p><strong>Publisher:</strong> ${publisher}</p>
                            <p><strong>Publish Date:</strong> ${publishDate}</p>
                            <p><strong>Categories:</strong> ${categories}</p>
                            <p><strong>Language:</strong> ${language}</p>
                            <p><strong>Page Count:</strong> ${pageCount}</p>
                            <p><strong>Ebook:</strong> ${isEbook}</p>
                            <p><strong>Description:</strong> ${description}</p>
                        </div>
                    </div>
                `;
        bookDetailsContainer.append(bookDetails);
    }

    // fetch book details by ID from the database
    function fetchBookDetails(bookId) {
        console.log(bookId);
        let api = `https://localhost:7028/api/Books/GetBookByID${bookId}`;
        ajaxCall("GET", api, "", getBookSuccess, getBookError);

        function getBookSuccess(succ) {
            console.log(succ);
            displayBookDetails(succ);
        }

        function getBookError(err) {
            console.error(err);
        }
    }

    // Back Button Functionality
    $('#backButton').click(function () {
        const previousPage = localStorage.getItem('previousPage');
        if (previousPage) {
            window.location.href = previousPage; // Navigate back to the previous page
        } else {
            window.location.href = 'HomePage.html'; // Default fallback if previous page is not found
        }
    });
});