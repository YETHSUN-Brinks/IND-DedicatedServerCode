<%@ Page Language="VB" AutoEventWireup="false" CodeFile="FrmAddDropBoxCheque.aspx.vb"
    Inherits="Run_RS_FrmAddDropBoxCheque" %>

<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register TagPrefix="Check" TagName="CheckDataEntry" Src="~/UserControls/CheckDataEntry.ascx" %>
<html xmlns="http://www.w3.org/1999/xhtml">

<script language="javascript" type="text/javascript">

    function funcheckpicknopick() {
       
//        var radioButtons1 = document.getElementsByName("RadioButtonList1");
//        if ('<%=ViewState("Pickup")%>' == "NonPickup") {
//            radioButtons1[0].disabled = true;
//            radioButtons1[1].disabled = false;

//        }
//        else if ('<%=ViewState("Pickup")%>' == "Pickup") {
//            radioButtons1[0].disabled = false;
//            radioButtons1[1].disabled = true;


//        }

    }

function Funchangepick()
{
      var radioButtons = document.getElementsByName("RadioButtonList1");
      for (var x = 0; x < radioButtons.length; x ++) 
      {
        
        if (radioButtons[x].checked)
        {
            if (x == 1)
            {
                document.getElementById("Pickup").style.display="none";
                document.getElementById("NoPickup").style.display="";
                break;
            }
            else if (x == 0)
            {
                document.getElementById("Pickup").style.display="";
                document.getElementById("NoPickup").style.display="none";
                break;
            }
        }
    }

}

</script>

<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <ig:webscriptmanager id="WebScriptManager1" runat="server">
    </ig:webscriptmanager>
    <div style="height: 100px">
        <table style="border-style: solid; width: 30%">
            <tr style="height: 40px;">
                <td>
                    <asp:RadioButtonList ID="RadioButtonList1" onclick="Funchangepick()" runat="server"
                        RepeatDirection="Horizontal">
                        <asp:ListItem Text="Pick Up Entry" Enabled="true" Selected="True" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Non Pick Up Entry" Enabled="true" Selected="False" Value="2"></asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>
        </table>
        <br />
        <table>
            <tr>
                <td style="width: 13%">
                    <asp:Label ID="LblDailyrunid" Text="DailyRunAtmId :- " runat="server"></asp:Label>
                </td>
                <td style="width: 12%">
                    <asp:Label ID="LblDailyrunid1" Text="Run Date" runat="server"></asp:Label>
                </td>
                <td style="width: 12%">
                    <asp:Label ID="LblDailyRunDate" Text="Run Date :- " runat="server"></asp:Label>
                </td>
                <td style="width: 12%">
                    <asp:Label ID="LblDailyRunDate1" Text="Bill To Customer" runat="server"></asp:Label>
                </td>
                <td style="width: 13%">
                    <asp:Label ID="LblDailyRunAtmNumber" Text="Atm Number :- " runat="server"></asp:Label>
                </td>
                <td style="width: 10%">
                    <asp:Label ID="LblDailyRunAtmNumber1" Text="Run Date" runat="server"></asp:Label>
                </td>
                <td style="width: 15%">
                    <asp:Label ID="LblBillToCustomerNumber" Text="Bill To Customer :- " runat="server"></asp:Label>
                </td>
                <td style="width: 12%">
                    <asp:Label ID="LblBillToCustomerNumber1" Text="Bill To Customer" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
    </div>
    <div id="Pickup" runat="server" style="display: ">
        <check:checkdataentry id="Chequedata" runat="server" />
    </div>
    <div id="NoPickup" runat="server" style="display: none">
        <table>
            <tr>
                <td>
                    <asp:DropDownList ID="ddlreason" DataTextField="rejectedreason" DataValueField="rejectedreasonid"
                        runat="server" />
                </td>
                <td>
                    <asp:TextBox ID="txtremarks" runat="server" />
                </td>
                <td>
                    <asp:Button Text="save" ID="btnsave" runat="server" />
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
