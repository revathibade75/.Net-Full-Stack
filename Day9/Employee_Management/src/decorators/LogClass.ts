
export function LogClass<T extends Function>(target: T): T {
    console.log("Class Decorator Executed...");
    console.log("Class Name:", target.name);

    return target;
}
