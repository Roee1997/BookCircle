$(document).ready(function () {
    $('#registerForm').submit(sendUserInfoToServer);
});

//send the details of new user to the server
function sendUserInfoToServer() {

    var email = $('#emailTB').val();
    var password = $('#passwordTB').val();

    var emailRegex = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
    var passwordRegex = /^.{4,}$/;

    if (!emailRegex.test(email)) {
        Swal.fire({
            title: 'Invalid Email',
            text: 'Please enter a valid email address',
            icon: 'warning',
            confirmButtonText: 'OK'
        });
        return false;
    }

    if (!passwordRegex.test(password)) {
        Swal.fire({
            title: 'Weak Password',
            text: 'Please enter a password with at least 4 characters',
            icon: 'warning',
            confirmButtonText: 'OK'
        });
        return false;
    }

    var data = {
        id: 1,
        name: $('#NameTB').val(),
        email: $('#emailTB').val(),
        password: $('#passwordTB').val(),
        isAdmin: false,
        isActive: true
    };

    console.log(data);

    const api = "https://localhost:7028/api/Users/register";
    ajaxCall("POST", api, JSON.stringify(data), sendUserInfoToServerSCB, sendUserInfoToServerECB);
    return false;

    function sendUserInfoToServerSCB(data) {
        if (data) {
            console.log(data);
            Swal.fire({
                title: 'Registration Successful',
                text: 'You have been registered and logged in',
                icon: 'success',
                confirmButtonText: 'OK'
            }).then(() => {
                const loggedUser = {
                    id: data.id,
                    name: data.name,
                    email: data.email,
                    isAdmin: data.isAdmin,
                    isActive: true
                };

                localStorage.setItem("loggedUser", JSON.stringify(loggedUser));

                window.close();
                window.opener.location.reload();
            });
        }
    }

    function sendUserInfoToServerECB(err) {
        console.log(err);
        Swal.fire({
            title: 'Registration Failed',
            text: 'Email already exists',
            icon: 'error',
            confirmButtonText: 'OK'
        });
    }
}
