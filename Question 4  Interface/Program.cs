using Q4_Interface;

IPayment cash = new CashPayment();
IPayment esewa = new EsewaPayment();

cash.Pay(1500);
esewa.Pay(1500);