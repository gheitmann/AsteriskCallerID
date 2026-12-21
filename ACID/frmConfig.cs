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
using Asterisk.NET.Manager;
using Asterisk.NET.FastAGI;

namespace AsteriskCID
{
  public partial class frmConfig : Form
  {
    public frmConfig()
    {
      InitializeComponent();
    }
    private void btnCancel_Click(object sender, EventArgs e)                        // just close, if cancel clicked
    {
      this.Close();
    }
    private void btnOK_Click(object sender, EventArgs e)                            // if OK is clicked
    {
      CallWatch.AMIAddress = txAddress.Text;                                        // we store all values from dialog
      CallWatch.AMIPort = Convert.ToInt32(txPort.Text);                             // into variables
      if (CallWatch.AMIPort == 0)
        CallWatch.AMIPort = 5038;
      CallWatch.AMIUsername = txUsername.Text;
      CallWatch.AMISecret = txSecret.Text;
      CallWatch.Channels = txChannels.Text;
      CallWatch.Extensions = txExtensions.Text;
      CallWatch.MediaStop = chkStop.Checked;
      CallWatch.MediaResume = chkResume.Checked;
      CallWatch.MediaResumeReleased = chkResumeReleased.Checked;
      CallWatch.RemoveLeadingDigit = chkRemove.Checked;
      CallWatch.LeadingDigit = (int)RemoveLeading.Value ;
      CallWatch.debuglevel = (int)dbgLevel.Value;
      CallWatch.timeOut = (int)notTimeout.Value;
      CallWatch.MediaResumeReleased = chkResumeReleased.Checked;

      if (CallWatch.CheckAsteriskConnection())
      {
        AsteriskCID.SaveSettings();                                                 //if (true) - connected to AMI. Save settings.
        Close();
      } else
      {
        MessageBox.Show("Can't connect to Asterisk Manager!\r\n\r\nCheck settings and try again.", "Error!");
      }
    }

    private void frmConfig_Load(object sender, EventArgs e)
    {
      AsteriskCID.LoadSettings();

      txAddress.Text = CallWatch.AMIAddress;
      txPort.Text = CallWatch.AMIPort.ToString();
      txUsername.Text = CallWatch.AMIUsername;
      txSecret.Text = CallWatch.AMISecret;
      txChannels.Text = CallWatch.Channels;
      txExtensions.Text = CallWatch.Extensions;
      chkStop.Checked = CallWatch.MediaStop;
      chkResume.Checked = CallWatch.MediaResume;
      chkResumeReleased.Checked = CallWatch.MediaResumeReleased;
      chkRemove.Checked = CallWatch.RemoveLeadingDigit;
      RemoveLeading.Value  = CallWatch.LeadingDigit;
      dbgLevel.Value = CallWatch.debuglevel;
      notTimeout.Value = CallWatch.timeOut;
    }

    private void chkStop_CheckedChanged(object sender, EventArgs e)
    {
      if (chkStop.Checked)
      {
        chkResume.Enabled = true;
        chkResumeReleased.Enabled = true; 
      } else
      {
        chkResume.Checked = false;
        chkResume.Enabled = false;
        chkResumeReleased.Checked = false;
        chkResumeReleased.Enabled = false; 
      }
    }
    private void chkResume_CheckedChanged(object sender, EventArgs e)
    {
      if (chkResume.Checked)
        chkResumeReleased.Checked = false;
    }

    private void chkResumeReleased_CheckedChanged(object sender, EventArgs e)
    {
      if (chkResumeReleased.Checked)
        chkResume.Checked = false;
    }

    private void chkRemoveCheckedChanged(object sender, EventArgs e)
    {
      if (chkRemove.Checked)
      {
        RemoveLeading.Enabled = true;
      } else
      {
        RemoveLeading.Enabled = false;
      }
    }
    private void txPort_Validating(object sender, System.ComponentModel.CancelEventArgs e)
    {
      int r;
      int.TryParse(txPort.Text, out r);
      if ((r == 0) || (r > 65535))
      {
        MessageBox.Show("Please enter valid port (1-65535). Default port is 5038.");
        e.Cancel = true;
        txPort.Text = String.Empty;
      }
      else e.Cancel = false;
    }

    private void button1_Click_1(object sender, EventArgs e)                        // here we check if connection to Asterisk works
    {
      CallWatch.AMIAddress = txAddress.Text;                                        // if the plugin was not cofigured previously
      CallWatch.AMIPort = Convert.ToInt32(txPort.Text);                             // the CallWatch.xx vars are empty    
      CallWatch.AMIUsername = txUsername.Text;                                      // so we set them here
      CallWatch.AMISecret = txSecret.Text;                                          // using the dialog element.values would fail if 
      if (CallWatch.CheckAsteriskConnection())                                      // CheckAsteriskConnection() is called from the thread 
      {
        MessageBox.Show("Successfuly connected to Asterisk Manager Interface!");    // success
      } else
      {                                                                             // fail
        MessageBox.Show("Can't connect to Asterisk Manager!\r\n\r\nCheck settings and try again.", "Error!");
      }
    }

  }
}
