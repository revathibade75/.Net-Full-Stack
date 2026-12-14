
import { LogClass } from "../decorators/LogClass";
import { Required } from "../decorators/Required";

// Interface
export interface EmployeeDetails {
    id: number;
    name: string;
    email: string;
    salary: number;
}

// Type alias and union type
export type EmployeeStatus = "Active" | "Inactive" | "On Leave";

// Class decorator
@LogClass
export class Employee implements EmployeeDetails {

    // Property decorators
    @Required
    id: number;

    @Required
    name: string;

    @Required
    email: string;

    // Primitive types
    salary: number;
    isActive: boolean;

    // Array type
    skills: string[];

    // Optional property
    phone?: string;

    // Union type
    status: EmployeeStatus;

    constructor(
        id: number,
        name: string,
        email: string,
        salary: number,
        skills: string[],
        phone?: string
    ) {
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
    getDetails(): string {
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
    validateEmployee(): boolean {

        return (
            this.id !== undefined &&
            this.id > 0 &&
            this.name.trim() !== "" &&
            this.email.trim() !== "" &&
            /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(this.email)
        );
    }
}

// Default export
export default Employee;
