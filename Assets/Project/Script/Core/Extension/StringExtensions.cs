using System.IO;

namespace Core.Extention
{
    /// <summary>
    /// 文字列操作系
    /// </summary>
    public static class StringExtensions
    {
        /// <summary>
        /// IsNullOrEmptyのショートカット
        /// </summary>
        public static bool IsNullOrEmpty(this string value)
        {
            return string.IsNullOrEmpty(value);
        }

        /// <summary>
        /// 空白文字だけの時もtrueを返します。
        /// string.IsNullOrEmpty(value) || value.Trim().Length == 0;
        /// </summary>
        public static bool IsNullOrWhiteSpace(this string value)
        {
            return value.IsNullOrEmpty() || value.Trim().Length == 0;
        }

        public static bool FastStartsWith(this string str, string value)
        {
            if (str.IsNullOrEmpty())
            {
                return false;
            }

            var len = value.Length;
            if (len > str.Length)
            {
                return false;
            }

            for (int i = 0; i < len; i++)
            {
                if (str[i] != value[i])
                {
                    return false;
                }
            }

            return true;
        }

        public static bool FastEndsWith(this string str, string value)
        {
            var len = value.Length;
            var slen = str.Length;
            if (len > slen)
            {
                return false;
            }

            for (int i = 1; i <= len; i++)
            {
                if (str[slen - i] != value[len - i])
                {
                    return false;
                }
            }

            return true;
        }

        public static string GetPathWithoutExtension( this string path )
        {
            var extension = Path.GetExtension( path );
            if ( string.IsNullOrEmpty( extension ) )
            {
                return path;
            }
            return path.Replace( extension, string.Empty );
        }

        /// <summary>
        /// 半角スペースをNo Break Spaceに置き換えます
        /// - ワードラップ折り返ししたくない固有名詞などに利用します
        /// </summary>
        public static string ToNoBreakSpace( this string origin )
        {
            return origin?.Replace(" ", "\u00A0");
        }
    }
}