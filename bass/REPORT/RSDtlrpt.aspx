<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.adddr" CodeFile="RSDtlrpt.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    &nbsp;&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        title="Home" href="../default.aspx">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;MIS&nbsp;</font>
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Route
        Reconcilliation Report</font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">

    <script language="javascript">
function cancelme(pageurl)
    {		
		window.location.href=pageurl;	  
	}

function validate()
{
    if (CountCB("ckroutno") == 0 )
    {
        alert("Please select atleast one route no")
        return false;
    }
    else
    {
    return true;
    }
    
}		
    </script>

    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="3">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
    </table>
    <table cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">Run Date<font color="red"><b>*</b></font></span>
            </td>
            <td width="65%">
                <asp:TextBox ID="txtrundate" runat="server" CssClass="fr2"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvrundate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter From date" ControlToValidate="txtrundate"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revsdate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter proper date Ex. 01/02/2005" ControlToValidate="txtrundate"
                    ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">Branch<font color="red"><b>*</b></font></span></td>
            <td width="65%" bgcolor="#eeeeee">
                <asp:DropDownList ID="routebranch" runat="server" CssClass="fr2" DataValueField="branchid"
                    DataTextField="branchname" AutoPostBack="true">
                </asp:DropDownList>
                <asp:RangeValidator ID="RequiredFieldValidator1" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" Type="Integer" MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please select Branch"
                    ControlToValidate="routebranch"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">Route No <font color="red"><b></b></font></span>
            </td>
            <td width="65%">
                <div runat="server" id="Div3" style="overflow: auto; position: static; height: 70px;
                    border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                    width: 530px; border-bottom: black 1px solid; background-color: transparent;">
                    <asp:CheckBoxList ID="ckroutno" runat="server" CssClass="normalTextSmaller" RepeatDirection="Horizontal"
                        RepeatColumns="12" DataValueField="routeid" DataTextField="routeno">
                    </asp:CheckBoxList><input id="countrouter" type="hidden" name="countrouter" runat="server" />
                </div>
                <br />
            </td>
            <td valign="top" width="13%">
                <asp:CheckBox ID="Chkallrno"   runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                    onclick="javascript:SelectAll(this.checked,this.id,'ckroutno');"></asp:CheckBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">Billing Customer</span>
            </td>
            <td valign="middle" width="65%" bgcolor="#eeeeee">
                <div runat="server" id="Div1" style="overflow: auto; position: static; height: 140px;
                    border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                    width: 530px; border-bottom: black 1px solid; background-color: transparent;">
                    <asp:CheckBoxList ID="ckcustomer" runat="server" CssClass="normalTextSmaller" RepeatDirection="Horizontal"
                        RepeatColumns="3" DataValueField="billtocustomerid" AutoPostBack="true" DataTextField="billtocustomer">
                    </asp:CheckBoxList>
                </div>
            </td>
            <td valign="top" width="13%">
                <asp:CheckBox ID="chkallbillcst" AutoPostBack="true"  runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                    onclick="javascript:SelectAll(this.checked,this.id,'ckcustomer');"></asp:CheckBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <br />
                <span class="normalTextSmallerBold">Service Customer</span>
            </td>
            <td valign="middle" width="65%">
                <br />
                <div runat="server" id="Div4" style="overflow: auto; position: static; height: 140px;
                    border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                    width: 530px; border-bottom: black 1px solid; background-color: transparent;">
                    <asp:CheckBoxList ID="Chkservicecust" runat="server" CssClass="normalTextSmaller"
                        RepeatDirection="Horizontal" RepeatColumns="3" DataValueField="customerid" DataTextField="customername">
                    </asp:CheckBoxList>
                </div>
                <br />
            </td>
            <td valign="top" width="13%">
                <br />
                <asp:CheckBox ID="CheckBox2" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                    onclick="javascript:SelectAll(this.checked,this.id,'Chkservicecust');"></asp:CheckBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">Service Group<font color="red"> <b></b></font></span>
            </td>
            <td valign="top" width="65%" bgcolor="#eeeeee">
                <div runat="server" id="Div2" style="overflow: auto; position: static; height: 140px;
                    border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                    width: 530px; border-bottom: black 1px solid; background-color: transparent;">
                    <asp:CheckBoxList ID="chklservicegroup" runat="server" RepeatColumns="3" CssClass="normaltextsmaller"
                        DataTextField="servicegroup" DataValueField="servicegroupid">
                    </asp:CheckBoxList>
                </div>
            </td>
            <td valign="top" width="13%">
                <asp:CheckBox ID="Chkallsvr" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                    onclick="javascript:SelectAll(this.checked,this.id,'chklservicegroup');"></asp:CheckBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">Report Type</span></td>
            <td valign="top">
                <asp:RadioButtonList ID="rdbltype" RepeatDirection="Horizontal" CssClass="normalTextSmallerBold"
                    runat="server">
                    <asp:ListItem Value="0" Selected="True">By Route</asp:ListItem>
                    <asp:ListItem Value="1">By Service Group</asp:ListItem>
                </asp:RadioButtonList></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">Style</span></td>
            <td valign="top" bgcolor="#eeeeee" width="65%">
                <asp:DropDownList ID="ddlstyle" runat="server" CssClass="fr2">
                    <asp:ListItem>PDF</asp:ListItem>
                    <asp:ListItem>HTML</asp:ListItem>
                    <asp:ListItem>EXCEL</asp:ListItem>
                </asp:DropDownList></td>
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
                        <td width="20%">
                        </td>
                        <td width="10%">
                            <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server">
                        </td>
                        <td width="73%" align="left">
                            <input id="btnclose" accesskey="c" type="button" onclick="cancelme('../Default.aspx');"
                                value="Cancel" runat="server" name="btnclose">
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
                <!--#Include virtual="../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
