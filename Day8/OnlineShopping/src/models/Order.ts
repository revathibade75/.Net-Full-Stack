
export class Order {
    constructor(
        public orderId: string,
        public customerId: number,
        public productName: string,
        public quantity: number,
        public totalAmount: number
    ) {}

    public displayOrder(): void {
        console.log("Order ID:", this.orderId);
        console.log("Customer ID:", this.customerId);
        console.log("Product:", this.productName);
        console.log("Quantity:", this.quantity);
        console.log("Total Amount: Rs.", this.totalAmount);
    }
}
