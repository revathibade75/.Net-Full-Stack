"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Required = Required;
function Required(target, propertyKey) {
    const values = new WeakMap();
    Object.defineProperty(target, propertyKey, {
        get: function () {
            return values.get(this);
        },
        set: function (value) {
            if (value === undefined ||
                value === null ||
                value === "") {
                console.log(`${propertyKey} is required!`);
                values.set(this, undefined);
            }
            else {
                console.log(`${propertyKey} validation successful.`);
                values.set(this, value);
            }
        },
        enumerable: true,
        configurable: true
    });
}
