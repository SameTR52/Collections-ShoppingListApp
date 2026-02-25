// See https://aka.ms/new-console-template for more information



class Program // Program adında sınıf oluşturuldu
{
    static void Main() // program burda başladı
    {

        List<string> shoppingList = new List<string>(); // shoppingList adında boş bir liste oluşturuldu

        while (true) // sonsuza kadar çalışacak döngü 
        {
            Console.WriteLine("Enter product (type exit to finish): "); // Kullanıcıya mesaj gönderdik
            string product = Console.ReadLine(); // Kullanıcıdan değer aldık (string)
            if (product.ToLower() == "exit") // Kullanıcının değeri exitmi diye baktık ToLower() ile EXİT gibi büyük küçük harfleri önemsiz kıldık
                break; // döngü bitirildi

            shoppingList.Add(product); // Ürün listeye eklendi
        }
        Console.WriteLine("\n--- Shopping List ---"); // Başlık eklendi \n boşluk bırakmak için kullanıldı

        foreach (string item in shoppingList) // Ürünlerin hepsi yazıldı
        {
            Console.WriteLine(item); // Ürünler ekrana gönderildi
        }

        Console.WriteLine("\nTotal İtems: " + shoppingList.Count); // Toplam ürün sayısı yazıldı
    }
    }