function course(target:Function){
    console.log("Course Decorator executed...");
    console.log("Class Nametarget :", target);
    
    
}

@course
export class Subject{
    name:string;
    constructor(name:string){
        this.name = name;
        console.log("Subject Object Created");
        
    }
}


