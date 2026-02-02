$(document).ready(function () {
    //show the table of how many books in privates librarry
    function showBooksCounter() {
        let api = 'https://localhost:7028/api/Users/getAllUsersBooksFromLibrary';
        ajaxCall("GET", api, "", getBooksCounterSCB, getBooksCounterECB);
    }

    
    function getBooksCounterSCB(data) {
        let table = `<h3>Books in Private Libraries</h3>
            <table border='1'><tr><th>Book Title</th><th>Read Count</th></tr>`;

        data.forEach(book => {
            table += "<tr>";
            table += "<td>" + book.Title + "</td>";
            table += "<td>" + book.ReadCount + "</td>";
            table += "</tr>";
        });

        table += "</table>";
        document.getElementById("numberOfBooksInPrivateLibrary").innerHTML = table;
    }

    function getBooksCounterECB(err) {
        console.error("Error fetching data", err);
    }

    // Function to show author appearance count
    function showAuthorAppearanceCount() {
        let api = 'https://localhost:7028/api/Authors/GetAuthorAppearanceCount';
        ajaxCall("GET", api, "", getAuthorAppearanceSCB, getAuthorAppearanceECB);
    }

    function getAuthorAppearanceSCB(data) {
        let table = `<h3 id="authorAppearanceHeader">Author Appearances in Private Libraries</h3>
        <table>
            <thead>
                <tr><th>Author Name</th><th>Appearance Count</th></tr>
            </thead>
            <tbody>`;

        // Loop through the dictionary to populate the table
        for (const [authorName, appearanceCount] of Object.entries(data)) {
            table += "<tr>";
            table += "<td>" + authorName + "</td>";
            table += "<td>" + appearanceCount + "</td>";
            table += "</tr>";
        }

        table += "</tbody></table>";
        document.getElementById("authorAppearanceCount").innerHTML = table;
    }

    function getAuthorAppearanceECB(err) {
        console.error("Error fetching data", err);
    }


    // Fetch and display users
    function fetchUsers() {
        let api = 'https://localhost:7028/api/Users/GetAllUsers';
        ajaxCall("GET", api, "", getAllUsersSCB, getAllUsersECB);

        // Create dynamic user table
        function getAllUsersSCB(users) {
            let table = `<table id="usersTable" class="display nowrap">
                    <h3>Users List</h3>
                    <p>Click on a user to view their books in a new page</p>
                    <thead>
                        <tr>
                            <th>User ID</th>
                            <th>User Name</th>
                            <th>Email</th>
                        </tr>
                    </thead>
                    <tbody>`;

            users.forEach(user => {
                table += `<tr class="user-row" data-user-id="${user.id}">
                    <td>${user.id}</td>
                    <td>${user.name}</td>
                    <td>${user.email}</td>
                  </tr>`;
            });

            table += `</tbody></table>`;
            document.getElementById("usersContainer").innerHTML = table;

            $('#usersTable').DataTable({
                "pageLength": 10,
                "lengthChange": false,
                "pagingType": "simple"
            });

            // Add click event listener to each user row
            $('#usersContainer').on('click', '.user-row', function () {
                const userId = $(this).data('user-id');
                window.location.href = `userBooks.html?userId=${userId}`;
            });
        }

        function getAllUsersECB(err) {
            console.error("Error fetching users", err);
        }
    }

    // Initial load of users and data
    fetchUsers();
    getBooks();
    showBooksCounter();
    showAuthorAppearanceCount(); // Call the function to show author appearance count
    $(".dataTableBooks").hide();

    // Get all the books
    function getBooks() {
        let api = 'https://localhost:7028/api/Books';
        ajaxCall("GET", api, "", getBooksSuccess, getBooksError);

        function getBooksSuccess(succ) {
            console.log(succ);
            GetDataTableBooks(succ);
        }

        function getBooksError(err) {
            console.error(err);
        }
    }

    // Show books in data table
    function GetDataTableBooks(books) {
        // Check if DataTable is already initialized
        if (!$.fn.DataTable.isDataTable('#booksDataTable')) {
            // Initialize DataTable with comprehensive configuration (FIRST TIME ONLY)
            $('#booksDataTable').DataTable({
                // Pagination
                "pageLength": 10,
                "lengthMenu": [[5, 10, 25, 50, -1], [5, 10, 25, 50, "All"]],

                // Sorting
                "order": [[2, "asc"]], // Sort by ID column
                "columnDefs": [
                    { "orderable": false, "targets": 0 }, // Buttons column not sortable
                    { "orderable": false, "targets": 6 }, // isEbook checkbox not sortable
                    { "orderable": false, "targets": 7 }  // isActive checkbox not sortable
                ],

                // Language customization
                "language": {
                    "search": "Search books:",
                    "lengthMenu": "Show _MENU_ books per page",
                    "info": "Showing _START_ to _END_ of _TOTAL_ books",
                    "infoEmpty": "No books available",
                    "infoFiltered": "(filtered from _MAX_ total books)",
                    "paginate": {
                        "first": "First",
                        "last": "Last",
                        "next": "Next",
                        "previous": "Previous"
                    },
                    "zeroRecords": "No matching books found"
                },

                // Responsive
                "responsive": true,

                // Styling
                "dom": '<"datatable-header"lf>rt<"datatable-footer"ip>',

                // Animation - add fade-in effect to rows
                "drawCallback": function() {
                    $(this.api().table().body()).find('tr').addClass('datatable-row-animate');
                }
            });
        }

        // Now access the DataTable instance
        const dataTable = $('#booksDataTable').DataTable();
        dataTable.clear(); // Clear existing data

        books.forEach(function (book) {
            const isActive = book.isActive;
            const isActiveCheckbox = `<input type="checkbox" class="is-active-checkbox" data-book-id="${book.id}" ${isActive ? 'checked' : ''} disabled>`;

            const isEbook = book.isEbook;
            const isEbookCheckbox = `<input type="checkbox" class="is-ebook-checkbox" data-book-id="${book.id}" ${isEbook ? 'checked' : ''} disabled>`;

            dataTable.row.add([
                `<button class="Edit-book" data-book-id="${book.id}">Edit Book</button>`,
                book.title,
                book.id,
                book.authors,
                book.pageCount,
                book.price,
                isEbookCheckbox,
                isActiveCheckbox
            ]).draw(false);
        });

        // Show or hide datatable
        $("#showOrHide").click(showOrHideDataTable);
        function showOrHideDataTable() {
            if ($("#showOrHide").val() === "Show Books Data") {
                $("#showOrHide").text("Hide Books Data");
                $("#showOrHide").val("Hide Books Data");
                $(".dataTableBooks").show();
            } else {
                $("#showOrHide").text("Show Books Data");
                $("#showOrHide").val("Show Books Data");
                $(".dataTableBooks").hide();
            }
        }

        // Update book event listener
        $('#booksDataTable tbody').on('click', '.Edit-book', function (event) {
            event.preventDefault(); // Prevent the default action
            const bookId = $(this).data('book-id');
            const row = $(this).closest('tr');
            enableEditing(row, bookId);
        });

        // Save the edited book event listener
        $('#booksDataTable tbody').on('click', '.save-book-btn', function (event) {
            event.preventDefault(); // Prevent the default action
            const bookID = $(this).data('book-id');
            const row = $(this).closest('tr');
            saveEditing(row, bookID);
        });

        // Cancel editing event listener
        $('#booksDataTable tbody').on('click', '.cancel-book-btn', function (event) {
            event.preventDefault(); // Prevent the default action
            const courseId = $(this).data('book-id');
            const row = $(this).closest('tr');
            cancelEditing(row, courseId);
        });

        // Edit book from data table
        function enableEditing(row, bookID) {
            const book = books.find(b => b.id === bookID);
            if (!book) return;

            const titleCell = row.find('td').eq(1);
            const authorsCell = row.find('td').eq(3);
            const pageCountCell = row.find('td').eq(4);
            const priceCell = row.find('td').eq(5);
            const isEbookCell = row.find('td').eq(6);
            const isActiveCell = row.find('td').eq(7);
            const updateButtonCell = row.find('td').eq(0);

            // Replace the title with an input field
            const titleInput = `<input type="text" class="book-title-input" value="${book.title}" data-book-id="${book.id}">`;
            titleCell.html(titleInput);

            // Replace authors with an input field
            const authorsInput = `<input type="text" class="book-authors-input" value="${book.authors}" data-book-id="${book.id}">`;
            authorsCell.html(authorsInput);

            // Replace pages with an input field
            const pagesInput = `<input type="text" class="book-pages-input" value="${book.pageCount}" data-book-id="${book.id}">`;
            pageCountCell.html(pagesInput);

            // Replace price with an input field
            const priceInput = `<input type="text" class="book-price-input" value="${book.price}" data-book-id="${book.id}">`;
            priceCell.html(priceInput);

            // Enable the checkbox for isActive
            const isEbookCheckbox = `<input type="checkbox" class="is-ebook-checkbox" data-book-id="${book.id}" ${book.isEbook ? 'checked' : ''}>`;
            isEbookCell.html(isEbookCheckbox);

            // Enable the checkbox for isActive
            const isActiveCheckbox = `<input type="checkbox" class="is-active-checkbox" data-book-id="${book.id}" ${book.isActive ? 'checked' : ''}>`;
            isActiveCell.html(isActiveCheckbox);

            // Add Save and Cancel buttons
            const saveButton = `<button class="save-book-btn" data-book-id="${book.id}">Save</button>`;
            const cancelButton = `<button class="cancel-book-btn" data-book-id="${book.id}">Cancel</button>`;
            updateButtonCell.html(saveButton + cancelButton);
        }

        // Save the edited data
        function saveEditing(row, bookID) {
            const book = books.find(b => b.id === bookID);
            if (!book) return;

            const titleInput = row.find('.book-title-input');
            const authorsInput = row.find('.book-authors-input');
            const pagesInput = row.find('.book-pages-input');
            const priceInput = row.find('.book-price-input');
            const isEbookCheckBox = row.find('.is-ebook-checkbox');
            const isActiveCheckBox = row.find('.is-active-checkbox');
            const buttonCell = row.find('td').eq(0);

            // Get the new values
            const newTitle = titleInput.val();
            const newAuthors = authorsInput.val();
            const newPages = pagesInput.val();
            const newPrice = priceInput.val();
            const newIsEbook = isEbookCheckBox.is(':checked');
            const newIsActive = isActiveCheckBox.is(':checked');

            // Build the bookToUpdate JSON object
            var bookToUpdate = {
                id: book.id,
                title: newTitle,
                publisher: book.publisher,
                authors: newAuthors,
                publishDate: book.publishDate,
                description: book.description,
                imageReference: book.imageReference,
                categories: book.categories,
                language: book.language,
                pageCount: newPages,
                price: newPrice,
                isEbook: newIsEbook,
                isActive: newIsActive
            };

            // Update the book in the database
            updateBookFromDataTable(bookToUpdate, book.id);

            // Replace the input fields and checkboxes with text
            titleInput.replaceWith(newTitle);
            authorsInput.replaceWith(newAuthors);
            pagesInput.replaceWith(newPages);
            priceInput.replaceWith(newPrice);

            // Disable the checkboxes
            const updatedIsEbookCheckbox = `<input type="checkbox" class="is-ebook-checkbox" data-book-id="${book.id}" ${newIsEbook ? 'checked' : ''} disabled>`;
            isEbookCheckBox.parent().html(updatedIsEbookCheckbox);

            const updatedIsActiveCheckbox = `<input type="checkbox" class="is-active-checkbox" data-book-id="${book.id}" ${newIsActive ? 'checked' : ''} disabled>`;
            isActiveCheckBox.parent().html(updatedIsActiveCheckbox);

            // Change buttons back to Edit Book button
            buttonCell.html(`<button class="Edit-book" data-book-id="${book.id}">Edit Book</button>`);

            // Update the book in the books array
            book.title = newTitle;
            book.authors = newAuthors;
            book.pageCount = newPages;
            book.price = newPrice;
            book.isEbook = newIsEbook;
            book.isActive = newIsActive;
        }

        // Update book details from datatable
        function updateBookFromDataTable(bookToUpdate, bookID) {
            let api = `https://localhost:7028/api/Books/${bookID}`;
            ajaxCall("PUT", api, JSON.stringify(bookToUpdate), updateBookFromDataTableSCB, updateBookFromDataTableECB);

            function updateBookFromDataTableSCB(result) {
                console.log(result);
            }

            function updateBookFromDataTableECB(err) {
                console.log(err);
            }
        }

        // Cancel editing in data table
        function cancelEditing(row, bookID) {
            const book = books.find(b => b.id === bookID);
            if (!book) return;

            const titleInput = row.find('.book-title-input');
            const authorsInput = row.find('.book-authors-input');
            const pagesInput = row.find('.book-pages-input');
            const priceInput = row.find('.book-price-input');
            const EbookCheckBox = row.find('.is-ebook-checkbox');
            const ActiveCheckBox = row.find('.is-active-checkbox');
            const buttonCell = row.find('td').eq(0);

            // Revert the input fields original values
            titleInput.replaceWith(book.title);
            authorsInput.replaceWith(book.authors);
            pagesInput.replaceWith(book.pageCount);
            priceInput.replaceWith(book.price);

            // Revert the checkbox back to the original state and disable it
            const isActiveCheckbox = `<input type="checkbox" class="is-active-checkbox" data-book-id="${book.id}" ${book.isActive ? 'checked' : ''} disabled>`;
            ActiveCheckBox.replaceWith(isActiveCheckbox);

            const isEbookCheckBox = `<input type="checkbox" class="is-ebook-checkbox" data-book-id="${book.id}" ${book.isEbook ? 'checked' : ''} disabled>`;
            EbookCheckBox.replaceWith(isEbookCheckBox);

            // Change buttons back to Update Course button
            buttonCell.html(`<button class="Edit-book" data-book-id="${book.id}">Edit Book</button>`);
        }

        // Insert new book event listener
        $('#insertNewBokBTN').click(function () {
            popUpNewBookForm();
        });

        // Pop up insert new book form
        function popUpNewBookForm() {
            var url = "insertNewBook.html";
            var width = 600;
            var height = 1000;
            var left = (screen.width - width) / 2;
            var top = (screen.height - height) / 2;
            var features = `width=${width}, height=${height}, left=${left}, top=${top}, resizable=yes, scrollbars=yes`;

            window.open(url, "_blank", features);
        }
    }
});
