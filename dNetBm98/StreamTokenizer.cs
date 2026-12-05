using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace dNetBm98
{
  /* Thank you for the idea...
   * https://github.com/timdetering/StreamTokenizer/blob/master/StreamTokenizer.cs   
   * 
   * Heavily modified to use UNICODE symbol chasers
   *  uses FIFO buffer now
   *  changed Unget to FIFO, 
   */

  /// <summary>
  /// Tokenizes a Stream of chars from an open reaader
  ///  the reader reads line by line
  ///  i.e. LineBreaks considered by the StreamReader are ALWAYS delimiters
  /// 
  /// NOTE: this is not thread safe, i.e. Unget must be called from the same thread as GetNext
  /// 
  ///  Uses UNICODE IsWhitespace + IsSeparator as default whitespace source
  ///  - you may modify using the Use_Is... properties
  ///  and add your own array in the constructor (default null)
  /// 
  /// Add charTokens which will split the tokenstream but be served as tokens on their own
  ///  - you may modify using the Use_Is...Token properties
  ///  and add your own array in the constructor (default null)
  ///  
  /// Use_Is.. are additive applied
  /// Use_Is... takes precedence over Use_Is...Token or charTokens !!!
  /// 
  /// Token_DecimalSeparator='.' e.g. adds a decimal separator to be considered as part of a token to return numbers
  /// 
  /// </summary>
  public class StreamTokenizer
  {
    /// <summary>
    /// returns false, Default Function template
    /// </summary>
    /// <param name="c">A char</param>
    /// <returns>False</returns>
    public static bool DefaultFalse( char c ) => false;


    // The reader we got for streaming (don't dispose, we don't own it..)
    private StreamReader _readerRef = null;
    // used functions
    private readonly Func<char, bool> IsDelimiter_Used = null;
    private readonly Func<char, bool> IsCharToken_Used = null;


    // supplied delimiter chars
    private readonly HashSet<char> _delimiters = null;
    // supplied charTokens list
    private readonly HashSet<char> _charToken = null;

    // which line number we're processing
    private int _linenum = 0;
    // split string we're working on (FIFO)
    private readonly Queue<string> _lineBuffer = new Queue<string>( );
    // unget queue (FIFO)
    private readonly Queue<string> _ungetBuffer = new Queue<string>( );

    /// <summary>
    /// Wether or not using UNICODE IsWhitespace() as whitespace source (default TRUE)
    ///  this is the most complete one
    /// 
    /// White space characters are the following Unicode characters:
    /// Members of the UnicodeCategory.SpaceSeparator category, which includes the characters SPACE (U+0020), NO-BREAK SPACE( U+00A0), 
    ///   OGHAM SPACE MARK( U+1680), EN QUAD( U+2000), EM QUAD( U+2001), EN SPACE( U+2002), EM SPACE( U+2003), 
    ///   THREE-PER-EM SPACE( U+2004), FOUR-PER-EM SPACE( U+2005), SIX-PER-EM SPACE( U+2006), FIGURE SPACE( U+2007), 
    ///   PUNCTUATION SPACE( U+2008), THIN SPACE( U+2009), HAIR SPACE( U+200A), NARROW NO-BREAK SPACE( U+202F), 
    ///   MEDIUM MATHEMATICAL SPACE( U+205F), and IDEOGRAPHIC SPACE( U+3000).
    /// Members of the UnicodeCategory.LineSeparator category, which consists solely of the LINE SEPARATOR character (U+2028).
    /// Members of the UnicodeCategory.ParagraphSeparator category, which consists solely of the PARAGRAPH SEPARATOR character (U+2029).
    /// The characters CHARACTER TABULATION( U+0009), LINE FEED( U+000A), LINE TABULATION( U+000B), FORM FEED( U+000C), 
    ///   CARRIAGE RETURN( U+000D), and NEXT LINE( U+0085).
    /// 
    /// </summary>
    public bool Use_IsWhitespace { get; set; } = true;

    /// <summary>
    /// Wether or not using UNICODE IsSeparator() as whitespace source (default TRUE)
    ///  adds some more separators
    ///  
    /// Space separators (the UnicodeCategory.SpaceSeparator category), which includes characters such as \u0020.
    /// Line separators( the UnicodeCategory.LineSeparator category ), which includes \u2028.
    /// Paragraph separators( the UnicodeCategory.ParagraphSeparator category ), which includes \u2029.
    /// (but not CR, LF, FF - use IsControl=true or just IsWhitespace=true (default) )
    /// </summary>
    public bool Use_IsSeparator { get; set; } = true;

    /// <summary>
    /// Wether or not using UNICODE IsControl() as whitespace source (default FALSE)
    /// 
    /// Control characters are formatting and other non-printing characters, such as ACK, BEL, CR, FF, LF, and VT. 
    /// The Unicode standard assigns code points from \U0000 to \U001F, \U007F, and from \U0080 to \U009F to control characters. 
    /// According to the Unicode standard, these values are to be interpreted as control characters unless their use 
    /// is otherwise defined by an application. 
    /// Valid control characters are members of the UnicodeCategory.Control category.
    /// </summary>
    public bool Use_IsControl { get; set; } = false;

    /// <summary>
    /// Wether or not using UNICODE IsPunctuation() as whitespace source (default FALSE)
    ///   Chars such as: %*-+'´," > (){}[]
    /// 
    /// Valid punctuation marks are members of the following categories in UnicodeCategory: 
    ///   ConnectorPunctuation, DashPunctuation, OpenPunctuation, ClosePunctuation, InitialQuotePunctuation, 
    ///   FinalQuotePunctuation, or OtherPunctuation. 
    /// </summary>
    public bool Use_IsPunctuation { get; set; } = false;

    /// <summary>
    /// Wether or not using UNICODE IsSymbol() as whitespace source (default FALSE)
    /// 
    /// Valid symbols are members of the following categories in UnicodeCategory: MathSymbol, CurrencySymbol, ModifierSymbol, and OtherSymbol.
    /// Symbols in the Unicode standard are a loosely defined set of characters that include the following:
    ///   Currency symbols.
    ///   Letterlike symbols, which include a set of mathematical alphanumeric symbols as well as symbols such as ℅, №, and ™.
    ///   Number forms, such as subscripts and superscripts.
    ///   Mathematical operators and arrows.
    ///   Geometric symbols, Technical symbols, Braille patterns, Dingbats.
    /// </summary>
    public bool Use_IsSymbol { get; set; } = false;



    /// <summary>
    /// Wether or not using UNICODE IsPunctuation() as charToken source (default FALSE)
    /// 
    /// Valid symbols are members of the following categories in UnicodeCategory: MathSymbol, CurrencySymbol, ModifierSymbol, and OtherSymbol.
    /// Symbols in the Unicode standard are a loosely defined set of characters that include the following:
    ///   Currency symbols.
    ///   Letterlike symbols, which include a set of mathematical alphanumeric symbols as well as symbols such as ℅, №, and ™.
    ///   Number forms, such as subscripts and superscripts.
    ///   Mathematical operators and arrows.
    ///   Geometric symbols, Technical symbols, Braille patterns, Dingbats.
    /// </summary>
    public bool Use_IsPunctuationToken { get; set; } = false;

    /// <summary>
    /// Wether or not using UNICODE IsSymbol() as charToken source (default FALSE)
    /// 
    /// Valid symbols are members of the following categories in UnicodeCategory: MathSymbol, CurrencySymbol, ModifierSymbol, and OtherSymbol.
    /// Symbols in the Unicode standard are a loosely defined set of characters that include the following:
    ///   Currency symbols.
    ///   Letterlike symbols, which include a set of mathematical alphanumeric symbols as well as symbols such as ℅, №, and ™.
    ///   Number forms, such as subscripts and superscripts.
    ///   Mathematical operators and arrows.
    ///   Geometric symbols, Technical symbols, Braille patterns, Dingbats.
    /// </summary>
    public bool Use_IsSymbolToken { get; set; } = false;

    /// <summary>
    /// Which decimal separator is considered as part of a token (default null, none)
    /// </summary>
    public char? Token_DecimalSeparator { get; set; } = null;


    // returns true if it is a delimiter
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private bool IsDelimiter_BuiltIn( char c )
    {
      // first check the user ones which could include letters or digits
      if ((_delimiters != null) && _delimiters.Contains( c )) return true;

      // then eliminate a lot of non delimiters
      if (Char.IsLetterOrDigit( c )) return false;
      if (Token_DecimalSeparator.HasValue && c == Token_DecimalSeparator.Value) return false; // dec sep is part of a token

      // now check what is left
      if (Use_IsWhitespace && Char.IsWhiteSpace( c )) return true;
      if (Use_IsSeparator && Char.IsSeparator( c )) return true;
      if (Use_IsControl && Char.IsControl( c )) return true;
      // lesser used ones
      if (Use_IsPunctuation && Char.IsPunctuation( c )) return true;
      if (Use_IsSymbol && Char.IsSymbol( c )) return true;
      // seem no delimiter
      return false;
    }

    // returns true if it is a chartoken
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private bool IsCharToken_BuiltIn( char c )
    {
      // first check the user ones
      if ((_charToken != null) && _charToken.Contains( c )) return true;

      // then eliminate a lot of non char tokens
      if (Char.IsLetterOrDigit( c )) return false;
      if (Token_DecimalSeparator.HasValue && c == Token_DecimalSeparator.Value) return false; // dec sep is part of a token

      // now check what is left
      if (Use_IsPunctuationToken && Char.IsPunctuation( c )) return true;
      if (Use_IsSymbolToken && Char.IsSymbol( c )) return true;
      // seem no charToken
      return false;
    }


    // fill the buffer from a line of chars,
    private void FillBuffer( string line )
    {
      var token = new StringBuilder( );
      for (int i = 0; i < line.Length; i++) {
        char c = line[i];
        // takes precedence over CharTokens
        if (IsDelimiter_Used( c )) {
          // delimiters first
          if (token.Length > 0) _lineBuffer.Enqueue( token.ToString( ) );
          token.Clear( );
        }

        else if (IsCharToken_Used( c )) {
          // split but add CharToken as well
          if (token.Length > 0) _lineBuffer.Enqueue( token.ToString( ) );
          _lineBuffer.Enqueue( c.ToString( ) );
          token.Clear( );
        }

        else {
          // add to token
          token.Append( c );
        }
      }

      // finally we add the collected token to the buffer 
      if (token.Length > 0) _lineBuffer.Enqueue( token.ToString( ) );
    }

    /// <summary>
    /// cTor: Uses provided functions to handle Delimiter and CharToken detection
    ///        Using this constructor will override all other means for detection
    ///       The reader reads line by line
    ///       i.e. LineBreaks considered by the StreamReader are ALWAYS delimiters
    ///        
    ///        Both Func(char,bool) are mandatory and cannot be null (Exception thrown)
    ///        You may use StreamTokenizer.DefaultFalse to ignore CharToken handling
    /// </summary>
    /// <param name="streamReader">An open StreamReader</param>
    /// <param name="isDelimiter">Token Delimiter function</param>
    /// <param name="isCharToken">Char Token function</param>
    public StreamTokenizer(
        StreamReader streamReader,
        Func<char, bool> isDelimiter,
        Func<char, bool> isCharToken )
    {
      // sanity
      if (streamReader == null) throw new ArgumentNullException( "streamReader cannot be null" );
      if (isDelimiter == null) throw new ArgumentNullException( "isDelimiter cannot be null" );
      if (isCharToken == null) throw new ArgumentNullException( "isCharToken cannot be null" );

      _readerRef = streamReader;
      IsDelimiter_Used = isDelimiter;
      IsCharToken_Used = isCharToken;
      _linenum = 0;
    }

    /// <summary>
    /// cTor: Uses Character Property settings 
    ///        and optional provided char[] arrays to handle Delimiter and CharToken detection
    ///       The reader reads line by line
    ///       i.e. LineBreaks considered by the StreamReader are ALWAYS delimiters
    ///       
    ///       Default delimiters are: Use_IsWhitespace=true and Use_IsSeparator=true 
    /// </summary>
    /// <param name="streamReader">An open StreamReader</param>
    /// <param name="delimiters">Token Delimiters</param>
    /// <param name="charToken">Char Tokens (non alphanumerics)</param>
    public StreamTokenizer(
        StreamReader streamReader,
        char[] delimiters = null,
        char[] charToken = null )
    {
      // sanity
      if (streamReader == null) throw new ArgumentNullException( "streamReader cannot be null" );

      _readerRef = streamReader;
      // use internal functions
      IsDelimiter_Used = IsDelimiter_BuiltIn;
      IsCharToken_Used = IsCharToken_BuiltIn;

      if (delimiters != null) { _delimiters = new HashSet<char>( delimiters ); }
      if (charToken != null) { _charToken = new HashSet<char>( charToken ); }
      _linenum = 0;
    }

    /// <summary>
    /// Returns the current line number within the source stream
    /// </summary>
    public int Linenum { get { return _linenum; } }


    /// <summary>
    /// Returns the next token in the stream, or NULL on EOF.
    /// Tokens are bounded by the chars in "delimiters", or those
    /// in "charToken".  
    /// The difference is that "charToken" chars are also tokens, 
    /// and returned as such, whereas "delimiters" are never returned.
    /// </summary>
    /// <returns>A token or null</returns>
    public string NextToken( )
    {
      string s;

      // return this first
      if (_ungetBuffer.Count > 0) {
        return _ungetBuffer.Dequeue( );
      }

      // scan the buffer content
      while (true) {
        // refill our buffer if needed
        if (_lineBuffer.Count == 0) {
          s = _readerRef.ReadLine( ); // null at EOF, "" for a blank line

          if (s == null) {
            // EOF
            return null;
          }

          _linenum++; // count every line, including blank ones
          if (string.IsNullOrEmpty( s )) {
            continue; // skip blank line, keep reading
          }
          FillBuffer( s );
        }
        else {
          // serve from buffer
          return _lineBuffer.Dequeue( );
        }
      }
    }

    /// <summary>
    /// Return a Token to be be served again
    ///   NOTE: no tokenizing is applied to a returned token !!!
    ///  
    /// </summary>
    /// <param name="token">A token to be served again</param>
    public void Unget( string token )
    {
      // sanity 
      if (string.IsNullOrEmpty( token )) return; // ignore empty ones

      _ungetBuffer.Enqueue( token );
    }

    /// <summary>
    /// Ignore the rest of the line (used to skip comments or so)
    /// also clears the current Unget buffer
    /// </summary>
    public void SkipToEOL( )
    {
      _lineBuffer.Clear( );
      _ungetBuffer.Clear( );
    }


  }
}

