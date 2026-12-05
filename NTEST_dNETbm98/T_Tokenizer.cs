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
    public void EmptyStream_Test( )
    {
      using (var s = XString.AsStream( "", System.Text.Encoding.UTF8 )) {
        using (var reader = new StreamReader( s )) {
          var tk = new StreamTokenizer( reader );

          // EOS now
          _tOut = tk.NextToken( );
          Assert.IsNull( _tOut );
        }
      }
    }

    [TestMethod]
    public void NoDelimiter_Test( )
    {
      _token1 = "ABC DEF \t TEST";
      _tokenString = _token1;
      using (var s = XString.AsStream( _tokenString, System.Text.Encoding.UTF8 )) {
        using (var reader = new StreamReader( s )) {
          // use provided functions
          var tk = new StreamTokenizer( reader,
            StreamTokenizer.DefaultFalse,   // no delim,
            StreamTokenizer.DefaultFalse ); //no charToken

          // must return the whole line
          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token1, _tOut );

          // EOS now
          _tOut = tk.NextToken( );
          Assert.IsNull( _tOut );
        }
      }
    }

    [TestMethod]
    public void DelimiterFunc_Test( )
    {
      _token1 = "ABC DEF";
      _token2 = "TEST";
      _tokenString = _token1 + "\t" + _token2;
      using (var s = XString.AsStream( _tokenString, System.Text.Encoding.UTF8 )) {
        using (var reader = new StreamReader( s )) {
          var tk = new StreamTokenizer( reader,
            ( char c ) => { return (c == '\t'); },
            StreamTokenizer.DefaultFalse );

          // delimiter is only tab (and newline...)
          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token1, _tOut );

          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token2, _tOut );

          // EOS now
          _tOut = tk.NextToken( );
          Assert.IsNull( _tOut );
        }
      }
    }

    [TestMethod]
    public void NonEmptyStream_Test( )
    {
      _token1 = "TEST";
      _tokenString = _token1;

      using (var s = XString.AsStream( _tokenString, System.Text.Encoding.UTF8 )) {
        using (var reader = new StreamReader( s )) {
          var tk = new StreamTokenizer( reader );

          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token1, _tOut );

          // EOS now
          _tOut = tk.NextToken( );
          Assert.IsNull( _tOut );
        }
      }
    }

    [TestMethod]
    public void LineNumbers_Test( )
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

          // EOS now
          _tOut = tk.NextToken( );
          Assert.IsNull( _tOut );
        }
      }
    }

    [TestMethod]
    public void MyDelimiterX_Test( )
    {
      _token1 = "TEST";
      _token2 = "MORETEST";
      _token3 = "EVENMORETEST";
      _tokenString = _token1 + "X" + _token2 + " \n " + _token3;

      using (var s = XString.AsStream( _tokenString, System.Text.Encoding.UTF8 )) {
        using (var reader = new StreamReader( s )) {
          var tk = new StreamTokenizer( reader, new char[] { 'X' } ); // additionally use X as delimiter

          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token1, _tOut );

          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token2, _tOut );

          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token3, _tOut );

          // EOS now
          _tOut = tk.NextToken( );
          Assert.IsNull( _tOut );
        }
      }
    }


    [TestMethod]
    public void MyCharTokenBrace_Test( )
    {
      _token1 = "TEST";
      _token2 = "(";
      _token3 = "[something]";
      _token4 = ")";
      _token5 = "TEST";
      _tokenString = _token1 + " " + _token2 + "  \t " + _token3 + "  \r   " + _token4 + "   \n" + _token5;

      using (var s = XString.AsStream( _tokenString, System.Text.Encoding.UTF8 )) {
        using (var reader = new StreamReader( s )) {
          var tk = new StreamTokenizer( reader, delimiters: null, charToken: new char[] { '(', ')' } );
          // added braces as tokens (but not brackets)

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

          // EOS now
          _tOut = tk.NextToken( );
          Assert.IsNull( _tOut );
        }
      }
    }


    [TestMethod]
    public void DecSeparator_Test( )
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
          tk.Use_IsPunctuation = true; // considers punctuation as delimiter
          // decimal point should take precedence over IsPunctuation and not split the number
          tk.Token_DecimalSeparator = '.';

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

          // EOS now
          _tOut = tk.NextToken( );
          Assert.IsNull( _tOut );
        }
      }
    }

    [TestMethod]
    public void SkipEOL_Test( )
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

          // EOS now
          _tOut = tk.NextToken( );
          Assert.IsNull( _tOut );
        }
      }
    }

    [TestMethod]
    public void IsControl_Test( )
    {
      _token1 = "TEST";
      _token2 = "ABC";
      _token3 = "XYZ";
      _tokenString = _token1 + "\x01" + _token2 + "\x02" + _token3; // control chars as delimiter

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

          // EOS now
          _tOut = tk.NextToken( );
          Assert.IsNull( _tOut );
        }
      }
    }

    [TestMethod]
    public void EmptyLines_Test( )
    {
      _token1 = "TEST";
      _token2 = "ABC";
      _token3 = "XYZ";
      _tokenString = _token1 + "\n\n" + _token2 + "\n \n" + _token3;

      using (var s = XString.AsStream( _tokenString, System.Text.Encoding.UTF8 )) {
        using (var reader = new StreamReader( s )) {
          var tk = new StreamTokenizer( reader );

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

          // EOS now
          _tOut = tk.NextToken( );
          Assert.IsNull( _tOut );
        }
      }
    }


    [TestMethod]
    public void Unget_Test( )
    {
      _token1 = "TEST";
      _token2 = "MORE_TEST";
      _tokenString = _token1 + " " + _token2;

      using (var s = XString.AsStream( _tokenString, System.Text.Encoding.UTF8 )) {
        using (var reader = new StreamReader( s )) {
          var tk = new StreamTokenizer( reader );

          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token1, _tOut );

          // return token1
          tk.Unget( _token1 );

          // and get it again
          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token1, _tOut );

          // only now the next
          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token2, _tOut );

          // EOS now
          _tOut = tk.NextToken( );
          Assert.IsNull( _tOut );
        }
      }
    }

    [TestMethod]
    public void UngetMore_Test( )
    {
      _token1 = "TEST";
      _token2 = "MORE_TEST";
      _token3 = "NOT_IN_STREAM_TOKEN";

      _tokenString = _token1 + " " + _token2;

      using (var s = XString.AsStream( _tokenString, System.Text.Encoding.UTF8 )) {
        using (var reader = new StreamReader( s )) {
          var tk = new StreamTokenizer( reader );

          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token1, _tOut );

          // return token1
          tk.Unget( _token1 );
          // return a new token3
          tk.Unget( _token3 );

          // and get token1 again
          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token1, _tOut );
          // and get new token3
          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token3, _tOut );

          // only now the next
          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token2, _tOut );

          // EOS now
          _tOut = tk.NextToken( );
          Assert.IsNull( _tOut );
        }
      }
    }

    [TestMethod]
    public void UngetIgnore_Test( )
    {
      _token1 = "TEST";
      _token2 = "MORE_TEST";
      _tokenString = _token1 + " " + _token2;

      using (var s = XString.AsStream( _tokenString, System.Text.Encoding.UTF8 )) {
        using (var reader = new StreamReader( s )) {
          var tk = new StreamTokenizer( reader );

          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token1, _tOut );

          // return an empty token
          tk.Unget( "" );

          // should be ignored and get the next
          _tOut = tk.NextToken( );
          Assert.IsNotNull( _tOut );
          Assert.AreEqual( _token2, _tOut );

          // EOS now
          _tOut = tk.NextToken( );
          Assert.IsNull( _tOut );
        }
      }
    }



    [TestMethod]
    public void ThrowArg_Test01( )
    {
      using (var s = XString.AsStream( "ANY STRING", System.Text.Encoding.UTF8 )) {
        using (var reader = new StreamReader( s )) {

          Assert.ThrowsExactly<ArgumentNullException>(
            ( ) => {
              var tk = new StreamTokenizer( reader,
                null,   // CANNOT BE NULL
                StreamTokenizer.DefaultFalse );
            } );

        }
      }
    }
    [TestMethod]
    public void ThrowArg_Test02( )
    {
      Assert.ThrowsExactly<ArgumentNullException>(
        ( ) => {
          var tk = new StreamTokenizer( null );   // CANNOT BE NULL
        } );

    }



  }
}
