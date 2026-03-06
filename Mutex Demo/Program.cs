using System;
using System;
using System.Reflection.Emit;
using System.Runtime.Intrinsics.X86;
using System.Threading;
//This namespace contains threading and synchronization classes
using System.Threading;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

class Program
{
    static void Main()
    {
              // true → This is the FIRST instance of the application.
              // false → Another instance is already running.
        bool isNewInstance;

        //  This is the name of the Mutex.Important concept: Named mutexes exist at Operating System level.So all applications that use the same name share the same mutex.
        // isNewInstance: This tells us whether the mutex was created now or already existed.If true, Mutex created now (first app instance).
        // Mutex already exists (another app running)
        Mutex mutex = new Mutex(true, "MyUniqueAppName", out isNewInstance);

        if (!isNewInstance)
        {
            Console.WriteLine("Application already running!");
            Console.ReadLine();
            return;
        }

        Console.WriteLine("Application started.");
        Console.WriteLine("Press Enter to exit...");

        Console.ReadLine();

        mutex.ReleaseMutex();
    }
}