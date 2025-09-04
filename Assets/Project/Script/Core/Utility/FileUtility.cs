using System;
using System.IO;
using System.Text;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using Core.Extention;

namespace Core.Utility
{
    /// <summary>
    /// ランタイムファイル操作系
    /// </summary>
    public static class FileUtility
    {
        /// <summary>
        /// ファイルorフォルダ名を取得
        /// </summary>
        /// <param name="path">検索パス</param>
        /// <param name="isIgnoreExtension">拡張子無視フラグ</param>
        /// <returns>ファイルorフォルダ名</returns>
        public static string GetFileOrDirectoryName(string path, bool isIgnoreExtension = false)
        {
            if (File.Exists(path))
            {
                // ファイルフラグ
                var fileNameWithExtension = Path.GetFileName(path);
                if (isIgnoreExtension == false)
                {
                    return fileNameWithExtension;
                }

                // No Extension
                return Path.GetFileNameWithoutExtension(path);
            }

            if (Directory.Exists(path))
            {
                // フォルダフラグ
                return Path.GetDirectoryName(path);
            }

            Debug.LogError($"Invalid : {path}");
            return null;
        }

        public static void CreateDirectory(string path)
        {
            var dirPath = GetDirectoryPath(path);
#if UNITY_EDITOR
            Debug.Log($"CreateDirectory : {path} | {dirPath}");
#endif
            if (Directory.Exists(dirPath) == false)
            {
                Directory.CreateDirectory(dirPath);
            }
        }

        /// <summary>
        /// テキストファイルを新規生成する
        /// 既に存在する場合は無視されます
        /// </summary>
        public static bool CreateTextFile(string path)
        {
            StreamWriter sw = null;
            bool isSuccess = true;
            bool exist = File.Exists(path);

            // 存在しない場合はディレクトリ作成
            CreateDirectory(GetDirectoryPath(path));

            if (exist == false)
            {
                try
                {
                    sw = File.CreateText(path);
                }
                catch (Exception e)
                {
                    Debug.LogError(e.Message);
                    isSuccess = false;
                }
                finally
                {
                    if (sw != null) sw.Dispose();
                }
            }

            return isSuccess;
        }

        /// <summary>
        /// 指定したパスのフォルダパスを取得する
        /// </summary>
        public static string GetDirectoryPath(string path)
        {
            var arr = path.Split('/');
            if (arr.IsNullOrEmpty())
            {
                return path;
            }

            var last = arr[arr.Length - 1];
            if (last.Contains(".") == false && last.EndsWith("/") == false)
            {
                // 拡張子が存在しない且つ、スラッシュで終わっていない場合はスラッシュを付ける
                path += "/";
            }
#if UNITY_EDITOR
            Debug.Log($"{last} / {path}");
#endif
            return Path.GetDirectoryName(path);
        }

        /// <summary>
        /// ファイルの存在フラグを返却
        /// </summary>
        public static bool Exists(string path)
        {
            return File.Exists(path);
        }

        public static void Write(string path, string text, bool overwrite = false)
        {
#if UNITY_EDITOR
            Debug.Log($"<b>Write Local File</b> : {path}");
#endif
            if (File.Exists(path))
            {
                if (!overwrite)
                {
#if UNITY_EDITOR
                    EditorUtility.DisplayDialog("注意", $"{path}はすでに存在しています。", "ok");
#endif
                    return;
                }
            }

            var fileInfo = new FileInfo(path);
            if (fileInfo.Directory != null && !fileInfo.Directory.Exists)
            {
                fileInfo.Directory.Create();
                using (fileInfo.CreateText())
                {
                }
            }

            using var sw = new StreamWriter(path, false, Encoding.UTF8);
            try
            {
                sw.Write(text);
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }

        /// <summary>
        /// 指定パスのテキストファイルを読み取る
        /// </summary>
        public static (string text, bool isSuccess) Read(string path, bool isPrintLog = false)
        {
            if (File.Exists(path) == false)
            {
                if (isPrintLog)
                {
                    Debug.Log($"<color=red>[{Path.GetFileName(path)}]ファイルが存在しない：No File : {path}</color>");
                }
                return (string.Empty, false);
            }
            
            using StreamReader rd = new StreamReader(path);
            try
            {
                if (isPrintLog)
                {
                    Debug.Log($"<color=yellow>読み込み成功 {Path.GetFileName(path)} - {path}</color>");
                }
                return (rd.ReadToEnd(), true);
            }
            catch(Exception e)
            {
                Debug.LogError(e);
                return (e.Message, false);
            }
        }

        /// <summary>
        /// 指定のパスを削除
        /// </summary>
        public static void Delete(string filePath)
        {
            File.Delete(filePath);
            Debug.Log($"<color=red>Delete : {filePath}</color>");
        }

        /// <summary>
        /// 指定ディレクトリ内のファイルをすべて削除
        /// </summary>
        public static void DeleteFiles(string dirPath)
        {
            DirectoryInfo directory = new DirectoryInfo(dirPath);
 
            foreach (FileInfo file in directory.GetFiles()) 
            {
                Debug.Log($"<color=red>削除 : {file.Name}</color>");
                file.Delete();
            }
        }
        
        /// <summary>
        /// 指定ディレクトリを配下含めて削除する
        /// </summary>
        public static void DeleteDirectory(string dirPath)
        {
            if (Directory.Exists(dirPath))
            {
                Directory.Delete(dirPath, true);
            }
        }

        /// <summary>
        /// 指定パスのテキストファイルをロードする
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static string LoadTextFile(string path)
        {
            try
            {
                return File.ReadAllText(path);
            }
            catch (Exception e)
            {
                Debug.LogError(e);
                return "";
            }
        }
    }
}