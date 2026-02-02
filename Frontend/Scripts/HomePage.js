$(document).ready(function () {
    // Function to display book details
    function displayBooks(books) {
        const booksContainer = $('#booksContainer');
        booksContainer.empty();

        books.forEach((book) => {
            if (book.isActive == 1) { // Check if the book is active
                const editionType = book.isEbook ? 'Digital Edition' : 'Physical Edition';

                // Fetch the average rating for each book
                $.ajax({
                    url: `https://localhost:7028/api/booksRating/getBookRating/${book.id}`,
                    method: 'GET',
                    success: function (averageRating) {
                        const bookCard = `
                            <div class="col-lg-3 col-md-4 col-sm-6 mb-4">
                                <div class="card h-100" data-id="${book.id}">
                                    <img src="${book.imageReference}" class="card-img-top" alt="${book.title}">
                                    <div class="card-body">
                                        <h5 class="card-title">${book.title}</h5>
                                        <p class="card-text"><strong>Authors:</strong> ${book.authors}</p>
                                        <p class="card-text"><strong>Edition:</strong> ${editionType}</p>
                                        <p class="card-text"><strong>Price:</strong> $${book.price}</p>
                                        <p class="card-text"><strong>Rating:</strong> <span class="average-rating">${averageRating.toFixed(1)}</span> / 5</p>
                                        <div class="rating" data-book-id="${book.id}">
                                            <span class="star" data-value="1">&#9733;</span>
                                            <span class="star" data-value="2">&#9733;</span>
                                            <span class="star" data-value="3">&#9733;</span>
                                            <span class="star" data-value="4">&#9733;</span>
                                            <span class="star" data-value="5">&#9733;</span>
                                        </div>
                                        <button class="btn btn-primary add-to-wishlist" data-id="${book.id}" data-is-ebook="${book.isEbook}">Add To Wish List</button>
                                    </div>
                                </div>
                            </div>
                        `;
                        booksContainer.append(bookCard);

                        // Highlight stars based on the average rating
                        highlightStars(book.id, averageRating);
                    },
                    error: function (error) {
                        console.error('Error fetching rating:', error);
                    }
                });
            }
        });

        // Event listener for book cards to navigate to the book details page
        $(document).on('click', '.card.h-100', function () {
            const bookId = $(this).data('id');
            localStorage.setItem('previousPage', window.location.href); // Save the current page URL before navigating
            window.location.href = `bookDetails.html?id=${bookId}`;
        });

        // Prevent click event from getting into the book details page
        $(document).on('click', '.star, .add-to-wishlist', function (event) {
            event.stopPropagation();
        });
    }

    // fetch books from the DB
    function fetchBooks() {
        let api = 'https://localhost:7028/api/Books';
        ajaxCall("GET", api, "", getBooksSuccess, getBooksError);

        function getBooksSuccess(succ) {
            console.log(succ);
            displayBooks(succ);
            populateDatalists(succ);
        }

        function getBooksError(err) {
            console.error(err);
        }
    }

    //fetch top-rated books from the API
    function fetchTopRatedBooks() {
        let api = 'https://localhost:7028/api/booksRating/GetTopRatedBooks';
        ajaxCall("GET", api, "", getTopRatedBooksSuccess, getTopRatedBooksError);

        function getTopRatedBooksSuccess(succ) {
            console.log(succ);
            // Fetch book details for the top-rated books
            const bookIds = succ.map(book => book.BookId);
            const booksDetailsRequests = bookIds.map(bookId => {
                return $.ajax({
                    url: `https://localhost:7028/api/Books/GetBookByID${bookId}`,
                    method: 'GET'
                });
            });

            $.when.apply($, booksDetailsRequests).done(function () {
                const booksDetails = Array.prototype.slice.call(arguments).map(arg => arg[0]);
                displayTop5Books(booksDetails); // Display top-rated books
            });
        }

        function getTopRatedBooksError(err) {
            console.error(err);
        }
    }

    //highlight stars based on the average rating
    function highlightStars(bookId, rating) {
        const stars = $(`.rating[data-book-id="${bookId}"] .star`);
        stars.removeClass('selected');
        stars.each(function () {
            if ($(this).data('value') <= rating) {
                $(this).addClass('selected');
            }
        });
    }

    //populate the datalists for filtering
    function populateDatalists(books) {
        const titles = $('#titles');
        const authors = $('#authors');
        const descriptions = $('#descriptions');

        const titleSet = new Set();
        const authorSet = new Set();
        const descriptionSet = new Set();

        books.forEach((book) => {
            titleSet.add(book.title);
            book.authors.split(',').forEach(author => authorSet.add(author.trim()));
            book.description.split(' ').forEach(word => descriptionSet.add(word.trim()));
        });

        titleSet.forEach(title => titles.append(`<option value="${title}">`));
        authorSet.forEach(author => authors.append(`<option value="${author}">`));
        descriptionSet.forEach(word => descriptions.append(`<option value="${word}">`));
    }

    // Event listener for rating stars
    $(document).on('click', '.star', function (event) {
        event.stopPropagation(); // Stop event propagation to card

        var bookId = $(this).closest('.rating').data('book-id');
        var ratingValue = $(this).data('value');
        var userId = JSON.parse(localStorage.getItem("loggedUser")).id; // Get user ID from localStorage


        // Create rating object
        var ratingData = {
            bookId: bookId,
            userId: userId,
            rating: ratingValue
        };

        // Send rating to server via AJAX
        $.ajax({
            url: 'https://localhost:7028/api/booksRating/rateBook',
            method: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(ratingData),
            success: function (response) {
                Swal.fire({
                    title: 'Success!',
                    text: 'Rating submitted successfully!',
                    icon: 'success',
                    confirmButtonText: 'OK'
                });
                highlightStars(bookId, ratingValue); // Highlight the stars after rating
            },
            error: function (xhr, status, error) {
                console.error('Error submitting rating:', xhr.responseText);
                Swal.fire({
                    title: 'Error!',
                    text: 'Failed to submit rating. Please try again later.',
                    icon: 'error',
                    confirmButtonText: 'OK'
                });
            }
        });
    });

    // Event listener for the wishlist buttons
    $(document).on('click', '.add-to-wishlist', function (event) {
        event.stopPropagation(); // Prevent event bubbling

        var userDetails = localStorage.getItem("loggedUser");
        var parsedUserJson = JSON.parse(userDetails);

        if (userDetails == null) {
            popUploginForm();
            return;
        }

        if (parsedUserJson.isActive == true) {
            const bookId = $(this).data('id');
            const userId = parsedUserJson.id;
            const isEbook = $(this).data('is-ebook');


            //Check if the book is already in the user's wishlist
            let apiGetWishlist = `https://localhost:7028/api/Users/GetBooksWishList/${userId}`;
            ajaxCall("GET", apiGetWishlist, "", function (wishlist) {
                const isInWishlist = wishlist.some(book => book.id === bookId);

                if (isInWishlist) {
                    Swal.fire({
                        title: 'Already in Wishlist',
                        text: 'The book is already in your wishlist',
                        icon: 'info',
                        confirmButtonText: 'OK'
                    });
                } else {
                    //If the book is not in the wishlist, proceed with adding it

                    // If the book is physical, update its availability
                    if (!isEbook) {
                        let updateApi = `https://localhost:7028/api/Books/UpdateIsBookAvailable/${bookId}`;
                        ajaxCall("PUT", updateApi, "", function (succ) {
                            console.log(`Book ID ${bookId} availability updated successfully.`);
                        }, function (err) {
                            console.error(`Failed to update availability for book ID ${bookId}:`, err);
                        });
                    }

                    let apiAddToWishlist = `https://localhost:7028/api/Users/PostToMyWishList/${userId}/${bookId}`;
                    ajaxCall("POST", apiAddToWishlist, "", addToWishListSucc, addToWishListErr);

                    function addToWishListSucc(succ) {
                        Swal.fire({
                            title: 'Book is added to your wishlist',
                            text: 'Book is added to your wishlist',
                            icon: 'info',
                            confirmButtonText: 'OK'
                        });

                        
                    }

                    function addToWishListErr(err) {
                        console.error(err);
                        Swal.fire({
                            title: 'Error!',
                            text: 'Failed to add the book to your wishlist. Please try again later.',
                            icon: 'error',
                            confirmButtonText: 'OK'
                        });
                    }
                    console.log(`Book ID ${bookId} added to wishlist`);
                }
            }, function (err) {
                console.error("Error retrieving wishlist:", err);
            });

        } else {
            popUploginForm();
        }
    });

    // Back Button Functionality
    $('#backButton').click(function () {
        const previousPage = localStorage.getItem('previousPage');
        if (previousPage) {
            window.location.href = previousPage; // Navigate back to the previous page
        } else {
            window.location.href = 'HomePage.html'; // Default fallback if previous page is not found
        }
    });

    // Function to display top-rated books
    function displayTop5Books(books) {
        const topRatedBooksContainer = $('#topRatedBooksContainer');
        topRatedBooksContainer.empty();

        books.forEach((book) => {
            if (book.isActive == 1) { // Check if the book is active
                const editionType = book.isEbook ? 'Digital Edition' : 'Physical Edition';

                // Fetch the average rating for each book
                $.ajax({
                    url: `https://localhost:7028/api/booksRating/getBookRating/${book.id}`,
                    method: 'GET',
                    success: function (averageRating) {
                        const bookCard = `
                            <div class="col-lg-3 col-md-4 col-sm-6 mb-4">
                                <div class="card h-100" data-id="${book.id}">
                                    <img src="${book.imageReference}" class="card-img-top" alt="${book.title}">
                                    <div class="card-body">
                                        <h5 class="card-title">${book.title}</h5>
                                        <p class="card-text"><strong>Authors:</strong> ${book.authors}</p>
                                        <p class="card-text"><strong>Edition:</strong> ${editionType}</p>
                                        <p class="card-text"><strong>Price:</strong> $${book.price}</p>
                                        <p class="card-text"><strong>Rating:</strong> <span class="average-rating">${averageRating.toFixed(1)}</span> / 5</p>
                                        <div class="rating" data-book-id="${book.id}">
                                            <span class="star" data-value="1">&#9733;</span>
                                            <span class="star" data-value="2">&#9733;</span>
                                            <span class="star" data-value="3">&#9733;</span>
                                            <span class="star" data-value="4">&#9733;</span>
                                            <span class="star" data-value="5">&#9733;</span>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        `;
                        topRatedBooksContainer.append(bookCard);

                        // Highlight stars based on the average rating
                        highlightStars(book.id, averageRating);
                    },
                    error: function (error) {
                        console.error('Error fetching rating:', error);
                    }
                });
            }
        });
    }

    // Initialize the page by fetching books and top-rated books
    fetchBooks();
    fetchTopRatedBooks();

    // Event listeners for filters
    $('#titleInput, #authorInput, #descriptionInput').on('input', function () {
        const title = $('#titleInput').val().toLowerCase();
        const author = $('#authorInput').val().toLowerCase();
        const description = $('#descriptionInput').val().toLowerCase();

        // Filter cards only within #booksContainer
        $('#booksContainer .card').each(function () {
            const bookTitle = $(this).find('.card-title').text().toLowerCase();
            const bookAuthors = $(this).find('.card-text:contains("Authors")').text().toLowerCase();
            const bookId = $(this).data('id');
            const cardElement = $(this).parent();

            if (description) {
                //get the book description
                $.ajax({
                    url: `https://localhost:7028/api/Books/GetAllBooksDescription${bookId}`,
                    type: 'GET',
                    success: function (response) {
                        const bookDescription = response.toLowerCase();
                        if ((title && bookTitle.includes(title)) ||
                            (author && bookAuthors.includes(author)) ||
                            (bookDescription.includes(description))) {
                            cardElement.show();
                        } else {
                            cardElement.hide();
                        }
                    },
                    error: function () {
                        console.log('Error retrieving book description');
                        console.log(bookId);
                    }
                });
            } else {
                // If no description filter
                if ((title && bookTitle.includes(title)) ||
                    (author && bookAuthors.includes(author))) {
                    cardElement.show();
                } else {
                    cardElement.hide();
                }
            }
        });
    });

    // Reset filter button
    $('#resetButton').on('click', function () {
        fetchBooks(); // Fetch all books again
        $('#titleInput').val(''); // Clear title input
        $('#authorInput').val(''); // Clear author input
        $('#descriptionInput').val(''); // Clear description input
    });

  

    // Event listener for "My Library" button
    $('#myLibraryBTN').click(function (e) {
        e.preventDefault();
        var userDetails = localStorage.getItem("loggedUser");
        var parsedUserJson = JSON.parse(userDetails);
        if (userDetails == null) {
            popUploginForm();
        } else if (parsedUserJson.isActive == true) {
            window.location.href = 'myLibrary.html';
        } else {
            popUploginForm();
        }
    });

    // Function to display login form popup
    function popUploginForm() {
        var url = "loginForm.html";
        var width = 600;
        var height = 600;
        var left = (screen.width - width) / 2;
        var top = (screen.height - height) / 2;
        var features = `width=${width}, height=${height}, left=${left}, top=${top}, resizable=yes, scrollbars=yes`;

        window.open(url, "_blank", features);
    }

});
