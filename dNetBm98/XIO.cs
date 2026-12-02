using System;
using System.Globalization;

namespace dNetBm98
{

  /// <summary>
  /// Culture Invariant number IO
  /// </summary>
  public static class XIO
  {
    // TryParseX

    /// <summary>
    /// Culture Invariant Parse (assumes decimal point)
    /// </summary>
    /// <param name="s">A string</param>
    /// <returns>True if successful</returns>
    public static decimal ParseXm( string s ) => decimal.Parse( s, NumberStyles.Float, CultureInfo.InvariantCulture );
    /// <summary>
    /// Culture Invariant Parse (assumes decimal point)
    /// </summary>
    /// <param name="s">A string</param>
    /// <returns>True if successful</returns>
    public static double ParseXd( string s ) => double.Parse( s, NumberStyles.Float, CultureInfo.InvariantCulture );
    /// <summary>
    /// Culture Invariant Parse (assumes decimal point)
    /// </summary>
    /// <param name="s">A string</param>
    /// <returns>True if successful</returns>
    public static float ParseXf( string s ) => float.Parse( s, NumberStyles.Float, CultureInfo.InvariantCulture );

    /// <summary>
    /// Culture Invariant Parse
    /// </summary>
    /// <param name="s">A string</param>
    /// <returns>True if successful</returns>
    public static sbyte ParseXsb( string s ) => sbyte.Parse( s, NumberStyles.Integer, CultureInfo.InvariantCulture );
    /// <summary>
    /// Culture Invariant Parse
    /// </summary>
    /// <param name="s">A string</param>
    /// <returns>True if successful</returns>
    public static short ParseXs( string s ) => short.Parse( s, NumberStyles.Integer, CultureInfo.InvariantCulture );
    /// <summary>
    /// Culture Invariant Parse
    /// </summary>
    /// <param name="s">A string</param>
    /// <returns>True if successful</returns>
    public static int ParseXi( string s ) => int.Parse( s, NumberStyles.Integer, CultureInfo.InvariantCulture );
    /// <summary>
    /// Culture Invariant Parse
    /// </summary>
    /// <param name="s">A string</param>
    /// <returns>True if successful</returns>
    public static long ParseXl( string s ) => long.Parse( s, NumberStyles.Integer, CultureInfo.InvariantCulture );

    /// <summary>
    /// Culture Invariant Parse
    /// </summary>
    /// <param name="s">A string</param>
    /// <returns>True if successful</returns>
    public static byte ParseXb( string s ) => byte.Parse( s, NumberStyles.Integer, CultureInfo.InvariantCulture );
    /// <summary>
    /// Culture Invariant Parse
    /// </summary>
    /// <param name="s">A string</param>
    /// <returns>True if successful</returns>
    public static ushort ParseXus( string s ) => ushort.Parse( s, NumberStyles.Integer, CultureInfo.InvariantCulture );
    /// <summary>
    /// Culture Invariant Parse
    /// </summary>
    /// <param name="s">A string</param>
    /// <returns>True if successful</returns>
    public static uint ParseXui( string s ) => uint.Parse( s, NumberStyles.Integer, CultureInfo.InvariantCulture );
    /// <summary>
    /// Culture Invariant Parse
    /// </summary>
    /// <param name="s">A string</param>
    /// <returns>True if successful</returns>
    public static ulong ParseXul( string s ) => ulong.Parse( s, NumberStyles.Integer, CultureInfo.InvariantCulture );


    // TryParseX

    /// <summary>
    /// Culture Invariant TryParse (assumes decimal point)
    /// </summary>
    /// <param name="s">A string</param>
    /// <param name="num">out a number</param>
    /// <returns>True if successful</returns>
    public static bool TryParseX( string s, out decimal num )
      => decimal.TryParse( s, NumberStyles.Float, CultureInfo.InvariantCulture, out num );
    /// <summary>
    /// Culture Invariant TryParse (assumes decimal point)
    /// </summary>
    /// <param name="s">A string</param>
    /// <param name="num">out a number</param>
    /// <returns>True if successful</returns>
    public static bool TryParseX( string s, out double num )
      => double.TryParse( s, NumberStyles.Float, CultureInfo.InvariantCulture, out num );
    /// <summary>
    /// Culture Invariant TryParse (assumes decimal point)
    /// </summary>
    /// <param name="s">A string</param>
    /// <param name="num">out a number</param>
    /// <returns>True if successful</returns>
    public static bool TryParseX( string s, out float num )
      => float.TryParse( s, NumberStyles.Float, CultureInfo.InvariantCulture, out num );

    /// <summary>
    /// Culture Invariant TryParse
    /// </summary>
    /// <param name="s">A string</param>
    /// <param name="num">out a number</param>
    /// <returns>True if successful</returns>
    public static bool TryParseX( string s, out sbyte num )
      => sbyte.TryParse( s, NumberStyles.Integer, CultureInfo.InvariantCulture, out num );
    /// <summary>
    /// Culture Invariant TryParse
    /// </summary>
    /// <param name="s">A string</param>
    /// <param name="num">out a number</param>
    /// <returns>True if successful</returns>
    public static bool TryParseX( string s, out short num )
      => short.TryParse( s, NumberStyles.Integer, CultureInfo.InvariantCulture, out num );
    /// <summary>
    /// Culture Invariant TryParse
    /// </summary>
    /// <param name="s">A string</param>
    /// <param name="num">out a number</param>
    /// <returns>True if successful</returns>
    public static bool TryParseX( string s, out int num )
      => int.TryParse( s, NumberStyles.Integer, CultureInfo.InvariantCulture, out num );
    /// <summary>
    /// Culture Invariant TryParse
    /// </summary>
    /// <param name="s">A string</param>
    /// <param name="num">out a number</param>
    /// <returns>True if successful</returns>
    public static bool TryParseX( string s, out long num )
      => long.TryParse( s, NumberStyles.Integer, CultureInfo.InvariantCulture, out num );

    /// <summary>
    /// Culture Invariant TryParse
    /// </summary>
    /// <param name="s">A string</param>
    /// <param name="num">out a number</param>
    /// <returns>True if successful</returns>
    public static bool TryParseX( string s, out byte num )
      => byte.TryParse( s, NumberStyles.Integer, CultureInfo.InvariantCulture, out num );
    /// <summary>
    /// Culture Invariant TryParse
    /// </summary>
    /// <param name="s">A string</param>
    /// <param name="num">out a number</param>
    /// <returns>True if successful</returns>
    public static bool TryParseX( string s, out ushort num )
      => ushort.TryParse( s, NumberStyles.Integer, CultureInfo.InvariantCulture, out num );
    /// <summary>
    /// Culture Invariant TryParse
    /// </summary>
    /// <param name="s">A string</param>
    /// <param name="num">out a number</param>
    /// <returns>True if successful</returns>
    public static bool TryParseX( string s, out uint num )
      => uint.TryParse( s, NumberStyles.Integer, CultureInfo.InvariantCulture, out num );
    /// <summary>
    /// Culture Invariant TryParse
    /// </summary>
    /// <param name="s">A string</param>
    /// <param name="num">out a number</param>
    /// <returns>True if successful</returns>
    public static bool TryParseX( string s, out ulong num )
      => ulong.TryParse( s, NumberStyles.Integer, CultureInfo.InvariantCulture, out num );

    // ToStringX

    /// <summary>
    /// A full precision number string with invariant culture (decimal point)
    /// </summary>
    /// <param name="num">A number</param>
    /// <returns>A string</returns>
    public static string ToStringX( this decimal num ) => num.ToString( "G", CultureInfo.InvariantCulture );
    /// <summary>
    /// A full precision number string with invariant culture (decimal point)
    /// </summary>
    /// <param name="num">A number</param>
    /// <returns>A string</returns>
    public static string ToStringX( this double num ) => num.ToString( "G17", CultureInfo.InvariantCulture );
    /// <summary>
    /// A full precision number string with invariant culture (decimal point)
    /// </summary>
    /// <param name="num">A number</param>
    /// <returns>A string</returns>
    public static string ToStringX( this float num ) => num.ToString( "G9", CultureInfo.InvariantCulture );

    /// <summary>
    /// A full precision number string with invariant culture
    /// </summary>
    /// <param name="num">A number</param>
    /// <returns>A string</returns>
    public static string ToStringX( this sbyte num ) => num.ToString( "G", CultureInfo.InvariantCulture );
    /// <summary>
    /// A full precision number string with invariant culture
    /// </summary>
    /// <param name="num">A number</param>
    /// <returns>A string</returns>
    public static string ToStringX( this short num ) => num.ToString( "G", CultureInfo.InvariantCulture );
    /// <summary>
    /// A full precision number string with invariant culture
    /// </summary>
    /// <param name="num">A number</param>
    /// <returns>A string</returns>
    public static string ToStringX( this int num ) => num.ToString( "G", CultureInfo.InvariantCulture );
    /// <summary>
    /// A full precision number string with invariant culture
    /// </summary>
    /// <param name="num">A number</param>
    /// <returns>A string</returns>
    public static string ToStringX( this long num ) => num.ToString( "G", CultureInfo.InvariantCulture );
    /// <summary>
    /// A full precision number string with invariant culture
    /// </summary>
    /// <param name="num">A number</param>
    /// <returns>A string</returns>
    public static string ToStringX( this byte num ) => num.ToString( "G", CultureInfo.InvariantCulture );
    /// <summary>
    /// A full precision number string with invariant culture
    /// </summary>
    /// <param name="num">A number</param>
    /// <returns>A string</returns>
    public static string ToStringX( this ushort num ) => num.ToString( "G", CultureInfo.InvariantCulture );
    /// <summary>
    /// A full precision number string with invariant culture
    /// </summary>
    /// <param name="num">A number</param>
    /// <returns>A string</returns>
    public static string ToStringX( this uint num ) => num.ToString( "G", CultureInfo.InvariantCulture );
    /// <summary>
    /// A full precision number string with invariant culture
    /// </summary>
    /// <param name="num">A number</param>
    /// <returns>A string</returns>
    public static string ToStringX( this ulong num ) => num.ToString( "G", CultureInfo.InvariantCulture );

    // FormatX

    /// <summary>
    /// Culture Invariant Formatting
    /// </summary>
    /// <param name="num">A number</param>
    /// <param name="s">A format string containing {0[format]} as placeholder</param>
    /// <returns>A formatted string</returns>
    public static string FormatX( decimal num, string s ) => string.Format( CultureInfo.InvariantCulture, s, num );
    /// <summary>
    /// Culture Invariant Formatting
    /// </summary>
    /// <param name="num">A number</param>
    /// <param name="s">A format string containing {0[format]} as placeholder</param>
    /// <returns>A formatted string</returns>
    public static string FormatX( double num, string s ) => string.Format( CultureInfo.InvariantCulture, s, num );
    /// <summary>
    /// Culture Invariant Formatting
    /// </summary>
    /// <param name="num">A number</param>
    /// <param name="s">A format string containing {0[format]} as placeholder</param>
    /// <returns>A formatted string</returns>
    public static string FormatX( float num, string s ) => string.Format( CultureInfo.InvariantCulture, s, num );

    /// <summary>
    /// Culture Invariant Formatting
    /// </summary>
    /// <param name="num">A number</param>
    /// <param name="s">A format string containing {0[format]} as placeholder</param>
    /// <returns>A formatted string</returns>
    public static string FormatX( sbyte num, string s ) => string.Format( CultureInfo.InvariantCulture, s, num );
    /// <summary>
    /// Culture Invariant Formatting
    /// </summary>
    /// <param name="num">A number</param>
    /// <param name="s">A format string containing {0[format]} as placeholder</param>
    /// <returns>A formatted string</returns>
    public static string FormatX( short num, string s ) => string.Format( CultureInfo.InvariantCulture, s, num );
    /// <summary>
    /// Culture Invariant Formatting
    /// </summary>
    /// <param name="num">A number</param>
    /// <param name="s">A format string containing {0[format]} as placeholder</param>
    /// <returns>A formatted string</returns>
    public static string FormatX( int num, string s ) => string.Format( CultureInfo.InvariantCulture, s, num );
    /// <summary>
    /// Culture Invariant Formatting
    /// </summary>
    /// <param name="num">A number</param>
    /// <param name="s">A format string containing {0[format]} as placeholder</param>
    /// <returns>A formatted string</returns>
    public static string FormatX( long num, string s ) => string.Format( CultureInfo.InvariantCulture, s, num );

    /// <summary>
    /// Culture Invariant Formatting
    /// </summary>
    /// <param name="num">A number</param>
    /// <param name="s">A format string containing {0[format]} as placeholder</param>
    /// <returns>A formatted string</returns>
    public static string FormatX( byte num, string s ) => string.Format( CultureInfo.InvariantCulture, s, num );
    /// <summary>
    /// Culture Invariant Formatting
    /// </summary>
    /// <param name="num">A number</param>
    /// <param name="s">A format string containing {0[format]} as placeholder</param>
    /// <returns>A formatted string</returns>
    public static string FormatX( ushort num, string s ) => string.Format( CultureInfo.InvariantCulture, s, num );
    /// <summary>
    /// Culture Invariant Formatting
    /// </summary>
    /// <param name="num">A number</param>
    /// <param name="s">A format string containing {0[format]} as placeholder</param>
    /// <returns>A formatted string</returns>
    public static string FormatX( uint num, string s ) => string.Format( CultureInfo.InvariantCulture, s, num );
    /// <summary>
    /// Culture Invariant Formatting
    /// </summary>
    /// <param name="num">A number</param>
    /// <param name="s">A format string containing {0[format]} as placeholder</param>
    /// <returns>A formatted string</returns>
    public static string FormatX( ulong num, string s ) => string.Format( CultureInfo.InvariantCulture, s, num );

    // --- Boolean support ---

    /// <summary>
    /// Culture Invariant Parse (true/false)
    /// </summary>
    /// <param name="s">A string</param>
    /// <returns>True if successful</returns>
    public static bool ParseXbool( string s ) => bool.Parse( s );
    /// <summary>
    /// Culture Invariant TryParse (true/false)
    /// </summary>
    /// <param name="s">A string</param>
    /// <param name="num">out a bool</param>
    /// <returns>True if successful</returns>
    public static bool TryParseX( string s, out bool num ) => bool.TryParse( s, out num );
    /// <summary>
    /// A culture invariant bool string (true/false)
    /// </summary>
    /// <param name="num">A bool</param>
    /// <returns>A string</returns>
    public static string ToStringX( this bool num ) => num.ToString( CultureInfo.InvariantCulture );

    // --- Char support ---

    /// <summary>
    /// Culture Invariant Parse
    /// </summary>
    /// <param name="s">A string</param>
    /// <returns>True if successful</returns>
    public static char ParseXc( string s ) => char.Parse( s );
    /// <summary>
    /// Culture Invariant TryParse
    /// </summary>
    /// <param name="s">A string</param>
    /// <param name="num">out a char</param>
    /// <returns>True if successful</returns>
    public static bool TryParseX( string s, out char num ) => char.TryParse( s, out num );
    /// <summary>
    /// A culture invariant char string
    /// </summary>
    /// <param name="num">A char</param>
    /// <returns>A string</returns>
    public static string ToStringX( this char num ) => num.ToString( CultureInfo.InvariantCulture );

    // --- DateTime support ---

    /// <summary>
    /// Culture Invariant Parse (round-trip kind preserved)
    /// </summary>
    /// <param name="s">A string</param>
    /// <returns>True if successful</returns>
    public static DateTime ParseXdt( string s ) => DateTime.Parse( s, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind );
    /// <summary>
    /// Culture Invariant TryParse (round-trip kind preserved)
    /// </summary>
    /// <param name="s">A string</param>
    /// <param name="num">out a DateTime</param>
    /// <returns>True if successful</returns>
    public static bool TryParseX( string s, out DateTime num )
      => DateTime.TryParse( s, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out num );
    /// <summary>
    /// A culture invariant DateTime string (ISO 8601 round-trip format)
    /// </summary>
    /// <param name="num">A DateTime</param>
    /// <returns>A string</returns>
    public static string ToStringX( this DateTime num ) => num.ToString( "o", CultureInfo.InvariantCulture );

    // --- DateTimeOffset support ---

    /// <summary>
    /// Culture Invariant Parse (round-trip kind preserved)
    /// </summary>
    /// <param name="s">A string</param>
    /// <returns>True if successful</returns>
    public static DateTimeOffset ParseXdto( string s ) => DateTimeOffset.Parse( s, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind );
    /// <summary>
    /// Culture Invariant TryParse (round-trip kind preserved)
    /// </summary>
    /// <param name="s">A string</param>
    /// <param name="num">out a DateTimeOffset</param>
    /// <returns>True if successful</returns>
    public static bool TryParseX( string s, out DateTimeOffset num )
      => DateTimeOffset.TryParse( s, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out num );
    /// <summary>
    /// A culture invariant DateTimeOffset string (ISO 8601 round-trip format)
    /// </summary>
    /// <param name="num">A DateTimeOffset</param>
    /// <returns>A string</returns>
    public static string ToStringX( this DateTimeOffset num ) => num.ToString( "o", CultureInfo.InvariantCulture );

    // --- TimeSpan support ---

    /// <summary>
    /// Culture Invariant Parse
    /// </summary>
    /// <param name="s">A string</param>
    /// <returns>True if successful</returns>
    public static TimeSpan ParseXts( string s ) => TimeSpan.Parse( s, CultureInfo.InvariantCulture );
    /// <summary>
    /// Culture Invariant TryParse
    /// </summary>
    /// <param name="s">A string</param>
    /// <param name="num">out a TimeSpan</param>
    /// <returns>True if successful</returns>
    public static bool TryParseX( string s, out TimeSpan num ) => TimeSpan.TryParse( s, CultureInfo.InvariantCulture, out num );
    /// <summary>
    /// A culture invariant TimeSpan string
    /// </summary>
    /// <param name="num">A TimeSpan</param>
    /// <returns>A string</returns>
    public static string ToStringX( this TimeSpan num ) => num.ToString( "c" );

  }
}
