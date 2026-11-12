const loginForm = document.querySelector(".login-card form");

if (loginForm) {
    loginForm.addEventListener("submit", function (event) {

        const userName = document.getElementById("UserName");
        const password = document.getElementById("Password");

        if (!userName.value.trim()) {
            event.preventDefault();
            userName.focus();
            return;
        }

        if (!password.value.trim()) {
            event.preventDefault();
            password.focus();
        }

    });
}