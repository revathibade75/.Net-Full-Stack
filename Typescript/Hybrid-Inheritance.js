"use strict";
// ProjectLead Class
class ProjectLead {
    id;
    name;
    salary;
    constructor(id, name, salary) {
        this.id = id;
        this.name = name;
        this.salary = salary;
    }
    // Employee Methods
    displayDetails() {
        console.log("Employee ID:", this.id);
        console.log("Employee Name:", this.name);
        console.log("Employee Salary:", this.salary);
    }
    calculateSalary() {
        console.log("Annual Salary:", this.salary * 12);
    }
    // Developer Methods
    writeCode() {
        console.log(this.name, "is writing code...");
    }
    debugCode() {
        console.log(this.name, "is debugging code...");
    }
    // Test Methods
    manualTesting() {
        console.log(this.name, "is performing manual testing...");
    }
    findBugs() {
        console.log(this.name, "is finding bugs...");
    }
    // SeniorDeveloper Methods
    reviewCode() {
        console.log(this.name, "is reviewing code...");
    }
    designSystem() {
        console.log(this.name, "is designing the system...");
    }
    // AutomationTester Methods
    writeTestScript() {
        console.log(this.name, "is writing test scripts...");
    }
    executeScript() {
        console.log(this.name, "is executing test scripts...");
    }
    // ProjectLead Methods
    assignTasks() {
        console.log(this.name, "is assigning tasks...");
    }
    monitorProject() {
        console.log(this.name, "is monitoring the project...");
    }
    generateReport() {
        console.log(this.name, "is generating the report...");
    }
}
// Creating ProjectLead Object
let lead = new ProjectLead(101, "Rahul", 80000);
console.log("\n===== EMPLOYEE DETAILS =====");
lead.displayDetails();
lead.calculateSalary();
console.log("\n===== DEVELOPER DETAILS =====");
lead.writeCode();
lead.debugCode();
console.log("\n===== TESTER DETAILS =====");
lead.manualTesting();
lead.findBugs();
console.log("\n===== SENIOR DEVELOPER DETAILS =====");
lead.reviewCode();
lead.designSystem();
console.log("\n===== AUTOMATION TESTER DETAILS =====");
lead.writeTestScript();
lead.executeScript();
console.log("\n===== PROJECT LEAD DETAILS =====");
lead.assignTasks();
lead.monitorProject();
lead.generateReport();
