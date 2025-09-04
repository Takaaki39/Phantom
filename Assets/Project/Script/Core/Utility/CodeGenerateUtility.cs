using System;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace Core.Utility
{
    /// <summary>
    /// コード自動生成する上でのユーティリティ
    /// </summary>
    public static class CodeGenerateUtility
    {
        /// <summary>
        /// ユーザー定義Type配列を返す
        /// </summary>
        public static Type[] GetUserDefineType()
        {
            var assembly = Assembly.Load("Assembly-CSharp");
            return assembly.GetTypes();
        }

        /// <summary>
        /// 型をstringで返す
        /// </summary>
        public static string ResolveTypeName(string typeName, out bool isPrimitive)
        {
            isPrimitive = true;
            switch (typeName)
            {
                case "System.Int32": return "int";
                case "System.Int64": return "long";
                case "System.String": return "string";
                case "System.Boolean": return "bool";
                case "System.Single": return "float";
            }

            isPrimitive = false;
            if (typeName.IndexOf("System.Collections.Generic.List", StringComparison.Ordinal) >= 0)
            {
                var t = typeName.Substring(typeName.IndexOf("[", StringComparison.Ordinal));
                t = t.Replace("]", "");
                var arr = t.Split('.');
                var className = arr[arr.Length - 1];
                return $"List<{className}>";
            }

            throw new System.Exception($"Parse エラー : 【{typeName}】");
        }

        /// <summary>
        /// ファイルにテキストを書き込みます。
        /// ファイルが存在しない場合は生成して書き込みます。
        /// </summary>
        public static bool WriteText(string path, string content, bool isOverride = true)
        {
            StreamWriter sw = null;
            bool exist = File.Exists(path);
            if (exist && isOverride == false)
            {
                return false;
            }

            if (FileUtility.CreateTextFile(path) == false)
            {
                // 例外が発生
                return false;
            }

            var isSuccess = false;
            
            try
            {
                using (sw = new StreamWriter(path, false, new System.Text.UTF8Encoding()))
                {
                    sw.Write(content);
                }

                isSuccess = true;
            }
            catch (Exception e)
            {
                Debug.LogError(e.Message);
            }
            finally
            {
                if (sw != null) sw.Dispose();
            }

            return isSuccess;
        }
    }
}