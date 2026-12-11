
export {};

interface Developer {
    develop(): void;
}

interface Tester {
    test(): void;
}

interface Designer {
    design(): void;
}

interface TeamMember {
    attendMeeting(): void;
}

// ProjectLead class implementing multiple interfaces
class ProjectLead implements Developer, Tester, Designer, TeamMember {

    name: string;

    constructor(name: string) {
        this.name = name;
    }

    develop(): void {
        console.log(this.name, "is developing the application");
    }

    test(): void {
        console.log(this.name, "is testing the application");
    }

    design(): void {
        console.log(this.name, "is designing the application");
    }

    attendMeeting(): void {
        console.log(this.name, "is attending the team meeting");
    }

    displayDetails(): void {
        console.log("Project Lead:", this.name);
    }
}

// ApplicationTeam inherits ProjectLead
class ApplicationTeam extends ProjectLead {

    manageProject(): void {
        console.log(this.name, "is managing the project");
    }
}

// Creating ProjectLead object
let lead = new ProjectLead("Revathi");

lead.displayDetails();
lead.develop();
lead.test();
lead.design();
lead.attendMeeting();

// Creating ApplicationTeam object
let team = new ApplicationTeam("Revathi");

team.displayDetails();
team.manageProject();
team.develop();
team.test();
team.design();
team.attendMeeting();
