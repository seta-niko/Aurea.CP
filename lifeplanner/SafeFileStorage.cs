using System;
using System.IO;
using System.Text;

namespace lifeplanner
{
    /// <summary>
    /// ファイルを安全に保存するための共通クラス
    /// </summary>
    public static class SafeFileStorage
    {
        /// <summary>
        /// 既存ファイルの安全な更新・新規保存
        /// </summary>
        public static void WriteAllTextAtomic(
            string filePath,
            string content)
        {
            WriteTextFile(filePath, content, true);
        }

        /// <summary>
        /// 上書きを禁止した新規ファイル保存
        /// </summary>
        public static void CreateNewTextFile(
            string filePath,
            string content)
        {
            WriteTextFile(filePath, content, false);
        }

        /// <summary>
        /// 一時ファイルを利用した共通保存処理
        /// </summary>
        private static void WriteTextFile(
            string filePath,
            string content,
            bool allowOverwrite)
        {
            string fullPath = Path.GetFullPath(filePath);

            string directory =
                Path.GetDirectoryName(fullPath)
                ?? throw new IOException(
                    "保存先フォルダーを取得できません。");

            Directory.CreateDirectory(directory);

            // 保存先と同じフォルダーに一時ファイルを作成
            string tempFilePath =
                fullPath + "." +
                Guid.NewGuid().ToString("N") +
                ".tmp";

            try
            {
                // UTF-8形式に変換
                byte[] bytes =
                    Encoding.UTF8.GetBytes(content);

                // 一時ファイルへの書き込み
                using (FileStream stream = new FileStream(
                    tempFilePath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None))
                {
                    stream.Write(bytes, 0, bytes.Length);

                    // ディスクへの書き込みを要求
                    stream.Flush(true);
                }

                // 書き込み完了後に保存ファイルを更新
                if (allowOverwrite && File.Exists(fullPath))
                {
                    File.Replace(
                        tempFilePath,
                        fullPath,
                        null);
                }
                else
                {
                    // 同名ファイルが存在する場合は失敗
                    File.Move(
                        tempFilePath,
                        fullPath);
                }
            }
            finally
            {
                // 不要な一時ファイルを削除
                try
                {
                    if (File.Exists(tempFilePath))
                    {
                        File.Delete(tempFilePath);
                    }
                }
                catch
                {
                    // 一時ファイルの削除失敗によって
                    // 本来の保存結果を変更しない
                }
            }
        }
    }
}