$(document).ready(function () {
    $('#insertBookForm').submit(function (event) {
        console.log("Form submit event triggered");
        event.preventDefault(); // Prevent the form from refreshing
        insertBook(); // Call the insertBook function
    });
});

//insert new book
function insertBook() {
    console.log("Insert book function called");
    var newBook = {
        Id: 1,
        Title: $('#titleTB').val(),
        Publisher: $('#publisherTB').val(),
        Authors: $('#authorsTB').val(),
        PublishDate: "12",
        Description: $('#descriptionTB').val(),
        ImageReference: $('#ImageReferenceTB').val(),
        Categories: $('#CategoriesTB').val(),
        Language: $('#languageTB').val(),
        PageCount: $('#pageCountTB').val(),
        Price: $('#priceTB').val(),
        IsEbook: $('#isEbookTB').is(':checked'),
        IsActive: true
    };
    newAuthor = {
        id: 1,
        name: $('#authorsTB').val(),
        gender: $('#authorsGenderTB').val(),
        nationality: $('#authorNationalityTB').val(),
        dateOfBirth: $('#authordateOfBirthTB').val(),
    };
    
    const api = 'https://localhost:7028/api/Books/insertNewBook';
    ajaxCall("POST", api, JSON.stringify(newBook), insertBookSCB, insertBookECB);
    
}

//insert book SCB
function insertBookSCB(result) {
    //insert new author
    const api = 'https://localhost:7028/api/Authors/insertNewAuthor';
    ajaxCall("POST", api, JSON.stringify(newAuthor), insertNewAuthorSCB, insertNewAuthorECB);
    console.log("Success callback:", result);
    window.close();
}
//insert new book ECB
function insertBookECB(err) {
    console.log("Error callback:", err);
}

//insert new author SCB
function insertNewAuthorSCB(res) {
    console.log(res);
    //update the author and books table
    const rebuildAPI = 'https://localhost:7028/api/Authors/updateAuthorsAndBooksTable';
    ajaxCall("POST", rebuildAPI,null, rebuildSCB,rebuildECB)
   
}
//insert new author ECB
function insertNewAuthorECB(err) {
    console.log(err);
}

//update the author and books table SCB
function rebuildSCB(res) {
    console.log(res);
}
//update the author and books table ECB
function rebuildECB(err) {
    console.log(err);
}


