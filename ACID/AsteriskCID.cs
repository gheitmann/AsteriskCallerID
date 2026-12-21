#region Copyright (C)2007 Sanjin Trošelj - Troky, Gregor Verweyen - GregorV

/* 
 *	Copyright (C)2007 Sanjin Trošelj - Troky, Gregor Verweyen - GregorV
 *	troky2001@yahoo.com, gregor.verweyen@gmx.de
 *
 *  This Program is free software; you can redistribute it and/or modify
 *  it under the terms of the GNU General Public License as published by
 *  the Free Software Foundation; either version 2, or (at your option)
 *  any later version.
 *   
 *  This Program is distributed in the hope that it will be useful,
 *  but WITHOUT ANY WARRANTY; without even the implied warranty of
 *  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
 *  GNU General Public License for more details.
 *   
 *  You should have received a copy of the GNU General Public License
 *  along with GNU Make; see the file COPYING.  If not, write to
 *  the Free Software Foundation, 675 Mass Ave, Cambridge, MA 02139, USA. 
 *  http://www.gnu.org/copyleft/gpl.html
 *
 *
 * Due credit is extended to the Team Media Portal crew for their great work
 * on Media Portal. Elements of this code are lifted from the Media Portal ISDN
 * and YAC Caller ID modules.
 * 
 * This plugin is provided as-is. No warranty is extended or implied. Compatibility
 * with untested systems is end users responsibility.
 * 
 */

#endregion
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using System.Text;
using MediaPortal.Configuration;
using MediaPortal.Dialogs;
using MediaPortal.GUI.Library;
using MediaPortal.Player;
using MediaPortal.Util;

namespace AsteriskCID
{
    [PluginIcons("AsteriskCID.Properties.AsteriskCID.png", "AsteriskCID.Properties.AsteriskCIDDisabled.png")]
  public class AsteriskCID : IPlugin, ISetupForm
  {
    #region Variables/Constants

    // plugin constants
    const string _version = "0.4.0.999";
    const string _author = "Troky/GregorV";
    const string _name = "AsteriskCID";
    const string _description = "Displays Asterisk CallerId";
    public const int _configversion = 2;
    static int _oldversion;
    #endregion

    #region Constructors/Destructors

    public AsteriskCID()
    {
    }

    #endregion

    #region Settings

    public static void LoadSettings()
    {
      Log.Info("AsteriskCID: LoadSettings");

      using (MediaPortal.Profile.Settings xmlreader = new MediaPortal.Profile.Settings(Config.GetFile(Config.Dir.Config, "MediaPortal.xml")))
      {
        _oldversion = xmlreader.GetValueAsInt("AsteriskCID", "Configversion", 0);

        if (_oldversion < 2)                                                        // upgrade/cleanup old configuration if neccessary
        {
          Log.Info("AsteriskCID: Upgrading configuration {0} => 2", _oldversion);
          xmlreader.RemoveEntry("AsteriskCID", "fulldebug");
          xmlreader.RemoveEntry("AsteriskCID", "stopMedia");
          xmlreader.RemoveEntry("AsteriskCID", "resumeMedia");
          xmlreader.RemoveEntry("AsteriskCID", "address");
          xmlreader.RemoveEntry("AsteriskCID", "secret");                           // needed to avoid Exception on base64Decode
          xmlreader.RemoveEntry("AsteriskCID", "port");
          xmlreader.RemoveEntry("AsteriskCID", "username");
          xmlreader.RemoveEntry("AsteriskCID", "channel");
        }

        //Asterisk manager interface settings
        CallWatch.AMIAddress = xmlreader.GetValueAsString("AsteriskCID", "Address", "192.168.0.1");
        CallWatch.AMIPort = xmlreader.GetValueAsInt("AsteriskCID", "Port", 5038);
        CallWatch.AMIUsername = xmlreader.GetValueAsString("AsteriskCID", "UserName", "maint");
        CallWatch.AMISecret = CallWatch.base64Decode(xmlreader.GetValueAsString("AsteriskCID", "Secret", ""));
        // Filter items
        CallWatch.Channels = CallWatch.comma2newline(xmlreader.GetValueAsString("AsteriskCID", "Channels", ""));
        CallWatch.Extensions = CallWatch.comma2newline(xmlreader.GetValueAsString("AsteriskCID", "Extensions", ""));

        // media settings
        CallWatch.MediaStop = xmlreader.GetValueAsBool("AsteriskCID", "MediaStop", true);
        CallWatch.MediaResume = xmlreader.GetValueAsBool("AsteriskCID", "MediaResume", true);
        CallWatch.MediaResumeReleased = xmlreader.GetValueAsBool("AsteriskCID", "MediaResumeReleased", false );
        // misc
        CallWatch.debuglevel = xmlreader.GetValueAsInt("AsteriskCID", "DebugLevel", 0);
        CallWatch.RemoveLeadingDigit = xmlreader.GetValueAsBool("AsteriskCID", "RemoveLeadingDigit", false);
        CallWatch.LeadingDigit = xmlreader.GetValueAsInt("AsteriskCID", "LeadingDigit", 0);
        CallWatch.timeOut = xmlreader.GetValueAsInt("AsteriskCID", "NotifyTimeout", 0);
        CallWatch.ConnectString = xmlreader.GetValueAsString("AsteriskCID", "ConnectString", "");
      }
    }

    public static void SaveSettings()
    {
      Log.Info("AsteriskCID: SaveSettings");

      using (MediaPortal.Profile.Settings xmlwriter = new MediaPortal.Profile.Settings(Config.GetFile(Config.Dir.Config, "MediaPortal.xml")))
      {
        xmlwriter.SetValue("AsteriskCID", "Configversion", _configversion);
        //Asterisk manager interface settings
        xmlwriter.SetValue("AsteriskCID", "Address", CallWatch.AMIAddress);
        xmlwriter.SetValue("AsteriskCID", "Port", CallWatch.AMIPort);
        xmlwriter.SetValue("AsteriskCID", "UserName", CallWatch.AMIUsername);
        xmlwriter.SetValue("AsteriskCID", "Secret", CallWatch.base64Encode(CallWatch.AMISecret));
        // Filter items
        xmlwriter.SetValue("AsteriskCID", "Channels", CallWatch.newline2comma(CallWatch.Channels));
        xmlwriter.SetValue("AsteriskCID", "Extensions", CallWatch.newline2comma(CallWatch.Extensions));
        // media settings
        xmlwriter.SetValueAsBool("AsteriskCID", "MediaStop", CallWatch.MediaStop);
        xmlwriter.SetValueAsBool("AsteriskCID", "MediaResume", CallWatch.MediaResume);
        xmlwriter.SetValueAsBool("AsteriskCID", "MediaResumeReleased", CallWatch.MediaResumeReleased);
        // misc
        xmlwriter.SetValue("AsteriskCID", "DebugLevel", CallWatch.debuglevel);
        xmlwriter.SetValueAsBool("AsteriskCID", "RemoveLeadingDigit", CallWatch.RemoveLeadingDigit);
        xmlwriter.SetValue("AsteriskCID", "LeadingDigit", CallWatch.LeadingDigit);
        xmlwriter.SetValue("AsteriskCID", "NotifyTimeout", CallWatch.timeOut);
      }
    }

    #endregion

    #region IPlugin Interface

    public void Start()
    {
      Log.Info("AsteriskCID: Plugin {0} starting.", _version);
      LoadSettings();
      CallWatch.Start();
    }

    public void Stop()
    {
      lock (this)
      {
        if (CallWatch.ast != null) CallWatch.ast.Logoff();
      }
      Log.Info("AsteriskCID: Plugin {0} stop.", _version);
    }

    #endregion

    #region ISetupForm Interface

    public bool CanEnable()
    {
      return true;
    }

    public string Description()
    {
      return _description;
    }

    public bool DefaultEnabled()
    {
      return false;
    }

    public int GetWindowId()
    {
      return -1;
    }

    public bool GetHome(out string strButtonText, out string strButtonImage, out string strButtonImageFocus, out string strPictureImage)
    {
      strButtonText = null;
      strButtonImage = null;
      strButtonImageFocus = null;
      strPictureImage = null;
      return false;
    }

    public string Author()
    {
      return _author;
    }

    public string PluginName()
    {
      return _name;
    }

    public bool HasSetup()
    {
      return true;
    }

    public void ShowPlugin()
    {
      Form setup = new frmConfig();
      setup.ShowDialog();
    }

    #endregion

  }
}
