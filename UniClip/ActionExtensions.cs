using System;
using System.Threading;

public static class ActionExtensions
{
    public static void RunSta(this Action action)
    {
        if (action == null)
            throw new ArgumentNullException(nameof(action));

        Thread thread = new Thread(() => action());
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
    }
}
