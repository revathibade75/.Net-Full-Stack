
export function Required(
    target: object,
    propertyKey: string
): void {

    const values = new WeakMap<object, unknown>();

    Object.defineProperty(target, propertyKey, {

        get: function (this: object): unknown {
            return values.get(this);
        },

        set: function (this: object, value: unknown): void {

            if (
                value === undefined ||
                value === null ||
                value === ""
            ) {
                console.log(`${propertyKey} is required!`);
                values.set(this, undefined);
            } else {
                console.log(
                    `${propertyKey} validation successful.`
                );
                values.set(this, value);
            }
        },

        enumerable: true,
        configurable: true
    });
}
