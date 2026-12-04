using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using dNetBm98;
using System.IO;

namespace NTEST_dNETbm98
{
  [TestClass]
  public class T_Tokenizer
  {
    string _tOut;
    string _token1;
    string _token2;
    string _token3;
    string _token4;
    string _token5;
    string _tokenString;


    [TestMethod]
    public void EmptyStreamTest( )
    {
      using (var s = XString.AsStream( "", System.Text.Encoding.UTF8 )) {
        using (var reader = new StreamReader( s )) {
          var tk = new StreamTokenizer( reader );

          _tOut = tk.NextToken( );
          Assert.IsNull( _tOut );
        }
      }
    }

    [TestMethod]
    public void NonEmptyStreamTest_01( )
    {
      _token1 = "TEST";
      _tokenString = _token1;

      using (var s = XString.AsStream( _tokenString, System.Text.Encoding.UTF8 )) {
        using (var reader = new StreamReader( s )) {
          var tk = new StreamTokenizer( reader );

          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token1, _tOut );

          _tOut = tk.NextToken( );
          Assert.IsNull( _tOut );
        }
      }
    }

    [TestMethod]
    public void NonEmptyStreamTest_02( )
    {
      _token1 = "TEST";
      _token2 = "12.5";
      _token3 = "(something)";
      _token4 = "12*45/%";
      _token5 = "TEST";
      _tokenString = _token1 + " " + _token2 + "  \t " + _token3 + "  \r   " + _token4 + "   \n" + _token5;

      using (var s = XString.AsStream( _tokenString, System.Text.Encoding.UTF8 )) {
        using (var reader = new StreamReader( s )) {
          var tk = new StreamTokenizer( reader );

          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token1, _tOut );

          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token2, _tOut );

          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token3, _tOut );
          Assert.AreEqual( 1, tk.Linenum ); // /r splits the line
          // next line
          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token4, _tOut );
          Assert.AreEqual( 2, tk.Linenum ); // /n splits the line
          // next line
          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token5, _tOut );
          Assert.AreEqual( 3, tk.Linenum );

          _tOut = tk.NextToken( );
          Assert.IsNull( _tOut );
        }
      }
    }


    [TestMethod]
    public void NonEmptyStreamTest_03( )
    {
      _token1 = "TEST";
      _token2 = "(";
      _token3 = "something";
      _token4 = ")";
      _token5 = "TEST";
      _tokenString = _token1 + " " + _token2 + "  \t " + _token3 + "  \r   " + _token4 + "   \n" + _token5;

      using (var s = XString.AsStream( _tokenString, System.Text.Encoding.UTF8 )) {
        using (var reader = new StreamReader( s )) {
          var tk = new StreamTokenizer( reader, delimiters: null, charToken: new char[] { '(', ')' } );
          // extract braces as tokens
          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token1, _tOut );

          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token2, _tOut );

          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token3, _tOut );
          Assert.AreEqual( 1, tk.Linenum );
          // next line
          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token4, _tOut );
          Assert.AreEqual( 2, tk.Linenum );
          // next line
          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token5, _tOut );
          Assert.AreEqual( 3, tk.Linenum );

          _tOut = tk.NextToken( );
          Assert.IsNull( _tOut );
        }
      }
    }


    [TestMethod]
    public void NonEmptyStreamTest_04( )
    {
      _token1 = "TEST";
      _token2 = "12.5";
      _token3 = "TEST";
      _token4 = "$"; // take care to not take a punctuation (there are so many...)
      _token5 = "TEST";
      _tokenString = _token1 + " " + _token2 + " ; , \t " + _token3 + "  \r   " + _token4 + "   \n" + _token5;

      using (var s = XString.AsStream( _tokenString, System.Text.Encoding.UTF8 )) {
        using (var reader = new StreamReader( s )) {
          var tk = new StreamTokenizer( reader, delimiters: null, charToken: null );
          // use punctuation as delimiter but not '.' for numbers
          tk.Use_IsPunctuation = true;
          tk.Token_DecimalSeparator = '.'; // should take precedence

          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token1, _tOut );

          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token2, _tOut );

          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token3, _tOut );
          Assert.AreEqual( 1, tk.Linenum );
          // next line
          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token4, _tOut );
          Assert.AreEqual( 2, tk.Linenum );
          // next line
          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token5, _tOut );
          Assert.AreEqual( 3, tk.Linenum );

          _tOut = tk.NextToken( );
          Assert.IsNull( _tOut );
        }
      }
    }

    [TestMethod]
    public void NonEmptyStreamTest_05( )
    {
      _token1 = "TEST";
      _token2 = "12.5";
      _token3 = "; COMMENT"; // using charToken ; to find and skip comments
      _token4 = "More_content";
      _token5 = "TEST";
      _tokenString = _token1 + " " + _token2 + "  \t " + _token3 + "  \r   " + _token4 + "   \n" + _token5;

      using (var s = XString.AsStream( _tokenString, System.Text.Encoding.UTF8 )) {
        using (var reader = new StreamReader( s )) {
          var tk = new StreamTokenizer( reader, delimiters: null, charToken: new char[] { ';' } );
          // single out ; as token

          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token1, _tOut );

          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token2, _tOut );

          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( ";", _tOut ); // should only serve ; 
          Assert.AreEqual( 1, tk.Linenum );
          tk.SkipToEOL( ); // skip COMMENT
          // next line
          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token4, _tOut );
          Assert.AreEqual( 2, tk.Linenum );
          // next line
          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token5, _tOut );
          Assert.AreEqual( 3, tk.Linenum );

          _tOut = tk.NextToken( );
          Assert.IsNull( _tOut );
        }
      }
    }

    [TestMethod]
    public void NonEmptyStreamTest_06( )
    {
      _token1 = "TEST";
      _token2 = "ABC";
      _token3 = "XYZ";
      _tokenString = _token1 + "\x01" + _token2 + "\x02" + _token3;

      using (var s = XString.AsStream( _tokenString, System.Text.Encoding.UTF8 )) {
        using (var reader = new StreamReader( s )) {
          var tk = new StreamTokenizer( reader );
          tk.Use_IsControl = true;

          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token1, _tOut );

          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token2, _tOut );

          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token3, _tOut );

          _tOut = tk.NextToken( );
          Assert.IsNull( _tOut );
        }
      }
    }

    [TestMethod]
    public void NonEmptyStreamTest_07( )
    {
      _token1 = "TEST";
      _token2 = "ABC";
      _token3 = "XYZ";
      _tokenString = _token1 + "\n\n" + _token2 + "\n \n" + _token3;

      using (var s = XString.AsStream( _tokenString, System.Text.Encoding.UTF8 )) {
        using (var reader = new StreamReader( s )) {
          var tk = new StreamTokenizer( reader );
          tk.Use_IsControl = true;

          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token1, _tOut );
          Assert.AreEqual( 1, tk.Linenum );
          // 2 NL
          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token2, _tOut );
          Assert.AreEqual( 3, tk.Linenum );
          // 2 NL
          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token3, _tOut );
          Assert.AreEqual( 5, tk.Linenum );

          _tOut = tk.NextToken( );
          Assert.IsNull( _tOut );
        }
      }
    }



  }
}
