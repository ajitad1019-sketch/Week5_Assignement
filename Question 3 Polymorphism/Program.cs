using Q3_Polymorphism;

// Base class references pointing to derived class objects
Notification email = new EmailNotification();
Notification sms = new SmsNotification();
Notification push = new PushNotification();

email.Send("Assignment submitted");  // EmailNotification's version
sms.Send("Assignment submitted");    // SmsNotification's version
push.Send("Assignment submitted");   // base Notification version (not overridden)