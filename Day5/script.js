
// ======================================
// STEP 1: REGISTRATION
// ======================================

const registerForm = document.getElementById("registerForm");

if (registerForm) {

    registerForm.addEventListener("submit", function(event) {

        event.preventDefault();

        const name = document.getElementById("fullName").value.trim();
        const email = document.getElementById("regEmail").value.trim();
        const password = document.getElementById("regPassword").value;
        const confirmPassword = document.getElementById("confirmPassword").value;

        const message = document.getElementById("registerMessage");

        // Validate empty fields
        if (!name || !email || !password || !confirmPassword) {
            message.style.color = "red";
            message.textContent = "Please fill all fields.";
            console.log("Registration Failed: Empty fields");
            return;
        }

        // Validate email
        const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

        if (!emailPattern.test(email)) {
            message.style.color = "red";
            message.textContent = "Please enter a valid email.";
            console.log("Registration Failed: Invalid email");
            return;
        }

        // Validate password length
        if (password.length < 6) {
            message.style.color = "red";
            message.textContent = "Password must contain at least 6 characters.";
            console.log("Registration Failed: Weak password");
            return;
        }

        // Check password matching
        if (password !== confirmPassword) {
            message.style.color = "red";
            message.textContent = "Passwords do not match.";
            console.log("Registration Failed: Password mismatch");
            return;
        }

        // Check existing user
        const existingUser = JSON.parse(
            localStorage.getItem("registeredUser")
        );

        if (existingUser && existingUser.email.toLowerCase() === email.toLowerCase()) {
            message.style.color = "red";
            message.textContent = "Email is already registered.";
            console.log("Registration Failed: User already exists");
            return;
        }

        // Create user object
        const user = {
            name: name,
            email: email,
            password: password
        };

        // Store user details
        localStorage.setItem("registeredUser", JSON.stringify(user));

        message.style.color = "green";
        message.textContent = "Registration successful! Redirecting to Login...";

        console.log("Registration Successful!");
        console.log("Registered User:", {
            name: user.name,
            email: user.email
        });

        // Redirect to Login page
        setTimeout(function() {
            window.location.href = "login.html";
        }, 1500);

    });
}


// ======================================
// STEP 2: LOGIN
// ======================================

const loginForm = document.getElementById("loginForm");

if (loginForm) {

    loginForm.addEventListener("submit", function(event) {

        event.preventDefault();

        const email = document.getElementById("loginEmail").value.trim();
        const password = document.getElementById("loginPassword").value;

        const message = document.getElementById("loginMessage");

        // Retrieve registered user
        const storedUser = JSON.parse(
            localStorage.getItem("registeredUser")
        );

        // Check registered user
        if (!storedUser) {
            message.style.color = "red";
            message.textContent = "No registered user found. Please register first.";

            console.log("Login Failed: User not registered");
            return;
        }

        // Validate login credentials
        if (
            email.toLowerCase() === storedUser.email.toLowerCase() &&
            password === storedUser.password
        ) {

            // Create login session
            localStorage.setItem("loggedInUser", JSON.stringify({
                name: storedUser.name,
                email: storedUser.email
            }));

            message.style.color = "green";
            message.textContent = "Login successful! Redirecting...";

            console.log("Login Successful!");
            console.log("Logged-in User:", {
                name: storedUser.name,
                email: storedUser.email
            });

            // Redirect to Home page
            setTimeout(function() {
                window.location.href = "home.html";
            }, 1000);

        } else {

            message.style.color = "red";
            message.textContent = "Invalid email or password.";

            console.log("Login Failed: Invalid credentials");

        }

    });
}


// ======================================
// STEP 3: HOME PAGE AUTHENTICATION
// ======================================

if (window.location.pathname.endsWith("home.html")) {

    const session = JSON.parse(
        localStorage.getItem("loggedInUser")
    );

    // Prevent direct access
    if (!session) {

        alert("Please login first!");

        window.location.replace("login.html");

    } else {

        document.getElementById("welcomeMessage").textContent =
            "Welcome, " + session.name + "!";

        console.log("Home Page Access Granted");
        console.log("User Details:", {
            name: session.name,
            email: session.email
        });

    }
}


// ======================================
// STEP 4: LOGOUT
// ======================================

function logout() {

    // Clear login session only
    localStorage.removeItem("loggedInUser");

    console.log("Logout Successful!");

    alert("You have logged out successfully!");

    // Redirect to Login page
    window.location.replace("login.html");
}
