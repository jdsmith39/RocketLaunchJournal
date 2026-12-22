using System;

public static class DateAndTimeExtensions
{

  public static string ToDateString(this DateTime value)
  {
    return value.ToString("MM-dd-yyyy");
  }

  public static string ToDateString(this DateTime? value)
  {
    if (value == null)
      return string.Empty;
    return value.Value.ToString("MM-dd-yyyy");
  }

  public static string ToDateString(this DateOnly? value)
  {
    if (value == null)
      return string.Empty;
    return value.Value.ToString("MM-dd-yyyy");
  }
}
