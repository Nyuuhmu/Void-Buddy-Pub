using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace Void_Buddy.Internals {

    public class Logger {

        [DllImport("kernel32.dll")]
        private static extern bool AllocConsole();

        [DllImport("kernel32.dll")]
        private static extern bool FreeConsole();

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public static void Initialize() {
            if (!Main.Settings.DEBUG_OUTPUT_ENABLED) return;

            AllocConsole();
            Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
        }

        public static void DeInitialize() {
            FreeConsole();
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public enum MessageTypes { Normal, Information, Warning, Error }

        private static void Write(string _msg, MessageTypes _mt = MessageTypes.Normal) {
            if (Main.Settings == null) return;

            if (Main.Settings.DEBUG_OUTPUT_ENABLED) {
                Debug.WriteLine($"{DateTime.Now.TimeOfDay} >>> {_msg}");

                switch (_mt) {
                    default:
                    case MessageTypes.Normal: {
                            Console.ForegroundColor = ConsoleColor.White;
                        } break;

                    case MessageTypes.Information: {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                        } break;

                    case MessageTypes.Warning: {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                        } break;

                    case MessageTypes.Error: {
                            Console.ForegroundColor = ConsoleColor.Red;
                        } break;
                }

                Console.WriteLine($"{DateTime.Now.TimeOfDay} >>> {_msg}");
            }
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public static void DebugMessage(string _msg, MessageTypes _mt = MessageTypes.Normal) {
            Write(_msg, _mt);
        }

        public static void DebugMessage(int _msg, MessageTypes _mt = MessageTypes.Normal) {
            Write(_msg.ToString(), _mt);
        }

    }
}
