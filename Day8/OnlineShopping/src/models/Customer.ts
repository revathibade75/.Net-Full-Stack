
import { User } from "./User";
import { Product } from "./Product";
import { Order } from "./Order";
import { Storage } from "../generics/Storage";
import { ShoppingUtils } from "../utils/ShoppingUtils";

export class Customer extends User {

    constructor(
        userId: number,
        name: string,
        email: string,
        private products: Storage<Product>,
        private orders: Storage<Order>
    ) {
        super(userId, name, email);
    }

    // Method overriding
    public displayRole(): void {
        console.log("Role: Customer");
        console.log("Customer Name:", this.name);
        this.checkAccountStatus();
    }

    // View available products
    public viewProducts(): void {
        console.log("\n--- Available Products ---");

        this.products.getAllItems().forEach(product => {
            product.displayProduct();
            console.log("-------------------");
        });
    }

    // Method overloading
    public placeOrder(productName: string): void;

    public placeOrder(
        productName: string,
        quantity: number
    ): void;

    public placeOrder(
        productName: string,
        quantity: number,
        couponCode: string
    ): void;

    public placeOrder(
        productName: string,
        quantity: number = 1,
        couponCode?: string
    ): void {

        if (quantity <= 0 || !Number.isInteger(quantity)) {
            console.log("Invalid quantity.");
            return;
        }

        const product = this.products.getAllItems().find(
            p => p.getProductName().toLowerCase() ===
                 productName.toLowerCase()
        );

        if (!product) {
            console.log("Product not found!");
            return;
        }

        const subtotal = ShoppingUtils.calculateTotal(
            product.getPrice(),
            quantity
        );

        let discount = 0;

        if (couponCode === "SAVE10") {
            discount = ShoppingUtils.calculateDiscount(
                subtotal,
                10
            );
        } else if (couponCode) {
            console.log("Invalid coupon code. No discount applied.");
        }

        const finalAmount = subtotal - discount;

        const order = new Order(
            ShoppingUtils.generateOrderId(),
            this.userId,
            productName,
            quantity,
            finalAmount
        );

        this.orders.addItem(order);

        console.log("\n--- Order Placed Successfully ---");
        console.log("Product:", productName);
        console.log("Quantity:", quantity);
        console.log("Subtotal: Rs.", subtotal);
        console.log("Discount: Rs.", discount);
        console.log("Final Amount: Rs.", finalAmount);
        console.log("Coupon:", couponCode || "Not Applied");
        console.log("Order ID:", order.orderId);
    }

    public viewOrders(): void {
        console.log("\n--- Customer Orders ---");

        const customerOrders = this.orders.getAllItems().filter(
            order => order.customerId === this.userId
        );

        if (customerOrders.length === 0) {
            console.log("No orders found.");
            return;
        }

        customerOrders.forEach(order => order.displayOrder());
    }
}
