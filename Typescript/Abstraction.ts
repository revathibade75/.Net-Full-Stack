
interface Transaction {
    UPI(totalPrice: number): void | boolean;
    netBanking(totalPrice: number): void | boolean;
    cardPayment(totalPrice: number): void | boolean;
}

// Abstract class 1
abstract class UPIPaymentProcess implements Transaction {

    UPI(totalPrice: number): boolean {
        console.log(totalPrice, "Payment process using UPI");
        return true;
    }

    abstract netBanking(totalPrice: number): boolean;
    abstract cardPayment(totalPrice: number): boolean;
}

// Abstract class 2
abstract class NetBankingPaymentProcess extends UPIPaymentProcess {

    netBanking(totalPrice: number): boolean {
        console.log(totalPrice, "Payment process using Net Banking");
        return true;
    }

    abstract cardPayment(totalPrice: number): boolean;
}

// Concrete class
class CardPaymentProcess extends NetBankingPaymentProcess {

    cardPayment(totalPrice: number): boolean {
        console.log(totalPrice, "Payment process using Card");
        return true;
    }
}

// Final class
class PaymentProcess extends CardPaymentProcess {

    transactionSuccess(): void {
        console.log("Transaction successful...");
    }

    transactionFailed(): void {
        console.log("Transaction failed...");
    }
}

// Object creation
let p1 = new PaymentProcess();

p1.UPI(4500);
p1.netBanking(5000);
p1.cardPayment(9500);

p1.transactionSuccess();
