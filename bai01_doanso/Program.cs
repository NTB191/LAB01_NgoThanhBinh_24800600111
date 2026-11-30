using System;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== Chuong trinh doan so ===");

        Random random = new Random();

        int targetNumber = random.Next(100, 1000);
        string targetString = targetNumber.ToString();

        int attempt = 1;
        int MAX_GUESS = 7;

        string guess;
        string feedback = "";

        while (feedback != "+++" && attempt <= MAX_GUESS)
        {
            Console.Write("Lan doan thu {0}: ", attempt);
            guess = Console.ReadLine();

            // Kiem tra du lieu nhap
            if (guess == null ||
                guess.Length != 3 ||
                !int.TryParse(guess, out int number) ||
                number < 100 || number > 999)
            {
                Console.WriteLine("=> Vui long nhap mot so co dung 3 chu so (100-999).");
                continue;
            }

            // Tao phan hoi
            feedback = GetFeedback(targetString, guess);

            Console.WriteLine("Phan hoi tu may tinh: {0}", feedback);

            attempt++;
        }

        // Thong bao ket qua
        if (feedback == "+++")
        {
            Console.WriteLine("Nguoi choi da doan {0} lan. Tro choi ket thuc!", attempt - 1);
            Console.WriteLine("Nguoi choi thang cuoc!");
        }
        else
        {
            Console.WriteLine("Nguoi choi da doan 7 lan. Tro choi ket thuc!");
            Console.WriteLine("Nguoi choi thua cuoc. So can doan la: {0}", targetNumber);
        }

        Console.WriteLine("Nhan phim bat ky de thoat...");
        Console.ReadKey();
    }

    // Ham tao phan hoi
    static string GetFeedback(string target, string guess)
    {
        string feedback = "";

        for (int i = 0; i < 3; i++)
        {
            if (target[i] == guess[i])
            {
                feedback += "+";
            }
            else if (target.Contains(guess[i].ToString()))
            {
                feedback += "?";
            }
            else
            {
                feedback += "_";
            }
        }

        return feedback;
    }
}


