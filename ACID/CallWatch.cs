using System;
using System.Windows.Forms;
using System.Collections;
using System.Collections.Generic;
using System.Drawing.Design;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.IO;
using System.ComponentModel;
using System.Security.Cryptography;
using System.Windows.Forms.Design;
using System.Threading;

using MediaPortal.Configuration;
using MediaPortal.Dialogs;
using MediaPortal.GUI.Library;
using MediaPortal.Player;
using MediaPortal.Util;

using Asterisk.NET.Manager;
using Asterisk.NET.FastAGI;

namespace AsteriskCID
{
  class CallWatch
  {
    #region Class Variables/Constants

    // Asterisk manager interface settings
    public static string AMIAddress;                                                // the asterisk's host address
    public static int    AMIPort;                                                   // AMI port     (specified in asterisk config)
    public static string AMIUsername;                                               // AMI user     (specified in asterisk config)
    public static string AMISecret;                                                 // AMI password (specified in asterisk config)
    public static string Channels = String.Empty;                                   // Asterisk trunk info  
    public static string Extensions = String.Empty;                                 // Asterisk extensions
    // media settings
    public static bool   MediaStop = true;                                          // stop media when an event happend
    public static bool   MediaResume = true;                                        // resume media when notify is closed
    public static bool   MediaResumeReleased = true;                                // resume media when notify is closed
    // misc
    public static int    debuglevel = 0;
    public static int    timeOut = -1;                                              // autoclose the dialog after the timeout expired
    public static bool   RemoveLeadingDigit = false;                                // flag to remove or not the leading digit from CID
    public static int    LeadingDigit = 0;                                          // the leading digit can be set to 0 or 9
    public static string notifyText = String.Empty;                                 // message text

    public static string ConnectString = String.Empty;                              // string for 'Connected' message (not in lang.xml)
    static string        TrunkInfo = String.Empty;                                  // used to filter multiple messages for one call
    static int           CallStatus = 0;
    public static        AsteriskManager ast=null;                                  // Asterisk.NET interface
    public static        GUIDialogNotify dialogNotify;                              // Handle to the caller ID notification 
    static object        tmpdlg = null;    
    static bool          IsShown = false;                                           // is set true while message box is open
   
    #endregion

    #region  Threads

    [STAThread]
    public static void Start()                                                      // start thread watching for Asterisk events
    {
      if (debuglevel >= 1)
        Log.Info("AsteriskCID: Starting CallWatchThread...");                       // debuglevel 2 log
                                                                                    // get handle for message window
      dialogNotify = (GUIDialogNotify)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_NOTIFY);
      Thread workerThread = new Thread(new ThreadStart(CallWatchThread));
      workerThread.Start();
    }

    static void CallWatchThread()
    {
      ast = new AsteriskManager(AMIAddress,AMIPort,AMIUsername,AMISecret);          // AMI connection
      ast.Dial += new DialEventHandler(OnDial);                                     // event handlers for dial, hangup, establish 
      ast.Hangup += new HangupEventHandler(OnHangup);
      ast.Link += new LinkEventHandler(OnLink);
      
      try
      {
        if (debuglevel >= 2)                      
          Log.Info("AsteriskCID: Asterisk login...");                               // debuglevel 2 log
        ast.Login();                                                                // try login
      }
      catch 
      {
        if (debuglevel >= 2)
          Log.Info("AsteriskCID: Asterisk login failed!");                          // debuglevel 2 log
        ast.Logoff();                                                               // do we need to logoff here ?
        return;                                              
      }
    }

    static void ShowMessageThread()
    {
      if (g_Player.Playing && !g_Player.Paused && MediaStop)                        // if media is playing & not paused & Stop flag = true
      {
        if (debuglevel >= 2)                                                        // debuglevel 2 log
          Log.Info("AsteriskCID: Pause playback");
        MediaPortal.Player.g_Player.Pause();                                        // pause playing media
      }
      CallWatch.IsShown = true;                                                     // set show flag

      dialogNotify.DoModal(GUIWindowManager.ActiveWindow);                          // show Notify Window
                                                                                    // funktion stops here, until Window is closed
      CallWatch.CallStatus = 0;                                                     // set callstatus to 'no call'
      CallWatch.TrunkInfo = string.Empty;                                           // clear trunk info from last call
      CallWatch.IsShown = false;                                                    // clear show flag
      if (dialogNotify.IsVisible)                                                   // by timeout or OK click or closeWindow called
      {
        if (debuglevel >= 2)
          Log.Info("AsteriskCID: Message is closed");                               // debuglevel 2 log
        if ((g_Player.Paused) && (MediaResume | MediaResumeReleased))               // if media is paused & one of the flags is set
        {
          if (debuglevel >= 2)
            Log.Info("AsteriskCID: Resume playback");                               // debuglevel 2 log 
          MediaPortal.Player.g_Player.Pause();                                      // continue play media
        }
      }
    }

    #endregion

    #region Event and Notify handlers
    
    static void OnDial(object sender, Asterisk.NET.Manager.Event.DialEvent e)       // this event can be fired multiple times for a call 
    {
      if (debuglevel >= 2)
        Log.Info("AsteriskCID: OnDial() event");                                    // debuglevel 2 log
      if (CallWatch.CheckFilter(e.Src, Channels, Extensions, 1))                    // check if event should be ignored
      {
        CallWatch.ShowMessage(e.CallerIdName, e.CallerId);                          // show message incoming call
      }
    }

    static void OnHangup(object sender, Asterisk.NET.Manager.Event.HangupEvent e)   // for each dial event we will receive a hangup
    {
    if (debuglevel >= 2)
      Log.Info("AsteriskCID: OnHangup() event");                                    // debuglevel 2 log
    if (CallWatch.CheckFilter(e.Channel, Channels, Extensions, 0))                  // check if event should be ignored
      {
        CallWatch.ClearMessage();                                                   // delete message box
      }
    }

    static void OnLink(object sender, Asterisk.NET.Manager.Event.LinkEvent e)       // this should occur only once
    {
      if (ConnectString == String.Empty)                                            // if no connect string configured (MediaPortal.xml)
      {
        notifyText = notifyText + "\n" + GUILocalizeStrings.Get(909);               // 909="Connecting..." (from strings_[country].xml
      }
      else
      {
        notifyText = notifyText + "\n" + ConnectString;                             // else your personal connect string
      }
      if (debuglevel >= 2)
        Log.Info("AsteriskCID: OnLink() event");                                    // debuglevel 2 log
      if (CallWatch.CheckFilter(e.Channel1, Channels, Extensions, 2))               // check if event should be ignored
      {
        if (CallWatch.IsShown)                                                      // it only changes the message if it is currently shown
        {
          dialogNotify.SetText(notifyText + " " + e.CallerId2);                     // change notification text (extension that answered)
          if (!CallWatch.MediaResumeReleased)                                       // wait for hangup before closing & media resume
          {                                                                         // otherwise, if flag not set
            Thread.Sleep(3000);                                                     // close message box after 3 seconds
            CallWatch.ClearMessage();                                               //  
          }
        }
      }
    }

    #endregion

    #region Message functions

    private static void ShowMessage(string CIDname, string CID)                     // pop up the message box
    {
      string notifyHeading = GUILocalizeStrings.Get(1023);                          // 1023="Incoming call" (from strings_[country].xml
      string notifyImage = GetCallerImage(CIDname);                                 // image (CIDname.jpg from \MediaPortal\thumbs\yac)
      if (IsShown)                                                                  // only do something if dialog is not open
        return;
                                                                                    // if RemoveDigit is true and the first digit is
                                                                                    // equal to the configured digit
      if ((RemoveLeadingDigit) && (string.Compare(Convert.ToString(LeadingDigit),0,CID,0,1) == 0))
         CID = CID.Substring (1);                                                   // remove frist char from CID

      if (dialogNotify != null)                                                     // if we have a valid window handle
      {
        if ((!string.IsNullOrEmpty(CIDname)) && (CIDname.ToLower() != "<unknown>")) // if there is a real caller name (from asterisk phonebook)
        {
          if (string.Compare("NA", 0, CIDname, 0, 2) == 0)                          // this is needed if Asterisk delivers "NA phonenumber"
            notifyText = CIDname + "\n";                                            // for calls where the name cannot be found - show name only
          else
            notifyText = CIDname + "\n" + CID;                                      // show name and CID
        } else
        {
          notifyText = CID + "\n";                                                  // otherwise only the CID  
        }
        if (debuglevel >= 3)
          Log.Info("AsteriskCID: Notfiy Image=" + notifyImage);                     // debuglevel 3 log (show path for requested image)

        dialogNotify.SetHeading(notifyHeading);                                     // set message box properties
        dialogNotify.SetText(notifyText);
        dialogNotify.SetImage(notifyImage);
        dialogNotify.TimeOut = timeOut;
                                                                                    // check Mediaportal window is active
        GUIWindow m_pParentWindow = GUIWindowManager.GetWindow(GUIWindowManager.ActiveWindow);
        if (null == m_pParentWindow)
        {
          if (debuglevel >= 3)
            Log.Info("AsteriskCID: m_pParentWIndow is null!");                      // debuglevel 3 log error
          return;
        }
        if (debuglevel >= 2)
          Log.Info("AsteriskCID: ShowMessage(" + CIDname + ", " + CID + ")");       // debuglevel 2 log, message details

        tmpdlg = dialogNotify;
        Thread showDialogThread = new Thread(new ThreadStart(ShowMessageThread));   //
        showDialogThread.Start();                                                   // pop up message box
      }
    }
    
    private static void ClearMessage()                                              // close message box
    {
      if (debuglevel >= 3)
        Log.Info("AsteriskCID: ClearMessage()");                                    // debuglevel 3
                                                                                    //
    MediaPortal.GUI.Library.Action closeTheWindow = new MediaPortal.GUI.Library.Action(MediaPortal.GUI.Library.Action.ActionType.ACTION_CLOSE_DIALOG, 0, 0);
    dialogNotify.OnAction(closeTheWindow);                                          // close box, this causes
    }                                                                               // ShowMessageThread()beeing called
                                                                                    
    #endregion
        
    #region Helper functions

    public static bool CheckAsteriskConnection()                                    // can we establish connection to Asterisk ?
    {
      bool b = false;
      ast = new AsteriskManager(AMIAddress, AMIPort, AMIUsername, AMISecret);       // connection object
      try
      {
        ast.Login();                                                                // try Asterisk AMI login  
        b = true;
      } catch
      {
        b = false;
      }
      ast.Logoff();                                                                 // logoff & return success/fail
      return b;
    }
    // here we check if we need to do something
    private static bool CheckFilter(string str, string strChan, string strExts, int NewCallStatus)
    {
      if (CallStatus == NewCallStatus)                                              // if Callstatus did not change, skip event. 
      {
        if (debuglevel >= 2)
          Log.Info("AsteriskCID: skip event, CallStatus = " + CallStatus);          // debuglevel 2 log
        return false;
      }
      if ((CallStatus == 0) && (NewCallStatus != 1))                                // if status is 0 and new status is not "dialed" 
      {                                                                             // ignore further events for that call
        if (debuglevel >= 2)
          Log.Info("AsteriskCID: skip event, Message box is not open");             // debuglevel 2 log
        return false;
      }
      string[] Efilters = Regex.Split(strExts, Environment.NewLine);                // load all extensions into the Efiters list
      if ((Efilters.GetUpperBound(0) == 0) && (debuglevel >= 3))                    // if no extensions, debuglevel 3 log
        Log.Info("AsteriskCID: no Extension configured " + str + " OK");
      foreach (string Efilter in Efilters)                                          // search through the list
      {
        Regex r = new Regex(Efilter);                                               // check extension, if a list item matches
        if (r.IsMatch(str))                                                         // then we need to do nothing
        {
          if (debuglevel >= 3)
          {
            Log.Info("AsteriskCID: skip event, Extension(" + Efilter + ") found:" + str); // debuglevel 3 log
            return false;                                                           // return false
          }
        }
      }

      if (string.IsNullOrEmpty(TrunkInfo))                                          // we store the trunk info for a new call
    	  TrunkInfo = str;
      if (TrunkInfo != str)                                                         // return false if different trunk info for same call 
      {
        if (debuglevel >= 3)
          Log.Info("AsteriskCID: skip event, different Trunk(" + str + ")");        // debuglevel 3 log
        return false;                                                               // return false
      }

      string[] Cfilters = Regex.Split(strChan, Environment.NewLine);                // load all trunks into the Cfiters list
      if (Cfilters.GetUpperBound(0) == 0)                                           // if no trunks configured
      {
        if (debuglevel >= 3)
           Log.Info("AsteriskCID: no Trunks/Channels configured " + str + " OK");
        CallStatus = NewCallStatus;                                                 // update CallStatus 
        return true;                                                                // no filter check required, return success
      }
      foreach (string Cfilter in Cfilters)                                          // search through the list 
      {
        Regex r = new Regex(Cfilter);
        if (r.IsMatch(str))                                                         // check trunk, if a list item matches
        {
          if (debuglevel >= 2)
            Log.Info("AsteriskCID: Filter (" + Cfilter + ") MATCH: " + str);        // debuglevel 2 log
          CallStatus = NewCallStatus;                                               // update CallStatus 
          return true;                                                              // trunk found, return success
        }
        else
        {
          if (debuglevel >= 3)                                                      // debuglevel 3 log
            Log.Info("AsteriskCID: Filter (" + Cfilter + ") noMatch:" + str);
        }
      }                                                                             // trunk not found, return false
      if (debuglevel >= 2)
        Log.Info("AsteriskCID: skip event, Trunk (" + str + ") not found");
      return false;
    }

    private static string GetCallerImage(string name)                               // get image (CIDname.jpg from \MediaPortal\thumbs\yac)
    {
      if (string.Compare("NA", 0, name, 0, 2) == 0)                                 // this is for a specific Asterisk setup. If the
       	name = "NA";                                                                // caller name is not in the phonebook and also cannot
                                                                                    // be retrieved from the web, then the name is set to
                                                                                    // "NA phonenumber", so we look for an image NA.jpg
      	
      if ((name == "<unknown>") || (name == "XXX"))                                 // for standard configuration and if anomymous calls 
        name = "unknown";                                                           // set the name to "XXX" we look for image unknown.jpg
      string strImage = Path.Combine(Config.GetFolder(Config.Dir.Thumbs), "yac", name + ".jpg");   // get image path
      if (File.Exists(strImage))                                                    // if the image file exists  
        return strImage;                                                            // return the image path  
      else
        return string.Empty;                                                        // otherwise an empty string
    }
    

    public static string base64Encode(string data)
    {
      try
      {
        byte[] encData_byte = new byte[data.Length];
        encData_byte = System.Text.Encoding.UTF8.GetBytes(data);
        string encodedData = Convert.ToBase64String(encData_byte);
        return encodedData;
      }
      catch (Exception e)
      {
        throw new Exception("Error in base64Encode" + e.Message);
      }
    }

    public static string base64Decode(string data)
    {
      try
      {
        System.Text.UTF8Encoding encoder = new System.Text.UTF8Encoding();
        System.Text.Decoder utf8Decode = encoder.GetDecoder();

        byte[] todecode_byte = Convert.FromBase64String(data);
        int charCount = utf8Decode.GetCharCount(todecode_byte, 0, todecode_byte.Length);
        char[] decoded_char = new char[charCount];
        utf8Decode.GetChars(todecode_byte, 0, todecode_byte.Length, decoded_char, 0);
        string result = new String(decoded_char);
        return result;
      }
      catch (Exception e)
      {
        throw new Exception("Error in base64Decode" + e.Message);
      }
    }

    public static string newline2comma(string data)
    {
      bool first_item = true;
      string result = string.Empty ;
      string[] items = Regex.Split(data, Environment.NewLine);
      foreach (string item in items) 
      {
        if (first_item)
        {
          result = item;
          first_item = false;
        }
        else
          result = result + ", " + item;
      }
      return result;
    }

    public static string comma2newline(string data)
    {
      bool first_item = true;
      string result = string.Empty;
      string[] items = Regex.Split(data, ", ");
      foreach (string item in items)
      {
        if (first_item)
        {
          result = item;
          first_item = false;
        }
        else
          result = result + Environment.NewLine + item;
      }
      return result;
    }

    #endregion

  }
}
