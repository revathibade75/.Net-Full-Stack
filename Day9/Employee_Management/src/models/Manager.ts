
import Employee from "./Employee";

class Manager extends Employee {

    teamSize: number;
    designation: string;

    constructor(
        id: number,
        name: string,
        email: string,
        salary: number,
        skills: string[],
        teamSize: number
    ) {
        super(id, name, email, salary, skills);

        this.teamSize = teamSize;
        this.designation = "Project Manager";
    }

    displayManagerDetails(): void {

        console.log("\nManager Details");
        console.log("Name:", this.name);
        console.log("Designation:", this.designation);
        console.log("Team Size:", this.teamSize);
        console.log("Salary:", this.salary);
    }
}

// Default export
export default Manager;
