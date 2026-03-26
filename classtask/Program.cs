using classtask;

Order order1 = new OnlineOrder(1);
        order1.products.Add(new Product(20, 3));
        order1.products.Add(new Product(15, 2));

        Order order2 = new StoreOrder(2);
        order2.products.Add(new Product(50, 1));
        order2.products.Add(new Product(30, 2));

        order1.PrintOrderInfo();
        Console.WriteLine();
        order2.PrintOrderInfo();





