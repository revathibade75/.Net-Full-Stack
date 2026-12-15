function University(arg:Function){
    console.log("University Decorator executed...");
    console.log("Class Name:", arg.name);
}
@University
export class college{
    name:string;
    constructor(name:string){
        this.name = name;
        console.log(name);
        
        console.log("College Object Created");
    }
}