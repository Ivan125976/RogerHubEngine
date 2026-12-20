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

            int consoleX = Console.WindowWidth;
            int consoleY = Console.WindowHeight;
            Console.SetCursorPosition(0, 0);

            int spacesBefore = (consoleX - 48) / 2;
            int windowSize = 48;
            StringBuilder header = new StringBuilder();

            for (int i = 0; i < consoleY / 3; i++)
            {
                header.Append('\n');
            }
            header.Append(' ', spacesBefore); header.Append('|'); header.Append('-', windowSize); header.Append(" |\n");

            int textLength = text.Length;
            int columnsNeeded = Math.Max(1, (textLength + windowSize - 1) / windowSize);

            //int emptySpaces = 
            for (int i = 0; i < columnsNeeded; i++)
            {
                header.Append(' ', spacesBefore);
                header.Append("| ");
                int start = i * windowSize;
                int end = Math.Min(start + windowSize, textLength);

                for (int c = start; c < end; c++)
                {
                    header.Append(text[c]);
                }

                int spacesNeeded = windowSize - (end - start);
                header.Append(' ', spacesNeeded);
                header.Append("|\n");
            }

            //header.Append("|                              |\n");
            header.Append(' ', spacesBefore); header.Append("|"); header.Append(' ', windowSize); header.Append(" |\n");
            header.Append(' ', spacesBefore); header.Append("|"); header.Append(' ', windowSize); header.Append(" |\n");

            //string topPart = header.ToString();

            var topPart = header;

            StringBuilder screenYes = new StringBuilder(topPart.ToString());
            StringBuilder screenNo = new StringBuilder(topPart.ToString());

            /**********/
            screenYes.Append(' ', spacesBefore); screenYes.Append("|  "); screenYes.Append('-', ((windowSize / 2) - 3)); screenYes.Append(' ', 3); screenYes.Append('-', (windowSize / 2) - 3); screenYes.Append(' ', (windowSize / 4) - 12); screenYes.Append("  |\n");
            screenYes.Append(' ', spacesBefore); screenYes.Append("| "); screenYes.Append(' ', ((windowSize / 2) - 7) / 4); screenYes.Append("| [YES] |"); screenYes.Append(' ', ((windowSize / 2) - 7)); screenYes.Append("|  no  |"); screenYes.Append(' ', (((windowSize / 2) - 6) / 2)); screenYes.Append(" |\n");
            screenYes.Append(' ', spacesBefore); screenYes.Append("|  "); screenYes.Append('-', ((windowSize / 2) - 3)); screenYes.Append(' ', 3); screenYes.Append('-', (windowSize / 2) - 3); screenYes.Append(' ', (windowSize / 4) - 12); screenYes.Append("  |\n");
            screenYes.Append(' ', spacesBefore); screenYes.Append('|'); screenYes.Append(' ', windowSize); screenYes.Append(" |\n");
            screenYes.Append(' ', spacesBefore); screenYes.Append("| "); screenYes.Append(' ', (windowSize / 2) - 3); screenYes.Append("◄  |  ►"); /*screenYes.Append(' ', 7); screenYes.Append('|');*/ screenYes.Append(' ', (windowSize / 2) - 5); screenYes.Append(" |\n");
            screenYes.Append(' ', spacesBefore); screenYes.Append('|'); screenYes.Append('-', windowSize); screenYes.Append(" |\n");
            /**********/
            screenNo.Append(' ', spacesBefore); screenNo.Append("|  "); screenNo.Append('-', ((windowSize / 2) - 3)); screenNo.Append(' ', 3); screenNo.Append('-', (windowSize / 2) - 3); screenNo.Append(' ', (windowSize / 4) - 12); screenNo.Append("  |\n");
            screenNo.Append(' ', spacesBefore); screenNo.Append("| "); screenNo.Append(' ', ((windowSize / 2) - 6) / 4); screenNo.Append("|  yes  |"); screenNo.Append(' ', ((windowSize / 2) - 7)); screenNo.Append("| [NO] |"); screenNo.Append(' ', (((windowSize / 2) - 6) / 2)); screenNo.Append(" |\n");
            screenNo.Append(' ', spacesBefore); screenNo.Append("|  "); screenNo.Append('-', ((windowSize / 2) - 3)); screenNo.Append(' ', 3); screenNo.Append('-', (windowSize / 2) - 3); screenNo.Append(' ', (windowSize / 4) - 12); screenNo.Append("  |\n");
            screenNo.Append(' ', spacesBefore); screenNo.Append('|'); screenNo.Append(' ', windowSize); screenNo.Append(" |\n");
            screenNo.Append(' ', spacesBefore); screenNo.Append("| "); screenNo.Append(' ', (windowSize / 2) - 3); screenNo.Append("◄  |  ►"); /*screenNo.Append(' ', 7); screenNo.Append('|');*/ screenNo.Append(' ', (windowSize / 2) - 5); screenNo.Append(" |\n");
            screenNo.Append(' ', spacesBefore); screenNo.Append('|'); screenNo.Append('-', windowSize); screenNo.Append(" |\n");
            /**********/

            bool yesSelected = true;

            while (true)
            {
                Console.Clear();
                Console.WriteLine(yesSelected ? screenYes : screenNo);

                ConsoleKey key = Console.ReadKey(intercept: true).Key;

                if (key == ConsoleKey.LeftArrow)
                {
                    Console.Clear();
                    yesSelected = true;
                }
                else if (key == ConsoleKey.RightArrow)
                {
                    Console.Clear();
                    yesSelected = false;
                }
                else if (key == ConsoleKey.Enter)
                {
                    Console.Clear();
                    return yesSelected;
                }
            }
        }
    }
}
