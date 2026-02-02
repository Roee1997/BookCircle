$(document).ready(function () {
    $('#loginForm').submit(sendLoginInfoToServer);
    $('#registerFromLoginBTN').click(function () {
        popUpRegisterForm();
    });
});

//pop up the registration form from login form
function popUpRegisterForm() {
    var url = "RegisterForm.html";
    var width = 600;
    var height = 600;
    var left = (screen.width - width) / 2;
    var top = (screen.height - height) / 2;
    var features = `width=${width}, height=${height}, left=${left}, top=${top}, resizable=yes, scrollbars=yes`;

    // Open the registration form page in a pop-up window
    window.open(url, "_blank", features);

    window.close();
}

//send login details to server
function sendLoginInfoToServer(event) {
    event.preventDefault();

    var data = {
        id: 1,
        name: "string",
        email: $('#emailLogTB').val(),
        password: $('#passwordLogTB').val(),
        isAdmin: false,
        isActive: true
    };
    console.log(data);

    const api = "https://localhost:7028/api/Users/login";
    ajaxCall("POST", api, JSON.stringify(data), sendLoginInfoToServerSCB, sendLoginInfoToServerECB);
    return false;

    function sendLoginInfoToServerSCB(data) {
        if (!data) {
            Swal.fire({
                title: 'Not Registered',
                text: 'This user is not registered',
                icon: 'warning',
                confirmButtonText: 'OK'
            });
        } else {
            const loggedUser = {
                id: data.id,
                name: data.name,
                email: data.email,
                isAdmin: data.isAdmin,
                isActive: data.isActive
            };
            console.log(loggedUser);
            Swal.fire({
                title: 'Success!',
                text: 'You have been logged in',
                icon: 'success',
                confirmButtonText: 'OK'
            }).then(() => {
                window.opener.location.reload();
                window.close();
                localStorage.setItem("loggedUser", JSON.stringify(loggedUser));
            });
        }
    }

    function sendLoginInfoToServerECB(err) {
        console.log(err);
        Swal.fire({
            title: 'Error!',
            text: 'Failed to log in. Please try again.',
            icon: 'error',
            confirmButtonText: 'OK'
        });
    }
}
