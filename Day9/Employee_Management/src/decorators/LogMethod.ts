
export function LogMethod(
    target: object,
    propertyKey: string,
    descriptor: PropertyDescriptor
): PropertyDescriptor {

    const originalMethod =
        descriptor.value as (...args: unknown[]) => unknown;

    descriptor.value = function (
        this: unknown,
        ...args: unknown[]
    ) {
        console.log(`Method ${propertyKey} is executed...`);

        return originalMethod.apply(this, args);
    };

    return descriptor;
}
