export class User {
    constructor(userDetails) {
        this.userDetails = userDetails;
    }
    getUser() {
        return this.userDetails;
    }
}
export function callUsers(details) {
    let u1 = new User(details);
    return u1.getUser();
}
//# sourceMappingURL=Users.js.map