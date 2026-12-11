export{};
// Parent Interface
interface Employee {
    id: number;
    name: string;
    salary: number;

    displayDetails(): void;
    calculateSalary(): void;
}

// Developer Interface
interface Developer extends Employee {
    writeCode(): void;
    debugCode(): void;
}

// Test Interface
interface Test extends Employee {
    manualTesting(): void;
    findBugs(): void;
}

// SeniorDeveloper Interface
interface SeniorDeveloper extends Developer {
    reviewCode(): void;
    designSystem(): void;
}

// AutomationTester Interface
interface AutomationTester extends Test {
    writeTestScript(): void;
    executeScript(): void;
}

// ProjectLead Class
class ProjectLead implements SeniorDeveloper, AutomationTester {

    id: number;
    name: string;
    salary: number;

    constructor(id: number, name: string, salary: number) {
        this.id = id;
        this.name = name;
        this.salary = salary;
    }

    // Employee Methods
    displayDetails(): void {
        console.log("Employee ID:", this.id);
        console.log("Employee Name:", this.name);
        console.log("Employee Salary:", this.salary);
    }

    calculateSalary(): void {
        console.log("Annual Salary:", this.salary * 12);
    }

    // Developer Methods
    writeCode(): void {
        console.log(this.name, "is writing code...");
    }

    debugCode(): void {
        console.log(this.name, "is debugging code...");
    }

    // Test Methods
    manualTesting(): void {
        console.log(this.name, "is performing manual testing...");
    }

    findBugs(): void {
        console.log(this.name, "is finding bugs...");
    }

    // SeniorDeveloper Methods
    reviewCode(): void {
        console.log(this.name, "is reviewing code...");
    }

    designSystem(): void {
        console.log(this.name, "is designing the system...");
    }

    // AutomationTester Methods
    writeTestScript(): void {
        console.log(this.name, "is writing test scripts...");
    }

    executeScript(): void {
        console.log(this.name, "is executing test scripts...");
    }

    // ProjectLead Methods
    assignTasks(): void {
        console.log(this.name, "is assigning tasks...");
    }

    monitorProject(): void {
        console.log(this.name, "is monitoring the project...");
    }

    generateReport(): void {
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
