using System;

namespace Core.Utility
{
    /// <summary>
    /// 時間関連のユーティリティ
    /// </summary>
    public static class TimeUtility
    {
        /// <summary>
        /// エポックタイム
        /// </summary>
        public static readonly DateTime EpochTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        /// <summary>
        /// フォーマット
        /// </summary>
        public static readonly string stringDefine = "yyyy-MM-dd HH:mm:ss.fff";

        /// <summary>
        /// JST時間
        /// </summary>
        private const double jstTime = +9.0;

        /// <summary>
        /// DateTime -> long(UNIX Time)
        /// </summary>
        public static long UTCToUnix(DateTime utc)
        {
            // UNIXエポックからの経過時間を取得
            TimeSpan elapsedTime = utc - EpochTime;

            // 経過ミリ秒数に変換
            return (long) elapsedTime.TotalMilliseconds;
        }

        /// <summary>
        /// ulong(UNIX Time) -> DateTime
        /// </summary>
        public static DateTime UnixToUTC(long unix)
        {
            if (unix == 0)
            {
                // unixが0なのは時刻が指定されていないということなので、EpochTimeを返す
                return EpochTime;
            }

            return EpochTime.AddMilliseconds(unix);
        }

        /// <summary>
        /// UNIX Time -> JST
        /// </summary>
        public static DateTime UnixToJST(long unix) => UTCToJST(UnixToUTC(unix));

        /// <summary>
        /// JST -> Unix
        /// </summary>
        public static long JSTToUnix(DateTime jst) => UTCToUnix(JSTToUTC(jst));

        /// <summary>
        /// UTC -> JST
        /// </summary>
        public static DateTime UTCToJST(DateTime utc) => utc.AddHours(jstTime);

        /// <summary>
        /// JST -> UTC
        /// 9時間引かれた値
        /// </summary>
        public static DateTime JSTToUTC(DateTime jst) => jst.AddHours(-jstTime);

        public static string ToStringDateTime(DateTime time) => ToStringDateTime(time, stringDefine);

        public static string ToStringDateTime(DateTime time, string format) => time.ToString(format);

        public static DateTime StringToDateTime(string time) => DateTime.Parse(time);

        /// <summary>
        /// 端末のローカル時間を取得する
        /// </summary>
        public static long GetLocalUnixWithUTCNow() => UTCToUnix(DateTime.UtcNow);

        /// <summary>
        /// 秒数から00:00の形式に変換して返却
        /// </summary>
        public static string ToStringSecondToMinute(int totalSec)
        {
            var min = totalSec / 60;
            var sec = totalSec % 60;
            return $"{min:00}:{sec:00}";
        }

        /// <summary>
        /// 現在時刻が指定された期間内かをローカルUTCNowで判定します
        /// 開始時刻か終了時刻の一方がない場合はnullを指定する
        /// </summary>
        public static bool IsInTermLocalUTCNow(DateTime? startDate, DateTime? endDate) =>
            IsInTerm(startDate, endDate, DateTime.UtcNow);

        /// <summary>
        /// 現在時刻が指定された期間内かを判定します(UnixTime版)
        /// 開始時刻か終了時刻の一方がない場合はnullを指定する
        /// </summary>
        public static bool IsInTermLocalUnix(long? startTime, long? endTime)
        {
            DateTime? startDate = startTime.HasValue ? (DateTime?) UnixToUTC(startTime.Value) : null;
            DateTime? endDate = endTime.HasValue ? (DateTime?) UnixToUTC(endTime.Value) : null;
            return IsInTermLocalUTCNow(startDate, endDate);
        }

        /// <summary>
        /// 特定時刻が指定された期間内かを判定します
        /// 開始時刻か終了時刻の一方がない場合はnullを指定する
        /// </summary>
        public static bool IsInTerm(DateTime? startDate, DateTime? endDate, DateTime targetTime)
        {
            // EpochTimeやnullの場合は無視する
            var ignoreStartDate = startDate == null || startDate == EpochTime;
            var ignoreEndDate = endDate == null || endDate == EpochTime;

            if (ignoreStartDate && ignoreEndDate)
            {
                return true;
            }

            if (ignoreStartDate)
            {
                return targetTime <= endDate;
            }

            if (ignoreEndDate)
            {
                return startDate <= targetTime;
            }

            return startDate <= targetTime && targetTime <= endDate;
        }
    }
}