"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.User = void 0;
class User {
    constructor(userId, name, email) {
        this.accountStatus = "Active";
        this.userId = userId;
        this.name = name;
        this.email = email;
    }
    // Concrete method
    login() {
        console.log(`${this.name} logged in successfully.`);
    }
    // Protected property accessed through subclass
    checkAccountStatus() {
        console.log("Account Status:", this.accountStatus);
    }
}
exports.User = User;
