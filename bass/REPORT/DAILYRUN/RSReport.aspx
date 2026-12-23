<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.adddr" CodeFile="RSReport.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    &nbsp;&nbsp;
    <img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial"
        size="1">&nbsp;<a title="Home" href="../../default.aspx">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial"
        size="1">&nbsp;MIS&nbsp;</font>
    <img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial"
        size="1">&nbsp;In and Out Vehicle Register</font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">

    <script language="javascript">
function cancelme(pageurl)
{		
    
	    window.location.href=pageurl;	  
        }

        function validateDate() {
      
  var fromdate = document.getElementById("ctl00_CPH2_txtrundate").value;
  var todate = document.getElementById("ctl00_CPH2_txttorundate").value;
            //alert(fromdate);
            //alert(todate);
  var split_fromdate = fromdate.split("/", 3);
  var split_todate = todate.split("/", 3);
  
  var from_day = split_fromdate[0];
  var from_month = split_fromdate[1];
  var from_year = split_fromdate[2];
  var to_day = split_todate[0];
  var to_month = split_todate[1];
  var to_year = split_todate[2];
  
  
    if ((from_year == to_year))
    {
    	if (parseInt(from_day) <= parseInt(to_day))
        {
            if (Page_ClientValidate() == true) { return true; } else { return false; }
            
        }
        else
        {
            alert('From date should be less than or equal to To Date');
            return false;
        	
        }
      
    }
    else 
    {
        alert('From Date & To Date should be in same month/year');
        return false;
    }
}



    </script>

    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="3">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
    </table>
    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td width="25%" valign="top">
                <span class="normalTextSmallerBold">Zone<font color="red"><b>*</b></font></span></td>
            <td width="62%">
                <asp:CheckBoxList ID="chklZone" runat="server" CssClass="normalTextSmaller" DataValueField="zoneid"
                    DataTextField="zonename" RepeatDirection="Horizontal" RepeatColumns="4" AutoPostBack="true">
                </asp:CheckBoxList>
            </td>
            <td valign="top" width="13%">
                <asp:CheckBox ID="chkallzone" runat="server" AutoPostBack="true" Text="Select All" CssClass="normalTextSmallerBold"
                    onclick="javascript:SelectAll(this.checked,this.id,'chklZone');"></asp:CheckBox></td>
        </tr>
        <tr>
            <td width="25%" valign="top">
                <span class="normalTextSmallerBold">Branch<font color="red"><b>*</b></font></span></td>
            <td width="62%" bgcolor="#eeeeee">
                <asp:CheckBoxList ID="routebranch" runat="server" CssClass="normalTextSmaller" DataValueField="branchid"
                    DataTextField="branchname" RepeatDirection="Horizontal" RepeatColumns="4" AutoPostBack="true">
                </asp:CheckBoxList>
            </td>
            <td valign="top" width="13%" bgcolor="#eeeeee">
                <asp:CheckBox ID="Chkallbranch" runat="server" AutoPostBack="true" Text="Select All" CssClass="normalTextSmallerBold"
                    onclick="javascript:SelectAll(this.checked,this.id,'routebranch');"></asp:CheckBox></td>
        </tr>
         <tr>
            <td width="25%" valign="top">
                <span class="normalTextSmallerBold">Vehicle Type<font color="red"><b>*</b></font></span></td>
            <td width="62%" >
                <asp:CheckBoxList ID="chklVehicleType" runat="server" CssClass="normalTextSmaller"
                    DataValueField="vehicleoptionid" DataTextField="vehicleoption" RepeatDirection="Horizontal"
                    RepeatColumns="3" AutoPostBack="true">
                </asp:CheckBoxList>
            </td>
            <td valign="top" width="13%">
                <asp:CheckBox ID="chkallvehicletype" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                    onclick="javascript:SelectAll(this.checked,this.id,'chklVehicleType');" AutoPostBack="true"></asp:CheckBox></td>
        </tr>
        <tr>
            <td width="25%" valign="top">
                <span class="normalTextSmallerBold">Vehicle<font color="red"><b>*</b></font></span></td>
            <td width="62%" bgcolor="#eeeeee">
                <asp:CheckBoxList ID="chklvehicleno" runat="server" CssClass="normalTextSmaller"
                    DataValueField="branchvehicleid" DataTextField="vehicleno" RepeatDirection="Horizontal"
                    RepeatColumns="6">
                </asp:CheckBoxList>
            </td>
            <td valign="top" width="13%" bgcolor="#eeeeee">
                <asp:CheckBox ID="CheckBox1" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                    onclick="javascript:SelectAll(this.checked,this.id,'chklvehicleno');"></asp:CheckBox></td>
        </tr>
        
        <tr>
            <td width="13%">
                <span class="normalTextSmallerBold">From Date<font color="red"><b>*</b></font></span>
            </td>
            <td width="62%">
                <asp:TextBox ID="txtrundate" runat="server" CssClass="fr2"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvrundate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter From date" ControlToValidate="txtrundate"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revsdate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter proper date Ex. 01/02/2005" ControlToValidate="txtrundate"
                    ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr>
            <td width="13%">
                <span class="normalTextSmallerBold">To Date<font color="red"><b>*</b></font></span>
            </td>
            <td width="62%" bgcolor="#eeeeee">
                <asp:TextBox ID="txttorundate" runat="server" CssClass="fr2"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter To date" ControlToValidate="txttorundate"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter proper date Ex. 01/02/2005" ControlToValidate="txttorundate"
                    ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="20%">
                <span class="normalTextSmallerBold">Style</span></td>
            <td valign="top">
                <asp:DropDownList ID="ddlstyle" runat="server" CssClass="fr2">
                    <asp:ListItem>PDF</asp:ListItem>
                    <asp:ListItem>HTML</asp:ListItem>
                    <asp:ListItem>EXCEL</asp:ListItem>
                </asp:DropDownList></td>
        </tr>

        <tr>
           <td valign="top" align="left" width="20%">
                   <span class="normalTextSmallerBold">Report Type</span>
           </td>
           <td  bgcolor="#eeeeee">
           <asp:RadioButton ID="rdbinout" GroupName="report" class="normalTextSmallerBold" runat="server"  Text="In and Out Vehicle Register" Checked="True"   />
           <asp:RadioButton ID="rdbhired" GroupName="report" class="normalTextSmallerBold" runat="server" Text="Hired Vehicle"   />
           </td>
        </tr>
    </table>
    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td colspan="3">
            </td>
        </tr>
        <tr>
            <td colspan="3">
                <p>
                    &nbsp;</p>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="4">
                <table cellspacing="2" cellpadding="2" width="100%" border="0">
                    <tr align="left">
                        <td width="25%">
                        </td>
                        <td width="10%">
                            <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit"  runat="server"  >
                        </td>
                        <td width="73%" align="left">
                            <input id="btnclose" accesskey="c" type="button" onclick="cancelme('../../default.aspx');"
                                value="Cancel" name="btnclose">
                        </td>
                    </tr>
                    <tr>
                        <td width="25%">
                        </td>
                        <td colspan="2" width="75%" >
                            <asp:Label runat="server" ID="lblerrormessage"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <table>
        <tr>
            <td>
                &nbsp;</td>
            <td class="normalTextSmaller" style="width: 567px">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td style="width: 567px" valign="top" colspan="3">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>are required fields</span>&nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td align="center" width="100%" colspan="4">
                <!--#Include virtual="../../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
