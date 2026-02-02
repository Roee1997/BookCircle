$(document).ready(function () {
    let currentQuestionIndex = 0;

    //display the correct div based on button click
    function showSection(sectionId) {
        // Hide all sections
        $('#wishlistContainer').hide();
        $('#readBooksContainer').hide();
        $('#purchasedBooksContainer').hide();
        if (sectionId == '#purchasedBooksContainer') {
            showSubSection(sectionId);
        }

        // Show the selected section
        $(sectionId).show();
        console.log("section: " + sectionId);
    }

    // Function to show sub-sections in purchasedBooksContainer
    function showSubSection(sectionId) {
        $('#booksToPurchase').hide();
        $('#booksPurchased').hide();
        $('#usersPurchaseRequests').hide();
        if (sectionId == '#booksToPurchase' || sectionId == '#booksPurchased' || sectionId == '#usersPurchaseRequests') {
            $(sectionId).show();
            console.log("sub-section: " + sectionId);
        }
    }

    // Function to change the button colors
    function setActiveButton(activeButtonId) {
        // Reset all buttons to their original style
        $('#toReadButton').removeClass('active');
        $('#readButton').removeClass('active');
        $('#purchasedButton').removeClass('active');
        $('#toPurchaseButton').removeClass('active');
        $('#purchasedBooksButton').removeClass('active');
        $('#usersPurchaseRequestsButton').removeClass('active');

        // Set the active button to have the 'active' class which makes it red
        $(activeButtonId).addClass('active');
    }

    // Function to manage parent-child button active states
    function setActiveButtonWithParent(childButtonId, parentButtonId) {
        // Reset only the main-level buttons
        $('#toReadButton').removeClass('active');
        $('#readButton').removeClass('active');
        $('#purchasedButton').removeClass('active');

        // Reset only the sub-buttons (siblings)
        $('#toPurchaseButton').removeClass('active');
        $('#purchasedBooksButton').removeClass('active');
        $('#usersPurchaseRequestsButton').removeClass('active');

        // Activate the parent button
        $(parentButtonId).addClass('active');

        // Activate the specific child button
        $(childButtonId).addClass('active');
    }

    // Event listeners for the main buttons
    $('#toReadButton').on('click', function () {
        showSection('#wishlistContainer');
        fetchBooksByCategory('WishList');
        setActiveButton('#toReadButton');
    });

    $('#readButton').on('click', function () {
        showSection('#readBooksContainer');
        fetchBooksByCategory('Read');
        setActiveButton('#readButton');
    });

    $('#purchasedButton').on('click', function () {
        showSection('#purchasedBooksContainer');
        setActiveButton('#purchasedButton');
    });

    // Event listeners for the sub-buttons within purchasedBooksContainer
    $('#toPurchaseButton').on('click', function () {
        showSubSection('#booksToPurchase');
        fetchBooksByCategory('toPurchase'); // Use the correct category here
        setActiveButtonWithParent('#toPurchaseButton', '#purchasedButton');
    });

    $('#purchasedBooksButton').on('click', function () {
        showSubSection('#booksPurchased');
        setActiveButtonWithParent('#purchasedBooksButton', '#purchasedButton');
        fetchApprovedBooks();

    });

    $('#usersPurchaseRequestsButton').on('click', function () {
        showSubSection('#usersPurchaseRequests');
        fetchPurchaseRequests();
        setActiveButtonWithParent('#usersPurchaseRequestsButton', '#purchasedButton');
    });

    // Function to set the state of the Ask To Buy button
    function setButtonState(bookId) {
        var userDetails = localStorage.getItem("loggedUser");
        var parsedUserJson = JSON.parse(userDetails);
        var userId = parsedUserJson.id;
        let api = `https://localhost:7028/api/PurchaseFromUser/getPurchaseRequestStatus/${bookId}/${userId}`;

        $.ajax({
            type: "GET",
            url: api,
            success: function (status) {
                let buttonContainer = $(`.ask-to-buy[data-id='${bookId}']`).parent();

                // Clear any existing buttons to avoid duplication
                buttonContainer.find('.ask-to-buy, .delete-request').remove();

                if (status === 'Pending') {
                    buttonContainer.append(`
                    <button class="btn btn-secondary" disabled>Pending</button>
                    <button class="btn btn-danger delete-request" data-id="${bookId}" data-user-id="${userId}">Delete Request</button>
                `);
                } else if (status === 'Approved') {
                    buttonContainer.append(`
                    <button class="btn btn-success" disabled>Approved</button>
                `);
                } else if (status === 'Canceled') {
                    buttonContainer.append(`
                    <button class="btn btn-danger" disabled>Request Canceled</button>
                    <button class="btn btn-danger delete-request" data-id="${bookId}" data-user-id="${userId}">Delete Request</button>
                `);
                } else {
                    buttonContainer.append(`
                    <button class="btn btn-primary ask-to-buy" data-id="${bookId}" data-owner-id="${buttonContainer.data('owner-id')}">
                        Ask To Buy The Book
                    </button>
                `);
                }
            },
            error: function (err) {
                console.error('Error fetching status:', err);
            }
        });
    }

    // Add event listener for the Delete Request button
    $(document).on('click', '.delete-request', function (event) {
        event.stopPropagation(); // Stop the click event from propagating to the card
        event.preventDefault(); // Prevent default behavior like navigating to href

        console.log("deleting the book request");

        const bookId = $(this).data('id');
        const userId = $(this).data('user-id');

        let deleteApi = `https://localhost:7028/api/PurchaseFromUser/DeletePendingOrCanceledRequest/${userId}/${bookId}`;

        $.ajax({
            type: "DELETE",
            url: deleteApi,
            success: function (response) {
                Swal.fire({
                    title: 'Success!',
                    text: 'Request deleted successfully.',
                    icon: 'success',
                    confirmButtonText: 'OK'
                });
                // Instead of removing the card, we reset the button to the initial state
                const card = $(`.card[data-id='${bookId}']`);
                card.find('.card-body').html(`
                <h5 class="card-title">${card.find('.card-title').text()}</h5>
                <p class="card-text"><strong>Authors:</strong> ${card.find('.card-text').eq(0).text().split(": ")[1]}</p>
                <p class="card-text"><strong>Edition:</strong> ${card.find('.card-text').eq(1).text().split(": ")[1]}</p>
                <p class="card-text"><strong>Price:</strong> ${card.find('.card-text').eq(2).text().split(": ")[1]}</p>
                <button class="btn btn-primary ask-to-buy" data-id="${bookId}" data-owner-id="${card.data('owner-id')}">
                    Ask To Buy The Book
                </button>
            `);
            },
            error: function (err) {
                console.error('Failed to delete request:', err);
                Swal.fire({
                    title: 'Error!',
                    text: 'Failed to delete the request.',
                    icon: 'error',
                    confirmButtonText: 'OK'
                });
            }
        });
    });

    // Function to display books in the library
    function displayLibraryBooks(books, sectionId) {
        const libraryContainer = $(sectionId);
        libraryContainer.empty();
        var userDetails = localStorage.getItem("loggedUser");
        var parsedUserJson = JSON.parse(userDetails);
        var userId = parsedUserJson.id;

        books.forEach((book) => {
            let haveRead = false; // default value
            let api = `https://localhost:7028/api/Users/HasUserReadBook/${userId}/${book.id}`;

            ajaxCall("GET", api, "", function (response) {
                haveRead = response;
                const editionType = book.isEbook ? 'Digital Edition' : 'Physical Edition';

                // Handle wishlistContainer
                if (sectionId === '#wishlistContainer' && !haveRead) {
                    const bookCard = `
                        <div class="col-lg-3 col-md-4 col-sm-6 mb-4">
                            <div class="card h-100" data-id="${book.id}">
                                <img src="${book.imageReference}" class="card-img-top" alt="${book.title}">
                                <div class="card-body">
                                    <h5 class="card-title">${book.title}</h5>
                                    <p class="card-text"><strong>Authors:</strong> ${book.authors}</p>
                                    <p class="card-text"><strong>Edition:</strong> ${editionType}</p>
                                    <p class="card-text"><strong>Price:</strong> $${book.price}</p>
                                    <p class="card-text"><strong>Have Read:</strong> No</p>
                                    <button class="btn btn-primary change-read-status" data-id="${book.id}" data-section="${sectionId}">
                                       Move To Books I've read
                                    </button>
                                    <button class="btn btn-danger delete-book" data-id="${book.id}" data-is-ebook="${book.isEbook}">Delete</button>
                                </div>
                            </div>
                        </div>
                    `;
                    libraryContainer.append(bookCard);
                }

                // Handle readBooksContainer
                if (sectionId === '#readBooksContainer' && haveRead) {
                    const bookCard = `
                        <div class="col-lg-3 col-md-4 col-sm-6 mb-4">
                            <div class="card h-100" data-id="${book.id}">
                                <img src="${book.imageReference}" class="card-img-top" alt="${book.title}">
                                <div class="card-body">
                                    <h5 class="card-title">${book.title}</h5>
                                    <p class="card-text"><strong>Authors:</strong> ${book.authors}</p>
                                    <p class="card-text"><strong>Edition:</strong> ${editionType}</p>
                                    <p class="card-text"><strong>Price:</strong> $${book.price}</p>
                                    <p class="card-text"><strong>Have Read:</strong> Yes</p>
                                    <button class="btn btn-danger delete-book" data-id="${book.id}" data-is-ebook="${book.isEbook}">Delete</button>
                                </div>
                            </div>
                        </div>
                    `;
                    libraryContainer.append(bookCard);
                }

                // Handle booksToPurchase within purchasedBooksContainer
                if (sectionId === '#booksToPurchase') {
                    const bookCard = `
    <div class="col-lg-3 col-md-4 col-sm-6 mb-4">
        <div class="card h-100" data-id="${book.id || ''}" data-owner-id="${book.ownerId || ''}">
            <img src="${book.imageReference || 'defaultImage.jpg'}" class="card-img-top" alt="${book.title || 'No Title Available'}">
            <div class="card-body">
                <h5 class="card-title">${book.title || 'Unknown Title'}</h5>
                <p class="card-text"><strong>Authors:</strong> ${book.authors || 'Unknown Authors'}</p>
                <p class="card-text"><strong>Edition:</strong> ${editionType || 'Unknown Edition'}</p>
                <p class="card-text"><strong>Price:</strong> $${book.price !== undefined ? book.price : 'Unknown Price'}</p>
                <button class="btn btn-primary ask-to-buy" data-id="${book.id || ''}" data-owner-id="${book.ownerId || ''}">
                    Ask To Buy The Book
                </button>
            </div>
        </div>
    </div>
`;

                    console.log("the book:");
                    console.log(book);
                    libraryContainer.append(bookCard);

                    // Set the button state based on Local Storage
                    setButtonState(book.id);
                }

            }, function (error) {
                console.error("Error fetching haveRead status:", error);
            });
        });

        // Add event listener for the Ask To Buy The Book button
        libraryContainer.off('click', '.ask-to-buy').on('click', '.ask-to-buy', function (event) {
            event.stopPropagation();

            const bookId = $(this).data('id');
            const button = $(this);  // Store reference to the button

            // Get the buyer's details from local storage
            var userDetails = localStorage.getItem("loggedUser");
            var parsedUserJson = JSON.parse(userDetails);
            var buyerId = parsedUserJson.id;

            //Get the ownerId based on bookId
            let getOwnerApi = `https://localhost:7028/api/PurchaseFromUser/getOwnerByBookId/${bookId}`;

            ajaxCall("GET", getOwnerApi, "", function (ownerId) {
                // Store the sellerId in localStorage
                localStorage.setItem('sellerId', ownerId);

                console.log("Owner ID retrieved successfully:", ownerId);

                //Make the POST request to create a purchase request
                let createPurchaseApi = `https://localhost:7028/api/PurchaseFromUser/createPurchaseRequest`;
                let data = JSON.stringify({ buyerId, ownerId, bookId });

                ajaxCall("POST", createPurchaseApi, data, function (response) {
                    console.log("Purchase request created successfully:", response);
                    Swal.fire({
                        title: 'Success!',
                        text: 'Your request to buy the book has been sent.',
                        icon: 'success',
                        confirmButtonText: 'OK'
                    });

                    // Update the button state to "Pending" and show the "Delete Request" button in real-time
                    setButtonState(bookId);

                }, function (err) {
                    console.error("Failed to create purchase request:", err);
                    Swal.fire({
                        title: 'Error!',
                        text: 'Failed to send the purchase request.',
                        icon: 'error',
                        confirmButtonText: 'OK'
                    });
                });

            }, function (err) {
                console.error("Failed to retrieve owner ID:", err);
            });
        });

        // Add event listener for the change read status button
        libraryContainer.off('click', '.change-read-status').on('click', '.change-read-status', function (event) {
            event.stopPropagation();

            const card = $(this).closest('.card');
            const bookId = card.data('id');
            const sectionId = $(this).data('section');
            const haveReadParagraph = card.find('.card-text').filter(function () {
                return $(this).text().includes('Have Read:');
            });

            const currentStatus = haveReadParagraph.text().trim().includes('Yes');
            const newStatus = currentStatus ? 'No' : 'Yes';

            // Show confirmation dialog
            Swal.fire({
                title: 'Are you sure?',
                text: "Are you sure you want to move this book to 'Books I've Read'?",
                icon: 'warning',
                showCancelButton: true,
                confirmButtonColor: '#3085d6',
                cancelButtonColor: '#d33',
                confirmButtonText: 'Yes, move it!'
            }).then((result) => {
                if (result.isConfirmed) {
                    haveReadParagraph.html(`<strong>Have Read:</strong> ${newStatus}`);
                    $(this).text(`Move To Books I've read': ${newStatus === 'Yes' ? 'No' : 'Yes'}`);

                    let api = `https://localhost:7028/api/Users/UpdateHaveReadStatus/${userId}/${bookId}/${currentStatus}`;
                    ajaxCall("PUT", api, "", function (succ) {
                        console.log("Have Read status updated successfully:", succ);

                        if ((sectionId === '#wishlistContainer' && newStatus === 'Yes') ||
                            (sectionId === '#readBooksContainer' && newStatus === 'No')) {
                            card.closest('.col-lg-3').remove();
                        }

                    }, function (err) {
                        console.error("Failed to update Have Read status:", err);
                    });
                }
            });
        });

        // Add event listener for the delete book button
        libraryContainer.off('click', '.delete-book').on('click', '.delete-book', function (event) {
            event.stopPropagation();

            const card = $(this).closest('.card');
            const bookId = card.data('id');
            const isEbook = $(this).data('is-ebook');

            Swal.fire({
                title: 'Are you sure?',
                text: "Are you sure you want to delete this book?",
                icon: 'warning',
                showCancelButton: true,
                confirmButtonColor: '#3085d6',
                cancelButtonColor: '#d33',
                confirmButtonText: 'Yes, delete it!'
            }).then((result) => {
                if (result.isConfirmed) {
                    // delete from user wish list table in DB
                    let api = `https://localhost:7028/api/Users/DeleteBookFromWishList/${userId}/${bookId}`;
                    ajaxCall("DELETE", api, "", function (succ) {
                        console.log("Book deleted successfully:", succ);

                        // If the book is physical, update its availability
                        if (!isEbook) {
                            let updateApi = `https://localhost:7028/api/Books/UpdateIsBookAvailable/${bookId}`;
                            ajaxCall("PUT", updateApi, "", function (succ) {
                                console.log(`Book ID ${bookId} availability updated successfully.`);
                            }, function (err) {
                                console.error(`Failed to update availability for book ID ${bookId}:`, err);
                            });
                        }

                        // Remove the book card from the UI
                        card.closest('.col-lg-3').remove();

                    }, function (err) {
                        console.error("Failed to delete the book:", err);
                    });
                }
            });
        });

        // Save the current page or section in localStorage before navigating to the book details page
        $(document).on('click', '.card', function (event) {
            if (!$(event.target).hasClass('delete-request')) {
                const bookId = $(this).data('id');
                const previousPage = window.location.href; // Get the current page URL
                localStorage.setItem('previousPage', previousPage); // Store it in localStorage
                window.location.href = `bookDetails.html?id=${bookId}`;
            }
        });

    }

    //fetch books by category
    function fetchBooksByCategory(category) {
        var userDetails = localStorage.getItem("loggedUser");
        if (!userDetails) {
            popUploginForm();
            return;
        }

        var parsedUserJson = JSON.parse(userDetails);
        if (!parsedUserJson.isActive) {
            popUploginForm();
            return;
        }

        if (category === 'toPurchase') {
            let api = `https://localhost:7028/api/Books/GetAllBooksThatUsersRead${parsedUserJson.id}`;
            ajaxCall("GET", api, "", function (succ) {
                displayLibraryBooks(succ, '#booksToPurchase');
            }, function (err) {
                console.error("Error fetching books:", err);
            });
        } else {
            let api = `https://localhost:7028/api/Users/GetBooksWishList/${parsedUserJson.id}`;
            ajaxCall("GET", api, "", function (succ) {
                if (category === 'WishList') {
                    displayLibraryBooks(succ, '#wishlistContainer');
                } else if (category === 'Read') {
                    displayLibraryBooks(succ, '#readBooksContainer');
                }
            }, function (err) {
                console.error("Error fetching books:", err);
            });
        }
    }


    //fetch and display purchase requests
    function fetchPurchaseRequests() {
        const userDetails = localStorage.getItem("loggedUser");
        const parsedUserJson = JSON.parse(userDetails);
        const ownerId = parsedUserJson.id;
        const requestsApi = `https://localhost:7028/api/PurchaseFromUser/getPurchaseRequestsByOwnerId/${ownerId}`;
        const usersApi = "https://localhost:7028/api/Users/getAllUsers";

        // Fetch purchase requests
        ajaxCall("GET", requestsApi, "", function (requests) {
            // Fetch all users
            ajaxCall("GET", usersApi, "", function (users) {
                $('#usersPurchaseRequests').empty();

                if (Array.isArray(requests) && Array.isArray(users)) {
                    let rowContainer = `<div class="row">`;

                    requests.forEach(request => {
                        const buyer = users.find(user => user.id === request.buyerId);

                        if (buyer) {
                            const bookApi = `https://localhost:7028/api/Books/GetBookByID${request.bookId}`;

                            ajaxCall("GET", bookApi, "", function (book) {
                                const editionType = book.isEbook ? 'Digital Edition' : 'Physical Edition';

                                let requestCard = `
                            <div class="col-lg-3 col-md-4 col-sm-6 mb-4">
                                <div class="card h-100">
                                    <div class="card-body">
                                        <h5 class="card-title">${book.title}</h5>
                                        <p class="card-text"><strong>Buyer Name:</strong> ${buyer.name}</p>
                                        <p class="card-text"><strong>Buyer Email:</strong> ${buyer.email}</p>
                                        <p class="card-text"><strong>Book Title:</strong> ${book.title}</p>
                                        <p class="card-text"><strong>Edition:</strong> ${editionType}</p>
                                        <p class="card-text"><strong>Status:</strong> ${request.statusRequest}</p>`;

                                if (request.statusRequest !== 'Canceled' && request.statusRequest !== 'Approved') {
                                    requestCard += `
                                    <button class="btn btn-success approve-request" data-buyer-id="${request.buyerId}" data-owner-id="${request.ownerId}" data-book-id="${request.bookId}">
                                        Approve
                                    </button>
                                    <button class="btn btn-danger deny-request" data-buyer-id="${request.buyerId}" data-owner-id="${request.ownerId}" data-book-id="${request.bookId}">
                                        Deny
                                    </button>`;
                                }

                                requestCard += `
                                    </div>
                                </div>
                            </div>
                            `;

                                rowContainer += requestCard;
                            }, function (err) {
                                console.error("Failed to fetch book details:", err);
                            });
                        } else {
                            console.error("Buyer not found for request:", request);
                        }
                    });

                    rowContainer += `</div>`;
                    $('#usersPurchaseRequests').append(rowContainer);
                } else {
                    console.error("Invalid response format:", requests, users);
                }
            }, function (err) {
                console.error("Failed to fetch users:", err);
            });
        }, function (err) {
            console.error("Failed to fetch requests:", err);
        });
    }

    // Add event listener for the Approve button
    $('#usersPurchaseRequests').on('click', '.approve-request', function () {
        event.stopPropagation();
        event.preventDefault();
        const buyerId = $(this).data('buyer-id');
        const ownerId = $(this).data('owner-id');
        const bookId = $(this).data('book-id');
        const button = $(this);

        let updateStatusApi = `https://localhost:7028/api/PurchaseFromUser/UpdateStatus/${buyerId}/${ownerId}/${bookId}`;
        let data = JSON.stringify("Approved");

        ajaxCall("PUT", updateStatusApi, data, function (response) {
            console.log("Status updated to Approved:", response);
            Swal.fire({
                title: 'Success!',
                text: 'The purchase request has been approved.',
                icon: 'success',
                confirmButtonText: 'OK'
            });

            // Update the status of all other requests to "Request Canceled"
            let updatePendingRequestsApi = `https://localhost:7028/api/PurchaseFromUser/UpdatePendingRequestsToCanceled/${ownerId}/${bookId}/${buyerId}`;
            ajaxCall("PUT", updatePendingRequestsApi, "", function (updateResponse) {
                console.log("Pending requests updated to Request Canceled:", updateResponse);


                fetchPurchaseRequests();
            }, function (err) {
                console.error("Failed to update pending requests:", err);
            });
        }, function (err) {
            console.error("Failed to update status:", err);
            Swal.fire({
                title: 'Error!',
                text: 'Failed to approve the purchase request.',
                icon: 'error',
                confirmButtonText: 'OK'
            });
        });
    });

    // Add event listener for the Deny button
    $(document).on('click', '.deny-request', function (event) {
        event.stopPropagation();
        event.preventDefault();

        const bookId = $(this).data('book-id');
        const buyerId = $(this).data('buyer-id');
        const ownerId = $(this).data('owner-id');
        const card = $(this).closest('.col-lg-3');

        let deleteApi = `https://localhost:7028/api/PurchaseFromUser/DeleteBuyerRequest/${buyerId}/${ownerId}/${bookId}`;

        $.ajax({
            type: "DELETE",
            url: deleteApi,
            success: function (response) {
                Swal.fire({
                    title: 'Success!',
                    text: 'Request denied and deleted successfully.',
                    icon: 'success',
                    confirmButtonText: 'OK'
                });
                card.remove();
            },
            error: function (err) {
                console.error('Failed to deny request:', err);
                Swal.fire({
                    title: 'Error!',
                    text: 'Failed to deny the request.',
                    icon: 'error',
                    confirmButtonText: 'OK'
                });
            }
        });
    });

    //fetch and display approved books for the current buyer in the `booksPurchased` div
    function fetchApprovedBooks() {
        const userDetails = localStorage.getItem("loggedUser");
        const parsedUserJson = JSON.parse(userDetails);
        const buyerId = parsedUserJson.id;
        const booksPurchasedContainer = $('#booksPurchased');

        booksPurchasedContainer.empty(); // Clear previous content


        let approvedBooksApi = `https://localhost:7028/api/PurchaseFromUser/GetApprovedBooksByBuyerId/${buyerId}`;

        // Fetch the approved books
        ajaxCall("GET", approvedBooksApi, "", function (approvedBooks) {
            if (Array.isArray(approvedBooks) && approvedBooks.length > 0) {
                approvedBooks.forEach(bookId => {

                    // Fetch details of each book by its ID
                    let bookDetailsApi = `https://localhost:7028/api/Books/GetBookByID${bookId}`;
                    ajaxCall("GET", bookDetailsApi, "", function (book) {
                        // Create a card for each approved book
                        const editionType = book.isEbook ? 'Digital Edition' : 'Physical Edition';

                        const bookCard = `
                        <div class="col-lg-3 col-md-4 col-sm-6 mb-4">
                            <div class="card h-100">
                                <img src="${book.imageReference}" class="card-img-top" alt="${book.title}">
                                <div class="card-body">
                                    <h5 class="card-title">${book.title}</h5>
                                    <p class="card-text"><strong>Authors:</strong> ${book.authors}</p>

                                        <p class="card-text"><strong>Edition:</strong> ${editionType}</p>

                                    <p class="card-text"><strong>Price:</strong> $${book.price}</p>
                                    <!-- Add To Wish List button -->
                                    <button class="btn btn-primary add-to-wishlist" data-id="${book.id}">
                                        Add To Wish List
                                    </button>
                                </div>
                            </div>
                        </div>
                    `;
                        booksPurchasedContainer.append(bookCard);
                    }, function (err) {
                        console.error("Failed to fetch book details:", err);
                    });
                });
            } else {
                booksPurchasedContainer.append("<p>No approved books found.</p>");
            }
        }, function (err) {
            console.error("Failed to fetch approved books:", err);
        });
    }

    // Event listener for Add To Wish List button
    $('#booksPurchased').on('click', '.add-to-wishlist', function () {
        event.stopPropagation(); // מניעת הפצת האירוע לשאר הכרטיסייה
        event.preventDefault();  // מניעת פעולת ברירת המחדל (אם יש)
        const bookId = $(this).data('id');
        const button = $(this); // Store reference to the button

        // Get the buyer's details from local storage
        var userDetails = localStorage.getItem("loggedUser");
        var parsedUserJson = JSON.parse(userDetails);
        var buyerId = parsedUserJson.id;

        // Retrieve the seller Id from localStorage
        var userId = localStorage.getItem("sellerId");

        if (!userId) {
            console.error("Seller ID is not available in localStorage.");
            Swal.fire({
                title: 'Error!',
                text: 'Failed to retrieve the seller ID.',
                icon: 'error',
                confirmButtonText: 'OK'
            });
            return;
        }


        let addToWishListApi = `https://localhost:7028/api/Users/PostToMyWishList/${buyerId}/${bookId}`;

        //add the book to the Wish List table in DB
        ajaxCall("POST", addToWishListApi, "", function (response) {
            console.log("Book added to Wish List:", response);

            // After successfully adding the book to the Wish List, remove it from the approved requests
            let removeApprovedRequestsApi = `https://localhost:7028/api/PurchaseFromUser/DeleteApprovedRequests/${buyerId}/${bookId}`;
            ajaxCall("DELETE", removeApprovedRequestsApi, "", function (removeResponse) {
                console.log("Book removed from Approved Requests:", removeResponse);

                // Delete the book from the Wish List
                let deleteFromWishListApi = `https://localhost:7028/api/Users/DeleteBookFromWishlist/${userId}/${bookId}`;
                ajaxCall("DELETE", deleteFromWishListApi, "", function (deleteResponse) {
                    console.log("Book deleted from Wish List:", deleteResponse);
                    Swal.fire({
                        title: 'Success!',
                        text: 'The book has been added to your Wish List, removed from Approved Requests, and deleted from the Wish List.',
                        icon: 'success',
                        confirmButtonText: 'OK'
                    });


                    button.text('Added to Wish List').attr('disabled', true).removeClass('btn-primary').addClass('btn-secondary');

                }, function (deleteErr) {
                    console.error("Failed to delete book from Wish List:", deleteErr);
                    Swal.fire({
                        title: 'Error!',
                        text: 'Failed to delete the book from the Wish List.',
                        icon: 'error',
                        confirmButtonText: 'OK'
                    });
                });

            }, function (removeErr) {
                console.error("Failed to remove book from Approved Requests:", removeErr);
                Swal.fire({
                    title: 'Error!',
                    text: 'Failed to remove the book from Approved Requests.',
                    icon: 'error',
                    confirmButtonText: 'OK'
                });
                console.log(userId);
                console.log(bookId);

            });

        }, function (err) {
            console.error("Failed to add book to Wish List:", err);
            Swal.fire({
                title: 'Error!',
                text: 'Failed to add the book to your Wish List.',
                icon: 'error',
                confirmButtonText: 'OK'
            });
        });
    });

    //Fetch and display approved books when the page loads or when needed
    fetchApprovedBooks();


    fetchBooksByCategory('WishList');
    setActiveButton('#toReadButton');


});
