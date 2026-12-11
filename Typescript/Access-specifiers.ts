// class College{
//     public name?:string;
//     public location?:string;

//     public constructor(name:string, location:string){
//         this.name = name;
//         this.location=location;

//     }
//     public getLocation():string|undefined{
//         return this.location;
//     }
    
// }
// let c1 = new College("SRGEC", "Gudlavalleru");
// console.log(c1.getLocation());

class College{
    private name?:string;
    private location?:string;
    private static c2?:College;
    private static count:number=0;
    private constructor(name: string, location:string){
        this.name=name;
        this.location=location;

    }
    public static createObject(name:string, loc:string):College | undefined{
        if(this.count<1){
            this.c2=new College(name, loc);
            this.count++;
            return this.c2;


        }
        else{
            console.log("Failed to create object limit reached");
            
        }
    }

}
class City{
    protected name?:string;
    protected state?:string;
    constructor(name:string, state:string){
        this.name=name;
        this.state=state;

    }
    protected display(){
        console.log(this.name);
        console.log(this.state);
        
        
    }
}
let c1=new City("vijayawada", "AP");