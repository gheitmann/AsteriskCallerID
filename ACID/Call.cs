using System;
using System.Collections.Generic;
using System.Text;

namespace AsteriskCID
{
  public class Call
  {
    string _callid;
    string _callid2;
    string _callidname;
    string _uniqueID;

    public Call()
    {
      this._callid = string.Empty;
      this._callid2 = string.Empty;
      this._callidname = string.Empty;
      this._uniqueID = string.Empty;
    }
    public string ID
    {
      get
      {
        return _uniqueID;
      }
      set
      {
        _uniqueID = value;
      }
    }

    public string CID
    {
      get
      {
        return _callid;
      }
      set
      {
        _callid = value;
      }
    }

    public string CID2
    {
      get
      {
        return _callid2;
      }
      set
      {
        _callid2 = value;
      }
    }

    public string Name
    {
      get
      {
        return _callidname;
      }
      set
      {
        _callidname = value;
      }
    }
  }
}
