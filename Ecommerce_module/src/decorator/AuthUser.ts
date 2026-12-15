

function Log(target:any, propertyKey:string, descriptor:PropertyDescriptor){
    console.log("Method Name:", propertyKey);

    let originalMethod = descriptor.value;
    console.log("Original Method:", originalMethod);

    descriptor.value = function(...a:any[]){
        console.log("Method started");
        let res=originalMethod(this, a);
        
        console.log(res);
        console.log("Method Ended");
    }
}

class Employee{
    @Log
    login(){
        console.log("Employee Logged In Successfully");


    }

}