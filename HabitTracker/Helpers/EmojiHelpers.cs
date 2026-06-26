using System.Runtime.InteropServices;

namespace HabitTracker.Helpers
{
    /// <summary>
    /// Opens the Window emoji panel (Win + .).
    /// </summary>
    public static class EmojiHelper
    {
       
            [DllImport("user32.dll")]
            private static extern void keybd_event(byte bVk, byte bScan, int dwFlags, int dwExtraInfo);

            private const byte VK_LWIN = 0x5B;
            private const byte VK_PERIOD = 0xBE;

            public static void OpenEmojiPanel()
            {
                //Press Win + . to open the emoji panel
                keybd_event(VK_LWIN, 0, 0, 0); // Press Win key
                keybd_event(VK_PERIOD, 0, 0, 0); // Press . key 

                //Release keys
                keybd_event(VK_PERIOD, 0, 2, 0); // Release . key
                keybd_event(VK_LWIN, 0, 2, 0); // Release Win key

            }


        
    }
}
