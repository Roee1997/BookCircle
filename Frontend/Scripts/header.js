document.addEventListener("DOMContentLoaded", function () {
    checkLoginStatus();

    $('#logOutBTN').click(Logout);

    $('#loginBTN').click(function () {
        popUploginForm();
    });

    $('#registerBTN').click(function () {
        popUpRegisterForm();
    });

    $('#adminBTN').click(function () {
        var userDetails = localStorage.getItem("loggedUser");
        var parsedUserJson = JSON.parse(userDetails);
        if (userDetails == null || parsedUserJson.isAdmin == false) {
            Swal.fire({
                title: 'Access Denied',
                text: 'You are not an admin',
                icon: 'warning',
                confirmButtonText: 'OK'
            });
            return;
        }
        if (parsedUserJson.isAdmin == 1) {
            window.location.href = "admin.html";
        }
    });

    function checkLoginStatus() {
        $('#logOutBTN').click(Logout);
        if (localStorage.getItem("loggedUser")) {
            $('#loginBTN').hide();
            $('#registerBTN').hide();
            $('#logOutBTN').show();

        } else {
            $('#loginBTN').show();
            $('#registerBTN').show();
            $('#logOutBTN').hide();
        }
        if (localStorage.getItem("loggedUser") != null) {
            let loggedUserString = localStorage.getItem('loggedUser');
            let loggedUser = JSON.parse(loggedUserString);
            if (loggedUser.isAdmin == 1) {
                $("#adminBTN").show();
            }
            else if (loggedUser.id != 1) {
                $("#adminBTN").hide();
            }

        }
        else {
            $("#adminBTN").hide();
        }

    }

    function popUploginForm() {
        var url = "loginForm.html";
        var width = 600;
        var height = 600;
        var left = (screen.width - width) / 2;
        var top = (screen.height - height) / 2;
        var features = `width=${width}, height=${height}, left=${left}, top=${top}, resizable=yes, scrollbars=yes`;

        window.open(url, "_blank", features);
    }

    function popUpRegisterForm() {
        var url = "RegisterForm.html";
        var width = 600;
        var height = 600;
        var left = (screen.width - width) / 2;
        var top = (screen.height - height) / 2;
        var features = `width=${width}, height=${height}, left=${left}, top=${top}, resizable=yes, scrollbars=yes`;

        window.open(url, "_blank", features);
    }

    function Logout() {
        if (localStorage.getItem("loggedUser")) {
            localStorage.removeItem("loggedUser");
            Swal.fire({
                title: 'Logged Out',
                text: 'Disconnected successfully',
                icon: 'success',
                confirmButtonText: 'OK'
            }).then(() => {
                location.reload();
                window.location.href = "homePage.html";
            });
        }
    }

    // Active Navigation Button Highlighting
    function setActiveNavButton() {
        // Get current page filename
        const currentPage = window.location.pathname.split('/').pop().toLowerCase();

        // Remove active class from all navigation buttons
        $('#header .navbar-nav button, #header .header-right button, #header ul button').removeClass('nav-active');

        // Map page filenames to button selectors
        const pageButtonMap = {
            'homepage.html': '#header .navbar-nav button:has(a[href*="homePage.html"]), #header .header-right button:has(a[href*="homePage.html"])',
            'mylibrary.html': '#myLibraryBTN',
            'authors.html': '#header .navbar-nav button:has(a[href*="authors.html"]), #header .header-right button:has(a[href*="authors.html"])',
            'quizes.html': '#quizBTN',
            'admin.html': '#adminBTN',
            'bookdetails.html': '#header .navbar-nav button:has(a[href*="homePage.html"]), #header .header-right button:has(a[href*="homePage.html"])', // Treat as Home
        };

        // Add active class to matching button
        const buttonSelector = pageButtonMap[currentPage];
        if (buttonSelector) {
            $(buttonSelector).addClass('nav-active');
        }
    }

    // Call on page load
    setActiveNavButton();
});
