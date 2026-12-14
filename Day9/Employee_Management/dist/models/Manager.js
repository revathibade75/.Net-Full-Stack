"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
const Employee_1 = __importDefault(require("./Employee"));
class Manager extends Employee_1.default {
    constructor(id, name, email, salary, skills, teamSize) {
        super(id, name, email, salary, skills);
        this.teamSize = teamSize;
        this.designation = "Project Manager";
    }
    displayManagerDetails() {
        console.log("\nManager Details");
        console.log("Name:", this.name);
        console.log("Designation:", this.designation);
        console.log("Team Size:", this.teamSize);
        console.log("Salary:", this.salary);
    }
}
// Default export
exports.default = Manager;
