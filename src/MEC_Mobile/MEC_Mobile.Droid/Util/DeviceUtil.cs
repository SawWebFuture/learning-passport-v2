// ***********************************************************************
// <copyright file="DeviceUtil.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid.Util
{
    using System.IO;
    using System.Threading.Tasks;
    using Android.Content;

    /// <summary>
    /// Defines the <see cref="DeviceUtil" />
    /// </summary>
    public static class DeviceUtil
    {
        /// <summary>
        /// The IsDeviceRootedAsync
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        /// <returns>The <see cref="Task{bool}"/></returns>
        public static async Task<bool> IsDeviceRootedAsync(Context context)
        {
            bool isRooted = File.Exists("/system/app/Superuser.apk") || await CanExecuteSystemCommands();
            return isRooted;
        }

        // try executing commands
        /// <summary>
        /// The CanExecuteSystemCommands
        /// </summary>
        /// <returns>The <see cref="Task{bool}"/></returns>
        private static async Task<bool> CanExecuteSystemCommands()
        {
            return await CanExecuteCommand("/system/xbin/which su")
                    || await CanExecuteCommand("/system/bin/which su")
                    || await CanExecuteCommand("which su");
        }

        // executes a command on the system
        /// <summary>
        /// The CanExecuteCommand
        /// </summary>
        /// <param name="command">The command<see cref="string"/></param>
        /// <returns>The <see cref="Task{bool}"/></returns>
        private static async Task<bool> CanExecuteCommand(string command)
        {
            bool executedSuccesfully = false;
            try
            {
                Java.Lang.Runtime.GetRuntime().Exec("su -c" + command);
                executedSuccesfully = true;
            }
            catch
            {
                executedSuccesfully = false;
            }

            return executedSuccesfully;
        }
    }
}
