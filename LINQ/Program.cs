using static L2O___D09.ListGenerators;

//Restriction Operators
//1. Find all products that are out of stock.
var outStockProducts = ProductList.Where(s => s.UnitsInStock == 0);
Console.WriteLine("Out of stock products :");
foreach (var item in outStockProducts)
{
    Console.WriteLine(item);
}
Console.WriteLine();
//==============================================
//2. Find all products that are in stock and cost more than 3.00 per unit.
var inStockBiggerThree = ProductList.Where(s => s.UnitsInStock > 0 && s.UnitPrice > 3);
Console.WriteLine("In stock with cost higher than 3 :");
foreach (var item in inStockBiggerThree)
{
    Console.WriteLine(item);
}
Console.WriteLine();
//==============================================
//3. Returns digits whose name is shorter than their value.
string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
var resArr = Arr.Select((name, index) => new { Index = index, Name = name })
                .Where(x => x.Name.Length < x.Index)
                .Select(x => x.Index);
Console.WriteLine("Digits whose name is shorter than their value : ");
Console.WriteLine(string.Join(" ", resArr));
Console.WriteLine();
//==============================================
//Element Operators
//1. get first product out of stock
var firstOutOfStock = ProductList.First(p => p.UnitsInStock == 0);
Console.WriteLine($"First product out of stock: {firstOutOfStock}");
Console.WriteLine();
//==============================================
//2. Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
var productLess1000 = ProductList.FirstOrDefault(p=>p.UnitPrice > 1000);
Console.WriteLine($"First product less than 1000: {productLess1000}");
Console.WriteLine();
//==============================================
//3. Retrieve the second number greater than 5
int[] intArr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
var numGreater5 = intArr.Where(i => i > 5).Skip(1).FirstOrDefault();
Console.WriteLine($"Second number greater than 5: {numGreater5}");
Console.WriteLine();
//==============================================
//Set Operators
//1. Find the unique Category names from Product List
var uniqueCatNames = ProductList.Select(p=>p.Category).Distinct().ToList();
Console.WriteLine("unique Category names:");
foreach (var catName in uniqueCatNames)
{
    Console.WriteLine($"{catName} ");
}
//==============================================
//2.Produce a Sequence containing the unique first letter from both product and customer names.
var uniqueFirstLetters = ProductList.Select(p => p.ProductName[0])
                            .Concat(CustomerList.Select(c => c.CompanyName[0]))
                            .Distinct()
                            .OrderBy(letter => letter);
Console.WriteLine("Unique first letters from product and customer names:");
foreach (var letter in uniqueFirstLetters)
{
    Console.Write($"{letter} ");
}
Console.WriteLine();
//==============================================
//3. Create one sequence that contains the common first letter from both product and customer names.
var commonFirstLetters = ProductList.Select(p => p.ProductName[0])
                            .Intersect(CustomerList.Select(c => c.CompanyName[0]))
                            .OrderBy(letter => letter);
Console.WriteLine("Common first letters from product and customer names:");
foreach (var letter in commonFirstLetters)
{
    Console.Write($"{letter} ");
}
Console.WriteLine();
//==============================================
//4. Create one sequence that contains the first letters of product names that are not also first letters of customer names.
var productOnlyFirstLetters = ProductList.Select(p => p.ProductName[0])
                                .Except(CustomerList.Select(c => c.CompanyName[0]))
                                .OrderBy(letter => letter);
Console.WriteLine("First letters of product names not in customer names:");
foreach (var letter in productOnlyFirstLetters)
{
    Console.Write($"{letter} ");
}
Console.WriteLine();
//==============================================
//5. Create one sequence that contains the last Three Characters in each names of all customers and products, including any duplicates
var lastThreeChars = ProductList.Select(p => p.ProductName.Length >= 3 ? p.ProductName.Substring(p.ProductName.Length - 3) : p.ProductName)
                        .Concat(CustomerList.Select(c => c.CompanyName.Length >= 3 ? c.CompanyName.Substring(c.CompanyName.Length - 3) : c.CompanyName));
Console.WriteLine("Last three characters of all product and customer names:");
foreach (var chars in lastThreeChars)
{
    Console.WriteLine($"{chars} ");
}
Console.WriteLine();
//==============================================
//LINQ - Aggregate Operators
//1. Uses Count to get the number of odd numbers in the array
int[] tArr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
var oddCount = tArr.Count(n => n % 2 != 0);
Console.WriteLine($"Number of odd numbers: {oddCount}");
Console.WriteLine();
//==============================================
//2. Return a list of customers and how many orders each has.
var customerOrderCounts = CustomerList.Select(c => new { CustomerName = c.CompanyName, OrderCount = c.Orders.Count() });
Console.WriteLine("Customers and their order counts:");
foreach (var customer in customerOrderCounts)
{
    Console.WriteLine($"{customer.CustomerName}: {customer.OrderCount} orders");
}
Console.WriteLine();
//==============================================
//3. Return a list of categories and how many products each has
var categoryProductCounts = ProductList.GroupBy(p => p.Category)
                            .Select(g => new { Category = g.Key, ProductCount = g.Count() });
Console.WriteLine("Categories and their product counts:");
foreach (var category in categoryProductCounts)
{
    Console.WriteLine($"{category.Category}: {category.ProductCount} products");
}
Console.WriteLine();
//==============================================
//4. Get the total of the numbers in an array.
var sum = tArr.Sum();
Console.WriteLine($"Sum of all numbers: {sum}");
Console.WriteLine();
//==============================================
//6. Get the total units in stock for each product category.
var categoryStockTotals = ProductList.GroupBy(p => p.Category)
                            .Select(g => new { Category = g.Key, TotalUnitsInStock = g.Sum(p => p.UnitsInStock) });
Console.WriteLine("Total units in stock by category:");
foreach (var category in categoryStockTotals)
{
    Console.WriteLine($"{category.Category}: {category.TotalUnitsInStock} units");
}
Console.WriteLine();
//==============================================
//8. Get the cheapest price among each category's products
var cheapestPricesByCategory = ProductList.GroupBy(p => p.Category)
                                    .Select(g => new { Category = g.Key, CheapestPrice = g.Min(p => p.UnitPrice) });
Console.WriteLine("Cheapest price by category:");
foreach (var category in cheapestPricesByCategory)
{
    Console.WriteLine($"{category.Category}: {category.CheapestPrice:C}");
}
Console.WriteLine();
//==============================================
//9. Get the products with the cheapest price in each category (Use Let)
var cheapestProductsByCategory = from p in ProductList
                                group p by p.Category into g
                                let minPrice = g.Min(p => p.UnitPrice)
                                select new { Category = g.Key, CheapestProducts = g.Where(p => p.UnitPrice == minPrice).ToList() };
Console.WriteLine("Cheapest products by category:");
foreach (var category in cheapestProductsByCategory)
{
    Console.WriteLine($"{category.Category}:");
    foreach (var product in category.CheapestProducts)
    {
        Console.WriteLine($"  - {product.ProductName}: {product.UnitPrice:C}");
    }
}
Console.WriteLine();
//==============================================
//11. Get the most expensive price among each category's products.
var mostExpensivePricesByCategory = ProductList.GroupBy(p => p.Category)
                                      .Select(g => new { Category = g.Key, MostExpensivePrice = g.Max(p => p.UnitPrice) });
Console.WriteLine("Most expensive price by category:");
foreach (var category in mostExpensivePricesByCategory)
{
    Console.WriteLine($"{category.Category}: {category.MostExpensivePrice:C}");
}
Console.WriteLine();
//==============================================
//12. Get the products with the most expensive price in each category.
var mostExpensiveProductsByCategory = from p in ProductList
                                     group p by p.Category into g
                                     let maxPrice = g.Max(p => p.UnitPrice)
                                     select new { Category = g.Key, MostExpensiveProducts = g.Where(p => p.UnitPrice == maxPrice).ToList() };
Console.WriteLine("Most expensive products by category:");
foreach (var category in mostExpensiveProductsByCategory)
{
    Console.WriteLine($"{category.Category}:");
    foreach (var product in category.MostExpensiveProducts)
    {
        Console.WriteLine($"  - {product.ProductName}: {product.UnitPrice:C}");
    }
}
Console.WriteLine();
//==============================================
//14. Get the average price of each category's products.
var avgPricesByCategory = ProductList.GroupBy(p => p.Category)
                            .Select(g => new { Category = g.Key, AveragePrice = g.Average(p => p.UnitPrice) });
Console.WriteLine("Average price by category:");
foreach (var category in avgPricesByCategory)
{
    Console.WriteLine($"{category.Category}: {category.AveragePrice:C}");
}
Console.WriteLine();
//==============================================
//LINQ - Ordering Operators
//1. Sort a list of products by name
var productsByName = ProductList.OrderBy(p => p.ProductName);
Console.WriteLine("Products sorted by name:");
foreach (var product in productsByName)
{
    Console.WriteLine($"{product.ProductName}");
}
Console.WriteLine();
//==============================================
//2. Uses a custom comparer to do a case-insensitive sort of the words in an array.
string[] wordsArr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
var caseInsensitiveSort = wordsArr.OrderBy(w => w, StringComparer.OrdinalIgnoreCase);
Console.WriteLine("Words sorted case-insensitively:");
foreach (var word in caseInsensitiveSort)
{
    Console.WriteLine($"{word}");
}
Console.WriteLine();
//==============================================
//3. Sort a list of products by units in stock from highest to lowest.
var productsByStockDesc = ProductList.OrderByDescending(p => p.UnitsInStock);
Console.WriteLine("Products sorted by units in stock (descending):");
foreach (var product in productsByStockDesc)
{
    Console.WriteLine($"{product.ProductName}: {product.UnitsInStock} units");
}
Console.WriteLine();
//==============================================
//4. Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
string[] digitsArr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
var digitsSorted = digitsArr.OrderBy(d => d.Length).ThenBy(d => d);
Console.WriteLine("Digits sorted by length then alphabetically:");
foreach (var digit in digitsSorted)
{
    Console.WriteLine($"{digit}");
}
Console.WriteLine();
//==============================================
//5. Sort first by word length and then by a case-insensitive sort of the words in an array.
string[] words2 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
var wordsByLengthThenCase = words2.OrderBy(w => w.Length).ThenBy(w => w, StringComparer.OrdinalIgnoreCase);
Console.WriteLine("Words sorted by length then case-insensitive:");
foreach (var word in wordsByLengthThenCase)
{
    Console.WriteLine($"{word}");
}
Console.WriteLine();
//==============================================
//6. Sort a list of products, first by category, and then by unit price, from highest to lowest.
var productsByCategoryAndPrice = ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
Console.WriteLine("Products sorted by category then price (descending):");
foreach (var product in productsByCategoryAndPrice)
{
    Console.WriteLine($"{product.Category} - {product.ProductName}: {product.UnitPrice:C}");
}
Console.WriteLine();
//==============================================
//7. Sort first by word length and then by a case-insensitive descending sort of the words in an array.
string[] wordsArr2 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
var wordsByLengthThenCaseDesc = wordsArr2.OrderBy(w => w.Length).ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);
Console.WriteLine("Words sorted by length then case-insensitive descending:");
foreach (var word in wordsByLengthThenCaseDesc)
{
    Console.WriteLine($"{word}");
}
Console.WriteLine();
//==============================================
//8. Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
string[] digitsArr2 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
var digitsWithILetterReversed = digitsArr2.Where(d => d.Length > 1 && d[1] == 'i').Reverse();
Console.WriteLine("Digits with second letter 'i' (reversed order):");
foreach (var digit in digitsWithILetterReversed)
{
    Console.WriteLine($"{digit}");
}
Console.WriteLine();
//==============================================
//LINQ - Partitioning Operators
//1. Get the first 3 orders from customers in Washington
var washingtonOrders = CustomerList.Where(c => c.Region == "WA")
                        .SelectMany(c => c.Orders)
                        .Take(3);
Console.WriteLine("First 3 orders from Washington customers:");
foreach (var order in washingtonOrders)
{
    Console.WriteLine($"Order ID: {order.OrderID}, Date: {order.OrderDate:d}, Total: {order.Total:C}");
}
Console.WriteLine();
//==============================================
//2. Get all but the first 2 orders from customers in Washington.
var washingtonOrdersSkip2 = CustomerList.Where(c => c.Region == "WA")
                               .SelectMany(c => c.Orders)
                               .Skip(2);
Console.WriteLine("All orders except first 2 from Washington customers:");
foreach (var order in washingtonOrdersSkip2)
{
    Console.WriteLine($"Order ID: {order.OrderID}, Date: {order.OrderDate:d}, Total: {order.Total:C}");
}
Console.WriteLine();
//==============================================
//3. Return elements starting from the beginning of the array until a number is hit that is less than its position in the array.
int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
var numbersUntilCondition = numbers.TakeWhile((n, index) => n >= index);
Console.WriteLine("Numbers until value is less than position:");
foreach (var num in numbersUntilCondition)
{
    Console.Write($"{num} ");
}
Console.WriteLine();
Console.WriteLine();
//==============================================
//4. Get the elements of the array starting from the first element divisible by 3.
var numbersFromDivisibleBy3 = numbers.SkipWhile(n => n % 3 != 0);
Console.WriteLine("Numbers starting from first element divisible by 3:");
foreach (var num in numbersFromDivisibleBy3)
{
    Console.Write($"{num} ");
}
Console.WriteLine();
Console.WriteLine();
//==============================================
//5. Get the elements of the array starting from the first element less than its position.
var numbersFromLessThanPosition = numbers.SkipWhile((n, index) => n >= index);
Console.WriteLine("Numbers starting from first element less than position:");
foreach (var num in numbersFromLessThanPosition)
{
    Console.Write($"{num} ");
}
Console.WriteLine();
Console.WriteLine();
//==============================================
//LINQ - Projection Operators
//1. Return a sequence of just the names of a list of products.
var productNames = ProductList.Select(p => p.ProductName);
Console.WriteLine("Product names:");
foreach (var name in productNames)
{
    Console.WriteLine($"{name}");
}
Console.WriteLine();
//==============================================
//2. Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types).
string[] words3 = { "aPPLE", "BlUeBeRrY", "cHeRry" };
var wordCases = words3.Select(w => new { Upper = w.ToUpper(), Lower = w.ToLower() });
Console.WriteLine("Word cases:");
foreach (var word in wordCases)
{
    Console.WriteLine($"Upper: {word.Upper}, Lower: {word.Lower}");
}
Console.WriteLine();
//==============================================
//3. Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.
var productInfo = ProductList.Select(p => new { p.ProductName, p.Category, Price = p.UnitPrice, p.UnitsInStock });
Console.WriteLine("Product information:");
foreach (var product in productInfo)
{
    Console.WriteLine($"{product.ProductName} - {product.Category}, Price: {product.Price:C}, Stock: {product.UnitsInStock}");
}
Console.WriteLine();
//==============================================
//4. Determine if the value of ints in an array match their position in the array.
int[] Arr2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
var numberPositionCheck = Arr2.Select((n, index) => new { Number = n, Index = index, InPlace = n == index });
Console.WriteLine("Number position check:");
Console.WriteLine("Number: In-place?");
foreach (var item in numberPositionCheck)
{
    Console.WriteLine($"{item.Number}: {item.InPlace}");
}
Console.WriteLine();
//==============================================
//5. Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.
int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
int[] numbersB = { 1, 3, 5, 7, 8 };
var numberPairs = from a in numbersA
                  from b in numbersB
                  where a < b
                  select new { A = a, B = b };
Console.WriteLine("Pairs where a < b:");
foreach (var pair in numberPairs)
{
    Console.WriteLine($"{pair.A} is less than {pair.B}");
}
Console.WriteLine();
//==============================================
//6. Select all orders where the order total is less than 500.00.
var smallOrders = CustomerList.SelectMany(c => c.Orders).Where(o => o.Total < 500m);
Console.WriteLine("Orders with total less than $500:");
foreach (var order in smallOrders)
{
    Console.WriteLine($"Order ID: {order.OrderID}, Total: {order.Total:C}");
}
Console.WriteLine();
//==============================================
//7. Select all orders where the order was made in 1998 or later.
var recentOrders = CustomerList.SelectMany(c => c.Orders).Where(o => o.OrderDate >= new DateTime(1998, 1, 1));
Console.WriteLine("Orders from 1998 or later:");
foreach (var order in recentOrders)
{
    Console.WriteLine($"Order ID: {order.OrderID}, Date: {order.OrderDate:d}, Total: {order.Total:C}");
}
Console.WriteLine();
//==============================================
//LINQ - Quantifiers
//1. Determine if any of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First) contain the substring 'ei'.
var wordsFromFile = File.ReadAllLines("../../../dictionary_english.txt");
var hasEI = wordsFromFile.Any(w => w.Contains("ei"));
Console.WriteLine($"Any words contain 'ei': {hasEI}");
Console.WriteLine();
//==============================================
//2. Return a grouped a list of products only for categories that have at least one product that is out of stock.
var categoriesWithOutOfStock = ProductList.GroupBy(p => p.Category)
                                .Where(g => g.Any(p => p.UnitsInStock == 0));
Console.WriteLine("Categories with out of stock products:");
foreach (var category in categoriesWithOutOfStock)
{
    Console.WriteLine($"{category.Key}:");
    foreach (var product in category)
    {
        Console.WriteLine($"  - {product.ProductName} (Stock: {product.UnitsInStock})");
    }
}
Console.WriteLine();
//==============================================
//3. Return a grouped a list of products only for categories that have all of their products in stock.
var categoriesAllInStock = ProductList.GroupBy(p => p.Category)
                             .Where(g => g.All(p => p.UnitsInStock > 0));
Console.WriteLine("Categories with all products in stock:");
foreach (var category in categoriesAllInStock)
{
    Console.WriteLine($"{category.Key}:");
    foreach (var product in category)
    {
        Console.WriteLine($"  - {product.ProductName} (Stock: {product.UnitsInStock})");
    }
}
Console.WriteLine();
//==============================================
//LINQ - Grouping Operators
//1. Use group by to partition a list of numbers by their remainder when divided by 5
int[] numbersForGrouping = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14 };
var numbersByRemainder = numbersForGrouping.GroupBy(n => n % 5)
                                 .OrderBy(g => g.Key);
Console.WriteLine("Numbers grouped by remainder when divided by 5:");
foreach (var group in numbersByRemainder)
{
    Console.WriteLine($"Numbers with a remainder of {group.Key} when divided by 5:");
    foreach (var num in group.OrderBy(n => n))
    {
        Console.WriteLine($"{num}");
    }
}
Console.WriteLine();
//==============================================
//2. Uses group by to partition a list of words by their first letter.
var wordsForGrouping = File.ReadAllLines("../../../dictionary_english.txt");
var wordsByFirstLetter = wordsForGrouping.Where(w => !string.IsNullOrWhiteSpace(w))
                               .GroupBy(w => w[0].ToString().ToUpper())
                               .OrderBy(g => g.Key);
Console.WriteLine("Words grouped by first letter:");
foreach (var group in wordsByFirstLetter.Take(10)) // Showing first 10 groups for brevity
{
    Console.WriteLine($"Words starting with {group.Key}:");
    foreach (var word in group.OrderBy(w => w).Take(5)) // Showing first 5 words per group
    {
        Console.WriteLine($"  {word}");
    }
    if (group.Count() > 5)
    {
        Console.WriteLine($"  ... and {group.Count() - 5} more words");
    }
}
Console.WriteLine();
//==============================================
//3. Consider this Array as an Input
string[] Arr3 = { "from   ", " salt", " earn ", "  last   ", " near ", " form  " };
var trimmedWords = Arr3.Select(w => w.Trim()).ToList();
var wordsByChars = trimmedWords.GroupBy(w => new string(w.OrderBy(c => c).ToArray()), StringComparer.OrdinalIgnoreCase);
Console.WriteLine("Words grouped by characters together:");
foreach (var group in wordsByChars)
{
    Console.WriteLine($"Words with characters '{string.Join("", group.Key.OrderBy(c => c))}':");
    foreach (var word in group)
    {
        Console.WriteLine($"  {word}");
    }
}
Console.WriteLine();