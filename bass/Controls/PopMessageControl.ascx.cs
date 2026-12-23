using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;


public partial class Controls_PopMessageControl : System.Web.UI.UserControl
{
    public event PopupMessageHandler OkClicked;
    public event PopupMessageHandler ContentLoading;
    public string PopUpId
    {
        get;
        set;
    }
      

    protected void Page_Load(object sender, EventArgs e)
    {

    }


    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);
        _content.InstantiateIn(ContentContainer);
        this.Controls[0].ID = PopUpId;
    }

    /// <summary>
    /// Registers client script that will execute on the client browser.
    /// This will open up the JQuery modal window
    /// </summary>
    public void Show()
    {
        this.Page.ClientScript.RegisterStartupScript(this.GetType(), "popUpMessage", "showMessageDialog('" + PopUpId + "');", true);
    }

    public void Hide()
    {
        this.Page.ClientScript.RegisterStartupScript(this.GetType(), "popUpMessage", "closeMessageDialog('" + PopUpId + "');", true);
    }

    private ITemplate _content;

    [PersistenceMode(PersistenceMode.InnerProperty),
    TemplateContainer(typeof(TemplateControl)),
    TemplateInstance(TemplateInstance.Single)]
    public ITemplate Content
    {
        get { return this._content; }
        set { this._content = value; }
    }

    public string ImageUrl
    {
        get;
        set;
    }

    private string _title = "Title";
    /// <summary>
    /// The modal pop-up's title
    /// </summary>
    public string Title
    {
        get
        {
            return HttpUtility.HtmlEncode(this._title);
        }
        set { this._title = value; }
    }

    public PopupButtonSet PopupButtonSet
    {
        get;
        set;
    }


    /// <summary>
    /// Renders the modal pop-up's HTML title image
    /// </summary>
    protected string ImageHTML
    {
        get
        {
            if (!string.IsNullOrEmpty(this.ImageUrl))
            {
                Image image = new Image();
                image.ImageUrl = this.ImageUrl;
                image.Width = new Unit(25, UnitType.Pixel);
                image.Height = new Unit(25, UnitType.Pixel);

                TextWriter swriter = new StringWriter();
                HtmlTextWriter hwriter = new HtmlTextWriter(swriter);
                image.RenderControl(hwriter);

                return swriter.ToString();
            }
            else
                return string.Empty;
        }
    }

    private int _height = 260;
    public int Height
    {
        get
        {
            return _height;
        }
        set
        {
            _height = value;
        }

    }

    private int _width = 480;
    public int Width
    {
        get
        {
            return _width;
        }
        set
        {
            _width = value;
        }

    }

    protected void btnDialogCloser_Click(object sender, EventArgs e)
    {
        //Check if an event handle has been attached.
        if (OkClicked != null)
        {
            //invoke the event handler: allowing the page to know that the "OK" button has been clicked
            OkClicked(this, new PopupMessageArgs("", ""));
        }
    }

    protected void btnDialogLoader_Click(object sender, EventArgs e)
    {
        if (ContentLoading != null)
        {
            ContentLoading(this, new PopupMessageArgs("", ""));
        }
    }
}

#region Modal Popup mechanics

public enum PopupButtonSet
{
    Ok = 0,
    Close = 1,
    OkPostback = 2,
    OkPostbackClose = 3
}

public delegate void PopupMessageHandler(object sender, PopupMessageArgs args);

public class PopupMessageArgs : EventArgs
{
    public string Name;
    public string ID;

    public PopupMessageArgs(string name, string id)
    {
        Name = name;
        ID = id;
    }
}

#endregion

