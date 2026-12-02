using dNetBm98;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using System;
using System.Diagnostics;
using System.Globalization;

namespace NTEST_dNETbm98
{
  [TestClass]
  public class T_XIO
  {
    // set on init
    private static CultureInfo _localCulture = CultureInfo.CurrentCulture;
    // test culture which does have a number format which is not using decimal points
    private void SetTestCulture( )
    {
      CultureInfo.CurrentCulture = new CultureInfo( "it_it" ); // uses comma as decimal point
    }

    // test culture which does have a number format which is not using decimal points
    private void ResetCulture( )
    {
      CultureInfo.CurrentCulture = new CultureInfo( _localCulture.LCID ); // uses comma as decimal point
    }

    /// <summary>
    /// Basic Test Serializers
    /// 
    /// </summary>
    [TestMethod]
    public void Test_XRealNumbers( )
    {
      string str = "";

      float f;
      float fx;
      f = 1.25f; // when choosing a number take care of representation limits in binary format...
      str = f.ToStringX( );
      Assert.AreEqual( "1.25", str );
      fx = XIO.ParseXf( str );
      Assert.AreEqual( f, fx );

      f = -1.25f;
      str = f.ToStringX( );
      Assert.AreEqual( "-1.25", str );
      fx = XIO.ParseXf( str );
      Assert.AreEqual( f, fx );

      double d;
      double dx;
      d = 1.25d; // when choosing a number take care of representation limits in binary format...
      str = d.ToStringX( );
      Assert.AreEqual( "1.25", str );
      dx = XIO.ParseXd( str );
      Assert.AreEqual( d, dx );

      d = -1.25d;
      str = d.ToStringX( );
      Assert.AreEqual( "-1.25", str );
      dx = XIO.ParseXf( str );
      Assert.AreEqual( d, dx );

      decimal m;
      decimal mx;
      m = 1.25m; // when choosing a number take care of representation limits in binary format...
      str = m.ToStringX( );
      Assert.AreEqual( "1.25", str );
      mx = XIO.ParseXm( str );
      Assert.AreEqual( m, mx );

      m = -1.25m;
      str = m.ToStringX( );
      Assert.AreEqual( "-1.25", str );
      mx = XIO.ParseXm( str );
      Assert.AreEqual( m, mx );

    }

    /// <summary>
    /// Formatters
    /// 
    /// </summary>
    [TestMethod]
    public void Test_XRealFormatter( )
    {
      string str = "";

      float f;
      float fx;
      f = 1.25f;
      str = XIO.FormatX(f,"{0:0.000}" );
      Assert.AreEqual( "1.250", str );
      fx = XIO.ParseXf( str );
      Assert.AreEqual( f, fx );

      f = -1.25f;
      str = XIO.FormatX( f, "{0:0.000}" );
      Assert.AreEqual( "-1.250", str );
      fx = XIO.ParseXf( str );
      Assert.AreEqual( f, fx );

      double d;
      double dx;
      d = 1.25d;
      str = XIO.FormatX( d, "{0:0.000}" );
      Assert.AreEqual( "1.250", str );
      dx = XIO.ParseXd( str );
      Assert.AreEqual( d, dx );

      d = -1.25d;
      str = XIO.FormatX( d, "{0:0.000}" );
      Assert.AreEqual( "-1.250", str );
      dx = XIO.ParseXf( str );
      Assert.AreEqual( d, dx );

      decimal m;
      decimal mx;
      m = 1.25m;
      str = XIO.FormatX( m, "{0:0.000}" );
      Assert.AreEqual( "1.250", str );
      mx = XIO.ParseXm( str );
      Assert.AreEqual( m, mx );

      m = -1.25m;
      str = XIO.FormatX( m, "{0:0.000}" );
      Assert.AreEqual( "-1.250", str );
      mx = XIO.ParseXm( str );
      Assert.AreEqual( m, mx );

    }


    /// <summary>
    /// Test if it works with a culture using , as decimal separator
    /// </summary>
    [TestMethod]
    public void Test_Global( )
    {
      T_GlobalTools.SetTestCulture( );

      string str = "";

      // Serialize and Parse 

      float f;
      float fx;
      f = 1.25f; // when choosing a number take care of representation limits in binary format...
      str = f.ToStringX( );
      Debug.WriteLine( $"f.ToStringX NATIVE: <{f}>   XIO: {str}" );

      Assert.AreEqual( "1.25", str );
      fx = XIO.ParseXf( str );
      Assert.AreEqual( f, fx );

      f = -1.25f;
      str = f.ToStringX( );
      Assert.AreEqual( "-1.25", str );
      fx = XIO.ParseXf( str );
      Assert.AreEqual( f, fx );

      double d;
      double dx;
      d = 1.25d; // when choosing a number take care of representation limits in binary format...
      str = d.ToStringX( );
      Debug.WriteLine( $"d.ToStringX NATIVE: <{d}>   XIO: {str}" );
      Assert.AreEqual( "1.25", str );
      dx = XIO.ParseXd( str );
      Assert.AreEqual( d, dx );

      d = -1.25d;
      str = d.ToStringX( );
      Assert.AreEqual( "-1.25", str );
      dx = XIO.ParseXf( str );
      Assert.AreEqual( d, dx );

      decimal m;
      decimal mx;
      m = 1.25m; // when choosing a number take care of representation limits in binary format...
      str = m.ToStringX( );
      Debug.WriteLine( $"m.ToStringX NATIVE: <{m}>   XIO: {str}" );
      Assert.AreEqual( "1.25", str );
      mx = XIO.ParseXm( str );
      Assert.AreEqual( m, mx );

      m = -1.25m;
      str = m.ToStringX( );
      Assert.AreEqual( "-1.25", str );
      mx = XIO.ParseXm( str );
      Assert.AreEqual( m, mx );

      // Formatter
      f = 1.25f;
      str = XIO.FormatX( f, "{0:0.000}" );
      Debug.WriteLine( $"XIO.FormatX( f ) NATIVE: <{f}>   XIO: {str}" );
      Assert.AreEqual( "1.250", str );
      fx = XIO.ParseXf( str );
      Assert.AreEqual( f, fx );

      f = -1.25f;
      str = XIO.FormatX( f, "{0:0.000}" );
      Assert.AreEqual( "-1.250", str );
      fx = XIO.ParseXf( str );
      Assert.AreEqual( f, fx );

      d = 1.25d;
      str = XIO.FormatX( d, "{0:0.000}" );
      Debug.WriteLine( $"XIO.FormatX( d ) NATIVE: <{d}>   XIO: {str}" );
      Assert.AreEqual( "1.250", str );
      dx = XIO.ParseXd( str );
      Assert.AreEqual( d, dx );

      d = -1.25d;
      str = XIO.FormatX( d, "{0:0.000}" );
      Assert.AreEqual( "-1.250", str );
      dx = XIO.ParseXf( str );
      Assert.AreEqual( d, dx );

      m = 1.25m;
      str = XIO.FormatX( m, "{0:0.000}" );
      Debug.WriteLine( $"XIO.FormatX( m ) NATIVE: <{m}>   XIO: {str}" );
      Assert.AreEqual( "1.250", str );
      mx = XIO.ParseXm( str );
      Assert.AreEqual( m, mx );

      m = -1.25m;
      str = XIO.FormatX( m, "{0:0.000}" );
      Assert.AreEqual( "-1.250", str );
      mx = XIO.ParseXm( str );
      Assert.AreEqual( m, mx );

      T_GlobalTools.ResetCulture( );
    }

    /// <summary>
    /// Test bool ParseXbool / ToStringX round-trip
    /// </summary>
    [TestMethod]
    public void Test_XBool( )
    {
      string str;

      bool b;
      bool bx;

      b = true;
      str = b.ToStringX( );
      Assert.AreEqual( "True", str );
      bx = XIO.ParseXbool( str );
      Assert.AreEqual( b, bx );

      b = false;
      str = b.ToStringX( );
      Assert.AreEqual( "False", str );
      bx = XIO.ParseXbool( str );
      Assert.AreEqual( b, bx );

      // TryParseX bool
      Assert.IsTrue( XIO.TryParseX( "True", out bx ) );
      Assert.IsTrue( bx );
      Assert.IsTrue( XIO.TryParseX( "False", out bx ) );
      Assert.IsFalse( bx );
      Assert.IsFalse( XIO.TryParseX( "yes", out bx ) );
    }

    /// <summary>
    /// Test char ParseXc / ToStringX round-trip
    /// </summary>
    [TestMethod]
    public void Test_XChar( )
    {
      string str;

      char c;
      char cx;

      c = 'A';
      str = c.ToStringX( );
      Assert.AreEqual( "A", str );
      cx = XIO.ParseXc( str );
      Assert.AreEqual( c, cx );

      c = 'z';
      str = c.ToStringX( );
      Assert.AreEqual( "z", str );
      cx = XIO.ParseXc( str );
      Assert.AreEqual( c, cx );

      // TryParseX char
      Assert.IsTrue( XIO.TryParseX( "M", out cx ) );
      Assert.AreEqual( 'M', cx );
      Assert.IsFalse( XIO.TryParseX( "AB", out cx ) );
    }

    /// <summary>
    /// Test DateTime ParseXdt / ToStringX round-trip
    /// </summary>
    [TestMethod]
    public void Test_XDateTime( )
    {
      string str;

      DateTime dt;
      DateTime dtx;

      dt = new DateTime( 2024, 3, 15, 10, 30, 45, DateTimeKind.Utc );
      str = dt.ToStringX( );
      Assert.AreEqual( "2024-03-15T10:30:45.0000000Z", str );
      dtx = XIO.ParseXdt( str );
      Assert.AreEqual( dt, dtx );
      Assert.AreEqual( DateTimeKind.Utc, dtx.Kind );

      dt = new DateTime( 2024, 7, 1, 0, 0, 0, DateTimeKind.Local );
      str = dt.ToStringX( );
      dtx = XIO.ParseXdt( str );
      Assert.AreEqual( dt, dtx );

      // TryParseX DateTime
      Assert.IsTrue( XIO.TryParseX( "2024-03-15T10:30:45.0000000Z", out dtx ) );
      Assert.AreEqual( new DateTime( 2024, 3, 15, 10, 30, 45, DateTimeKind.Utc ), dtx );
      Assert.IsFalse( XIO.TryParseX( "not-a-date", out dtx ) );
    }

    /// <summary>
    /// Test DateTimeOffset ParseXdto / ToStringX round-trip
    /// </summary>
    [TestMethod]
    public void Test_XDateTimeOffset( )
    {
      string str;

      DateTimeOffset dto;
      DateTimeOffset dtox;

      dto = new DateTimeOffset( 2024, 3, 15, 10, 30, 45, TimeSpan.FromHours( 2 ) );
      str = dto.ToStringX( );
      Assert.AreEqual( "2024-03-15T10:30:45.0000000+02:00", str );
      dtox = XIO.ParseXdto( str );
      Assert.AreEqual( dto, dtox );

      dto = new DateTimeOffset( 2024, 7, 1, 0, 0, 0, TimeSpan.Zero );
      str = dto.ToStringX( );
      dtox = XIO.ParseXdto( str );
      Assert.AreEqual( dto, dtox );

      // TryParseX DateTimeOffset
      Assert.IsTrue( XIO.TryParseX( "2024-03-15T10:30:45.0000000+02:00", out dtox ) );
      Assert.AreEqual( new DateTimeOffset( 2024, 3, 15, 10, 30, 45, TimeSpan.FromHours( 2 ) ), dtox );
      Assert.IsFalse( XIO.TryParseX( "not-a-date", out dtox ) );
    }

    /// <summary>
    /// Test TimeSpan ParseXts / ToStringX round-trip
    /// </summary>
    [TestMethod]
    public void Test_XTimeSpan( )
    {
      string str;

      TimeSpan ts;
      TimeSpan tsx;

      ts = TimeSpan.FromHours( 3 );
      str = ts.ToStringX( );
      Assert.AreEqual( "03:00:00", str );
      tsx = XIO.ParseXts( str );
      Assert.AreEqual( ts, tsx );

      ts = TimeSpan.FromDays( 1 );
      str = ts.ToStringX( );
      Assert.AreEqual( "1.00:00:00", str );
      tsx = XIO.ParseXts( str );
      Assert.AreEqual( ts, tsx );

      ts = TimeSpan.FromSeconds( 45 );
      str = ts.ToStringX( );
      Assert.AreEqual( "00:00:45", str );
      tsx = XIO.ParseXts( str );
      Assert.AreEqual( ts, tsx );

      // TryParseX TimeSpan
      Assert.IsTrue( XIO.TryParseX( "03:00:00", out tsx ) );
      Assert.AreEqual( TimeSpan.FromHours( 3 ), tsx );
      Assert.IsFalse( XIO.TryParseX( "not-a-timespan", out tsx ) );
    }

    /// <summary>
    /// Test all new types under Italian culture (comma as decimal separator)
    /// to confirm invariant behavior
    /// </summary>
    [TestMethod]
    public void Test_Global_NewTypes( )
    {
      T_GlobalTools.SetTestCulture( );

      string str;

      // --- bool ---
      bool b = true;
      str = b.ToStringX( );
      Assert.AreEqual( "True", str );
      Assert.IsTrue( XIO.ParseXbool( str ) );

      b = false;
      str = b.ToStringX( );
      Assert.AreEqual( "False", str );
      Assert.IsFalse( XIO.ParseXbool( str ) );

      // --- char ---
      char c = 'X';
      str = c.ToStringX( );
      Assert.AreEqual( "X", str );
      Assert.AreEqual( c, XIO.ParseXc( str ) );

      // --- DateTime ---
      DateTime dt = new DateTime( 2024, 3, 15, 10, 30, 45, DateTimeKind.Utc );
      str = dt.ToStringX( );
      Assert.AreEqual( "2024-03-15T10:30:45.0000000Z", str );
      DateTime dtx = XIO.ParseXdt( str );
      Assert.AreEqual( dt, dtx );

      // --- DateTimeOffset ---
      DateTimeOffset dto = new DateTimeOffset( 2024, 7, 1, 12, 0, 0, TimeSpan.FromHours( 5.5 ) );
      str = dto.ToStringX( );
      Assert.AreEqual( "2024-07-01T12:00:00.0000000+05:30", str );
      DateTimeOffset dtox = XIO.ParseXdto( str );
      Assert.AreEqual( dto, dtox );

      // --- TimeSpan ---
      TimeSpan ts = TimeSpan.FromHours( 2 );
      str = ts.ToStringX( );
      Assert.AreEqual( "02:00:00", str );
      TimeSpan tsx = XIO.ParseXts( str );
      Assert.AreEqual( ts, tsx );

      T_GlobalTools.ResetCulture( );
    }



  }
}
