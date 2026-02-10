// 1
// int fact(int number)
// {
//     if(number<=1)
//     {
//         return 1;
//     }
//     else
//     {
//         return number*fact(number-1);
//     }
// }
// Console.WriteLine(fact(5));


// 2
// int fiba(int n)
// {
//         if (n == 0)
//             return 0;
//         if (n == 1)
//             return 1;

//         return fiba(n - 1) + fiba(n - 2);
// }   
// Console.WriteLine(fiba(6));

// 3
// int dfac(int num)
// {

//     if(num<=1)
//     {
//         return 1;
//     }
//     else
//     {
//         return num*dfac(num-2);
//     }
// }
// Console.WriteLine(dfac(9)); 


// hw
// 1
// void sum(int a)
// {
//     if (a <= 0)
//     {
//         return;
//     }
//     sum(a - 1);
//         Console.Write(a+" ");
// }
// sum(10);


// 2
// void sum(int a)
// {
//     if (a <= 0)
//     {
//         return;
//     }
//        Console.Write(a+" ");
//     sum(a - 1);
     
// }
// sum(10);

// 3
// int fact(int number)
// {
//     if(number<=1)
//     {
//         return 1;
//     }
//     else
//     {
//         return number+fact(number-1);
//     }
// }
// Console.WriteLine(fact(10));


//4
//  void fact(int a)
//{
//    if(a == 0)
//    {
//        return;
//    }
//  
//    
//    fact(a/10);
//    Console.WriteLine(a%10);
//}
//int  a=Convert.ToInt32(Console.ReadLine());
//  fact(a);

// 5
// int num( int a)
// {
//     if(a<=0)
//     {
//         return 1;
//     }
//     else
//     {
//         return a%10;
//     }
// }
// System.Console.WriteLine(num(1234));