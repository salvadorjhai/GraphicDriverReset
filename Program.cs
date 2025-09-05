using System.Runtime.InteropServices;

namespace GraphicDriverReset
{
    internal class Program
    {
        [DllImport("user32.dll")]
        private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

        // Virtual key codes
        private const byte VK_LWIN = 0x5B;        // Left Windows key
        private const byte VK_CONTROL = 0x11;     // Ctrl key
        private const byte VK_SHIFT = 0x10;       // Shift key
        private const byte VK_B = 0x42;           // B key

        private const uint KEYEVENTF_KEYDOWN = 0x0000;
        private const uint KEYEVENTF_KEYUP = 0x0002;

        static void Main(string[] args)
        {
            Console.WriteLine("Windows Graphics Driver Reset Tool");
            Console.WriteLine("==================================");
            Console.WriteLine("This program will simulate pressing Win+Ctrl+Shift+B");
            Console.WriteLine("to reset your graphics driver.");
            Console.WriteLine();

            Console.Write("Press any key to reset graphics driver (or 'q' to quit)... ");
            var key = Console.ReadKey();

            if (key.KeyChar == 'q' || key.KeyChar == 'Q')
            {
                Console.WriteLine("\nOperation cancelled.");
                return;
            }

            Console.WriteLine("\n\nResetting graphics driver...");

            try
            {
                ResetGraphicsDriver();
                Console.WriteLine("Graphics driver reset signal sent successfully!");
                Console.WriteLine("Your screen may flicker briefly.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static void ResetGraphicsDriver()
        {
            // Press all modifier keys first
            keybd_event(VK_LWIN, 0, KEYEVENTF_KEYDOWN, UIntPtr.Zero);
            keybd_event(VK_CONTROL, 0, KEYEVENTF_KEYDOWN, UIntPtr.Zero);
            keybd_event(VK_SHIFT, 0, KEYEVENTF_KEYDOWN, UIntPtr.Zero);

            // Small delay to ensure modifiers are pressed before the B key
            Thread.Sleep(50);

            // Press the B key
            keybd_event(VK_B, 0, KEYEVENTF_KEYDOWN, UIntPtr.Zero);

            // Very brief delay
            Thread.Sleep(10);

            // Release all keys in reverse order
            keybd_event(VK_B, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
            keybd_event(VK_SHIFT, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
            keybd_event(VK_CONTROL, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
            keybd_event(VK_LWIN, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
        }

    }
}
