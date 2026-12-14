"use strict";
var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
Object.defineProperty(exports, "__esModule", { value: true });
exports.Employee = void 0;
const LogClass_1 = require("../decorators/LogClass");
const Required_1 = require("../decorators/Required");
// Class decorator
let Employee = class Employee {
    constructor(id, name, email, salary, skills, phone) {
        this.id = id;
        this.name = name;
        this.email = email;
        this.salary = salary;
        this.skills = skills;
        this.phone = phone;
        this.isActive = true;
        this.status = "Active";
    }
    // Function return type
    getDetails() {
        return `
        Employee ID: ${this.id}
        Name: ${this.name}
        Email: ${this.email}
        Salary: Rs.${this.salary}
        Skills: ${this.skills.join(", ")}
        Phone: ${this.phone ?? "Not provided"}
        Status: ${this.status}
        `;
    }
    // Property validation
    validateEmployee() {
        return (this.id !== undefined &&
            this.id > 0 &&
            this.name.trim() !== "" &&
            this.email.trim() !== "" &&
            /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(this.email));
    }
};
exports.Employee = Employee;
__decorate([
    Required_1.Required
], Employee.prototype, "id", void 0);
__decorate([
    Required_1.Required
], Employee.prototype, "name", void 0);
__decorate([
    Required_1.Required
], Employee.prototype, "email", void 0);
exports.Employee = Employee = __decorate([
    LogClass_1.LogClass
], Employee);
// Default export
exports.default = Employee;
