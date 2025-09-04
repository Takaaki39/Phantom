using System;
using System.Text.RegularExpressions;
using Core.Extention;

namespace Core.Utility
{
    /// <summary>
    /// Enum Utility
    /// </summary>
    public static class EnumUtility
    {
        public static bool TryParse<TEnum>(string value, bool ignoreCase, out TEnum result) where TEnum : struct
        {
            return TryParse(value, ignoreCase, out result, "", "");
        }

        public static bool TryParse<TEnum>(string value, bool ignoreCase, out TEnum result, string pattern,
            string replace) where TEnum : struct
        {
            string[] names = System.Enum.GetNames(typeof(TEnum));
            result = (TEnum) System.Enum.Parse(typeof(TEnum), names[0]);

            if (value == null)
            {
                return false;
            }

            bool enableRegex = pattern.IsNullOrEmpty() == false;

            foreach (var name in names)
            {
                string enumName = name;
                string targetValue = null;

                if (enableRegex)
                {
                    targetValue = Regex.Replace(value, pattern, replace);
                }
                else
                {
                    targetValue = value;
                }

                if (ignoreCase)
                {
                    enumName = enumName.ToLower();
                    targetValue = targetValue.ToLower();
                }

                if (enumName == targetValue)
                {
                    result = (TEnum) System.Enum.Parse(typeof(TEnum), name);
                    return true;
                }
            }

            return false;
        }

        public static TEnum Parse<TEnum>(string value, bool ignoreCase = false, TEnum defaultValue = default) where TEnum : struct
        {
            return Parse(value, ignoreCase, defaultValue, "", "");
        }

        public static TEnum Parse<TEnum>(string value, bool ignoreCase, TEnum defaultValue, string pattern,
            string replace) where TEnum : struct
        {
            if (TryParse(value, ignoreCase, out TEnum result, pattern, replace))
            {
                return result;
            }

            return defaultValue;
        }

        public static T ToObject<T>(int value)
        {
            return (T) System.Enum.ToObject(typeof(T), value);
        }

        /// <summary>
        /// Enumを配列に詰めて返却
        /// </summary>
        public static TEnum[] GetEnumArray<TEnum>() where TEnum : struct, Enum
        {
            var enumNames = Enum.GetNames(typeof(TEnum));
            var result = new TEnum[enumNames.Length];
            int index = 0;
            foreach (var n in enumNames)
            {
                result[index++] = Parse<TEnum>(n);
            }

            return result;
        }
    }
}