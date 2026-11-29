namespace lifeplanner
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // アプリの設定を読み込む
            string? saveDirectory = AppSettingsStorage.LoadDirectory();

            // 保存先が設定されている場合は反映する
            if (!string.IsNullOrWhiteSpace(saveDirectory))
            {
                LifePlanStorage.SetSaveDirectory(saveDirectory);
            }

            // メイン画面を起動
            Application.Run(new Form1());
        }
    }
}