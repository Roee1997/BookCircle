$(document).ready(function () {
    // Function to display authors
    function displayAuthors(authors) {
        const authorsContainer = $('#authorsContainer');
        authorsContainer.empty();

        authors.forEach((author) => {
            const formattedDate = author.dateOfBirth.split(' ')[0];
            const authorCard = `
                <div class="col-lg-3 col-md-4 col-sm-6 mb-4">
                    <div class="card h-100" data-id="${author.id}">
                        <div class="card-body">
                            <h5 class="card-title">Name: ${author.name}</h5>
                            <h5 class="card-title">Gender: ${author.gender}</h5>
                            <h5 class="card-title">Nationality: ${author.nationality}</h5>
                            <h5 class="card-title">Birth Date: ${formattedDate}</h5>
                            <button class="btn btn-primary show-books" data-id="${author.id}">Click To Show Books</button>
                        </div>
                    </div>
                </div>
            `;
            authorsContainer.append(authorCard);
        });

        // Event listener for show books button
        $('.show-books').on('click', function (event) {
            event.stopPropagation(); // Prevent the event from propagating to the card click event
            const authorId = $(this).data('id');
            console.log("Author ID clicked: " + authorId);
            localStorage.setItem('previousPage', window.location.href); // Save the current page URL before navigating
            fetchBooksByAuthor(authorId);
        });
    }

    // Function to display books by author
    function displayBooks(books) {
        const booksContainer = $('#booksContainer');
        booksContainer.empty();

        // Add the "Go back to Authors" button
        const backButton = `
            <div class="col-12 mb-4">
                <button id="backToAuthorsBtn" class="btn btn-secondary">Go back to Authors</button>
            </div>
        `;
        booksContainer.append(backButton);

        // Check if books array exists and has items
        if (!books || books.length === 0) {
            // Display user-friendly message when no books found
            const noBooksMessage = `
                <div class="col-12">
                    <div class="alert alert-info text-center" role="alert">
                        <h4 class="alert-heading">No Books Found</h4>
                        <p>This author currently has no books available in our system.</p>
                        <hr>
                        <p class="mb-0">Please check back later or browse other authors.</p>
                    </div>
                </div>
            `;
            booksContainer.append(noBooksMessage);
        } else {
            // Display the books (only if books array has items)
            books.forEach((book) => {
                const bookCard = `
                    <div class="col-lg-3 col-md-4 col-sm-6 mb-4">
                        <div class="card h-100" data-id="${book.id}">
                            <img src="${book.imageReference}" class="card-img-top" alt="${book.title}">
                            <div class="card-body">
                                <h5 class="card-title">${book.title}</h5>
                                <p class="card-text"><strong>Authors:</strong> ${book.authors}</p>
                                <p class="card-text"><strong>Price:</strong> $${book.price}</p>
                            </div>
                        </div>
                    </div>
                `;
                booksContainer.append(bookCard);
            });

            // Event listener for book cards to navigate to the book details page
            // (Only attach if books exist)
            $('.card.h-100').on('click', function () {
                const bookId = $(this).data('id');
                localStorage.setItem('previousPage', window.location.href); // Save the current page URL before navigating
                window.location.href = `bookDetails.html?id=${bookId}`;
            });
        }

        // Show the books div and hide the authors div
        $('#authorsContainer').hide();
        $('#booksContainer').show();

        // Add event listener for the back button
        $('#backToAuthorsBtn').on('click', function () {
            $('#booksContainer').hide();
            $('#authorsContainer').show();
        });
    }

    // Function to fetch books by author
    function fetchBooksByAuthor(authorId) {
        let api = `https://localhost:7028/api/Authors/GetBooksByAuthor/${authorId}`;
        console.log("Fetching books for author ID: " + authorId);
        ajaxCall("GET", api, "", function (books) {
            displayBooks(books);
        }, function (error) {
            console.error("Error fetching books:", error);
        });
    }

    // Fetch and display authors
    function fetchAuthors() {
        let api = `https://localhost:7028/api/Authors`;
        console.log("Fetching authors...");
        ajaxCall("GET", api, "", function (authors) {
            displayAuthors(authors);
        }, function (error) {
            console.error("Error fetching authors:", error);
        });
    }

    // Initialize the page by fetching authors
    fetchAuthors();
});
