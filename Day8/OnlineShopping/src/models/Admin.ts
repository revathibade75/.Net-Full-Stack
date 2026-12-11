
import { User } from "./User";
import { Product } from "./Product";
import { ProductOperations } from "../interfaces/ProductOperations";
import { Storage } from "../generics/Storage";

export class Admin extends User implements ProductOperations {

    constructor(
        userId: number,
        name: string,
        email: string,
        private products: Storage<Product>
    ) {
        super(userId, name, email);
    }

    public displayRole(): void {
        console.log("Role: Administrator");
        console.log("Admin Name:", this.name);
        this.checkAccountStatus();
    }

    // Add Product
    public addProduct(product: Product): void {
        this.products.addItem(product);
        console.log("Product added successfully.");
    }

    // Update Product
    public updateProduct(
        productId: number,
        newName: string,
        newPrice: number
    ): void {

        const product = this.products.getAllItems().find(
            p => p.getProductId() === productId
        );

        if (!product) {
            console.log("Product not found!");
            return;
        }

        try {
            product.setPrice(newPrice);
            product.setProductName(newName);

            console.log("Product updated successfully.");
        } catch (error) {
            console.log(
                error instanceof Error ? error.message : error
            );
        }
    }

    // Delete Product
    public deleteProduct(productId: number): void {

        const index = this.products.getAllItems().findIndex(
            p => p.getProductId() === productId
        );

        if (index === -1) {
            console.log("Product not found!");
            return;
        }

        this.products.removeItem(index);

        console.log("Product deleted successfully.");
    }
}
