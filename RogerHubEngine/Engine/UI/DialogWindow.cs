using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;

namespace RogerHubEngine.Engine.UI
{
    /// <summary>
    /// Class with dialog-windows
    /// </summary>
    public static class DialogWindow
    {
        /// <summary>
        /// Just yes-no window with your text. returns the user's choice
        /// </summary>
        /// <param name="text"></param>
        /// <returns>true is yes, false is no</returns>
        public static bool StandartYESNOWindow(string text)
        {
            StringBuilder header = new StringBuilder();
            header.Append("|------------------------------|\n");

            int textLength = text.Length;
            int columnsNeeded = Math.Max(1, (textLength + 27) / 28);

            for (int i = 0; i < columnsNeeded; i++)
            {
                header.Append("| ");
                int start = i * 28;
                int end = Math.Min(start + 28, textLength);

                for (int c = start; c < end; c++)
                {
                    header.Append(text[c]);
                }

                int spacesNeeded = 28 - (end - start);
                header.Append(' ', spacesNeeded);
                header.Append(" |\n");
            }

            header.Append("|                              |\n");
            header.Append("|                              |\n");

            string topPart = header.ToString();

            string screenYes = topPart +
                "|   ----------    ----------   |\n" +
                "|   | [YES]  |    |   no   |   |\n" +
                "|   ----------    ----------   |\n" +
                "|                              |\n" +
                "|            ◄  |  ►           |\n" +
                "|------------------------------|";

            string screenNo = topPart +
                "|   ----------    ----------   |\n" +
                "|   |  yes   |    |  [NO]  |   |\n" +
                "|   ----------    ----------   |\n" +
                "|                              |\n" +
                "|            ◄  |  ►           |\n" +
                "|------------------------------|";

            bool yesSelected = true;

            while (true)
            {
                Console.Clear();
                Console.WriteLine(yesSelected ? screenYes : screenNo);

                ConsoleKey key = Console.ReadKey(intercept: true).Key;

                if (key == ConsoleKey.LeftArrow)
                {
                    yesSelected = true;
                }
                else if (key == ConsoleKey.RightArrow)
                {
                    yesSelected = false;
                }
                else if (key == ConsoleKey.Enter)
                {
                    return yesSelected;
                }
            }
        }
    }
}
