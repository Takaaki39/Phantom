using System.Collections.Generic;

namespace Core.Extention
{
    public static class IListExtensions
    {
        /// <summary>
        /// Returns whether the list is null or empty
        /// </summary>
        public static bool IsNullOrEmpty<T>(this IList<T> target)
        {
            return target == null || target.Count == 0;
        }
        
        /// <summary>
        /// match条件をクリアした要素をresultに詰めます
        /// </summary>
        public static void FindAll<T>(this IList<T> list, ref List<T> result, System.Predicate<T> match)
        {
            if (list.IsNullOrEmpty() || result == null || match == null)
            {
                return;
            }

            for (var i = 0; i < list.Count; i++)
            {
                if (match(list[i]))
                {
                    result.Add(list[i]);
                }
            }
        }

        /// <summary>
        /// Shuffle the contents of the list. Note that the contents of the list will be changed.
        /// </summary>
        public static void Shuffle<T>(this IList<T> target)
        {
            if (target == null)
            {
                return;
            }

            var n = target.Count;

            while (n > 1)
            {
                --n;
                var resultIndex = UnityEngine.Random.Range(0, n + 1);
                var val = target[resultIndex];
                target[resultIndex] = target[n];
                target[n] = val;
            }
        }
        
        /// <summary>
        /// リストからUnityEngine.Randomを使用して要素を一つ取得する
        /// </summary>
        public static T RandomSelect<T>(this IList<T> list)
        {
            if (list.IsNullOrEmpty())
            {
                return default;
            }

            if (list.Count == 1)
            {
                return list[0];
            }

            return list[UnityEngine.Random.Range(0, list.Count)];
        }

        /// <summary>
        /// System.Randomインスタンスを渡してランダムセレクト
        /// </summary>
        public static T RandomSelect<T>(this IList<T> list, System.Random random)
        {
            if (list.IsNullOrEmpty())
            {
                return default;
            }

            if (random == null || list.Count == 1)
            {
                return list[0];
            }

            return list[random.Next(0, list.Count)];
        }
        
        /// <summary>
        /// addItemがnullの場合は追加されない
        /// </summary>
        public static bool SafeAdd<T>(this List<T> list, T addItem)
        {
            if (list == null || addItem == null)
            {
                return false;
            }

            list.Add(addItem);
            return true;
        }
        
        /// <summary>
        /// insertItemがnullの場合は追加されない
        /// </summary>
        public static bool SafeInsert<T>(this List<T> list, int index, T insertItem)
        {
            if (list == null || insertItem == null)
            {
                return false;
            }

            if (index >= list.Count)
            {
                return false;
            }

            list.Insert(index, insertItem);
            return true;
        }

        /// <summary>
        /// Pass a Random instance to shuffle the contents of the list. Note that the contents of the list will be changed.
        /// </summary
        public static void Shuffle<T>(this IList<T> list, System.Random random)
        {
            if (list == null || random == null)
            {
                return;
            }

            var n = list.Count;

            while (n > 1)
            {
                --n;
                var k = random.Next(n + 1);
                var val = list[k];
                list[k] = list[n];
                list[n] = val;
            }
        }
        
        /// <summary>
        /// IEnumerable<T>をListに追加する
        /// </summary>
        public static bool SafeAddRange<T>(this List<T> list, IEnumerable<T> addList)
        {
            if (list == null || addList == null)
            {
                return false;
            }

            foreach (var item in addList)
            {
                list.Add(item);
            }

            return true;
        }

        /// <summary>
        /// 安全にリストから値を取得します
        /// 取得するIndexが範囲外だった場合はdefaultを返却します
        /// </summary>
        public static T SafeGetValue<T>(this IList<T> list, int index)
        {
            if (list.IsNullOrEmpty() || index < 0)
            {
                return default;
            }

            return index >= list.Count ? default : list[index];
        }
    }
}