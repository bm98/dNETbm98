using System;
using System.Threading;
using System.Windows.Forms;

namespace dNetBm98.Win
{
  /// <summary>
  /// Handles Events in WinForms and invokes a delegate if required
  /// </summary>
  public class WinFormInvoker
  {

    private readonly Control _cctrl = null;
    private readonly SynchronizationContext _syncContext = null;

    /// <summary>
    /// cTor: derives Context from caller
    /// </summary>
    public WinFormInvoker( )
    {
      _syncContext = SynchronizationContext.Current;
    }

    /// <summary>
    /// cTor: derives Context from the Control
    /// </summary>
    /// <param name="cctrl">The Control to handle</param>
    public WinFormInvoker( Control cctrl )
    {
      _cctrl = cctrl;
    }

    /// <summary>
    /// Handle Events on behalf of the Form
    /// </summary>
    /// <param name="method">An parameterless method to execute</param>
    public void HandleEvent( Action method )
    {
      if (_syncContext != null) {
        // used with SynchContext
        if (_syncContext != null && SynchronizationContext.Current != _syncContext) {
          _syncContext.Post( _ => method( ), null );
        }
        else {
          method( );
        }
      }

      else if (_cctrl != null) {
        // used with a Control
        if (_cctrl.InvokeRequired) {
          _cctrl.Invoke( (MethodInvoker)delegate { method( ); } );
        }
        else {
          method( );
        }
      }

      else {
        // no context to use
        return;
      }
    }

  }
}
