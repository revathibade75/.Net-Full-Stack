
export class Storage<T> {
    private items: T[] = [];

    public addItem(item: T): void {
        this.items.push(item);
    }

    public getItem(index: number): T {
        if (index < 0 || index >= this.items.length) {
            throw new Error("Invalid storage index.");
        }

        return this.items[index];
    }

    public getAllItems(): T[] {
        return [...this.items];
    }

    public removeItem(index: number): void {
        if (index < 0 || index >= this.items.length) {
            throw new Error("Invalid storage index.");
        }

        this.items.splice(index, 1);
    }
}
