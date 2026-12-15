
let count: number = 0;

let intervalId = setInterval(() => {

    count++;

    // Generate random 6-digit OTP
    let otp: number = Math.floor(100000 + Math.random() * 900000);

    console.log("OTP Generation Executing...");
    console.log("Count:", count);
    console.log("OTP:", otp);

    if (count === 8) {
        clearInterval(intervalId);
        console.log("OTP Generation Completed!");
    }

}, 1000);
