namespace LeetCode_3274
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //題目，輸入棋盤，如果兩個顏色相同true/不相同false

            //這邊借拿老師的棋盤參考圖
            Console.WriteLine("輸出棋盤格子參考圖");
            Console.WriteLine("8 ■□■□■□■□\r\n7 □■□■□■□■\r\n6 ■□■□■□■□\r\n5 □■□■□■□■\r\n4 ■□■□■□■□\r\n3 □■□■□■□■\r\n2 ■□■□■□■□\r\n1 □■□■□■□■\r\n a b c d e f g h");

            //輸入棋盤座標
            Console.WriteLine("輸入Coordinates1:"); //輸入棋盤1
            string str1 = Console.ReadLine();       //輸入棋盤座標，並存入字串資料型別變數 str1初值

            Console.WriteLine("輸入Coordinates2:"); //輸入棋盤2
            string str2 = Console.ReadLine();       //輸入棋盤座標，並存入字串資料型別變數 str2初值

            
            //if/else 二選一條件敘述
            if (CheckTwoChessboards(str1, str2)) //呼叫區域函數 CheckTwoChessboards，並傳入引數 str1, str2 兩個棋盤座標，判斷是否為相同顏色
            {
                Console.WriteLine("true,顏色相同"); //輸出結果是相同顏色
            }
            else
            {
                Console.WriteLine("false,顏色不相同"); //輸出結果不是相同顏色
            }

            Console.Read(); //等待使用者按下任意鍵後結束程式


            //區域函數 CheckTwoChessboards，傳入引數是兩個棋盤座標字串，回傳值是布林值(true或false) 檢查兩個棋盤格子是否為相同顏色
            bool CheckTwoChessboards(string coordinate1, string coordinate2)
            {
                //使用巢狀if/else條件敘述的寫法
                if (SquareIsWhite(coordinate1)) //呼叫全域函數SquareIsWhite，如果座標1是白色true
                {
                    if (SquareIsWhite(coordinate2)) //再次呼叫全域函數SquareIsWhite，如果座標2是白色true
                    {
                        return true; //兩個座標都是白色，回傳true
                    }
                    else
                    {
                        return false; //座標1是白色，座標2不是白色，回傳false
                    }
                }
                else //else的意思就是上面條件不成立，所以座標1不是白色，那就是黑色
                {
                    if (!SquareIsWhite(coordinate2)) //再次呼叫全域函數SquareIsWhite，SquareIsWhite回傳座標2是不是白色，但這裡要找一樣的顏色，這次要找黑色，所以要加一個否!
                    {
                        return true; //兩個座標都是黑色，回傳true
                    }
                    else
                    {
                        return false; //座標1是黑色，座標2不是黑色，回傳false
                    }
                }
            }
        }
        static bool SquareIsWhite(string coordinates) //記得修飾子要改為跟主程式一樣的static
        {
            //使用switch條件敘述來判斷傳入的棋盤座標是白色還是黑色,暴力法列出所有黑色格子座標
            switch (coordinates)
            {
                case "a1":
                case "a3":
                case "a5":
                case "a7":

                case "b2":
                case "b4":
                case "b6":
                case "b8":

                case "c1":
                case "c3":
                case "c5":
                case "c7":

                case "d2":
                case "d4":
                case "d6":
                case "d8":

                case "e1":
                case "e3":
                case "e5":
                case "e7":

                case "f2":
                case "f4":
                case "f6":
                case "f8":

                case "g1":
                case "g3":
                case "g5":
                case "g7":

                case "h2":
                case "h4":
                case "h6":
                case "h8":
                    return false; //不是，是黑色格子

                default:
                    return true; //是白色格子
            }
        }
    }
}
