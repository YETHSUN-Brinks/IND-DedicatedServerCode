<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.configSet" CodeFile="configSet.aspx.vb" %>
<%@ Register TagPrefix="BA" TagName="approveatm" Src="~/UserControls/approvalstatus.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" Src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" Src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" Src="~/UserControls/AccessType.ascx" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd"><html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <link id="LINK1" href="../../../Css/Styles.css" type="text/css" runat="server" rel="stylesheet"/>    
    <script language="javascript" type="text/javascript" src="../../../Js/global.js" ></script>
</head>
<body topmargin="0" leftmargin="0" id="mybody" runat="server">
    <!-- #Include  virtual="/admin/includes/menu.inc" -->
    <form id="form1" runat="server">
    <table cellspacing="0" cellpadding="0" width="100%" bgcolor="#ffffff" border="0">
        <tr>
            <td width="100%" colspan="2" align="left" valign="middle" background="../../../Images/top1bg.gif"
                height="58">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td>
                            <asp:Image runat="server" ID="imglogo" ImageUrl="../../../Images/logo.gif" Height="58" Width="80" />
                        </td>
                        <td width="100%">
                            <table cellspacing="0" cellpadding="0" border="0" width="100%">
                                <tr>
                                    <td width="100%" align="center">
                                        <asp:Label ID="lblprjname" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="100%" valign="bottom">
                                        <table cellspacing="2" cellpadding="1" border="0" width="100%">
                                            <tr>
                                                <td width="70%">
                                                    &nbsp;
                                                </td>
                                                <td>
                                                    <a href="#" runat="server" id="athelp" title="Help">Help</a>
                                                </td>
                                                <td>
                                                    <a href="#" title="Contact" runat="server" id="atcontact">Contact</a>
                                                </td>
                                                <td>
                                                    <a href="../../../logout.aspx" title="Sign out" runat="server" id="atso">Sign Out</a>
                                                </td>
                                                <td class="li">
                                                    <b>Login:<asp:Label runat="server" ID="lblusername"></asp:Label>
                                                    </b>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        
        <tr>
            <td width="100%" colspan="2" height="1" bgcolor="#8caee1" valign="top">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td colspan="2" valign="top" width="30%">
                            &nbsp;&nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font
                                face="arial" size="1">&nbsp;<a title="Home" href="../../../default.aspx">Home</a></font>&nbsp;<img
                                    alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial"
                                        size="1">&nbsp;General&nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif"
                                            border="0"><font face="arial" size="1">&nbsp; Configuration Setting </font>
                            </font>
                        </td>
                        <td width="50%">
                            <BA:approveatm ID="approveatm1" Visible="True" runat="server" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>        
        <tr>
            <td valign="top" width="20%" bgcolor="#eeeeee">
                <!--#Include Virtual="../../../Includes/left.inc"-->
            </td>
            <td bgcolor="#ffffff" width="80%" valign="top">
                <table cellpadding="0" cellspacing="0" border="0" width="100%">
                    <tr>
                        <td align="center">
                            <div>
                                <asp:ScriptManager runat="server" ID="sm1">
                                </asp:ScriptManager>
                                <asp:UpdatePanel runat="server" ID="up1">
                                    <ContentTemplate>
                                        <table align="left" class="tan-border" border="0">
                                            <tr>
                                                <td class="tableHeaderText" width="100%" align="left" bgcolor="#117fc0">
                                                    <asp:Label ID="Label1" Text="You are Modifying Configuration File" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="top" align="left">
                                                    <ajaxToolkit:TabContainer runat="server" ScrollBars="Auto" Width="790px" Height="360px"
                                                        ID="TabContainer1">
                                                        <ajaxToolkit:TabPanel runat="server" ID="TPatm" EnableTheming="true">
                                                            <HeaderTemplate>
                                                                ATM</HeaderTemplate>
                                                            <ContentTemplate>
                                                                <table cellspacing="1" cellpadding="1" width="100%" border="0">
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">Active Atm staus ID<font color="red"> <b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:DropDownList ID="ddlactiveatm" runat="server" DataTextField="statusname" DataValueField="statusid"
                                                                                CssClass="fr2">
                                                                            </asp:DropDownList>
                                                                            <asp:RangeValidator ID="rvstatusid" Type="Integer" CssClass="normalTextSmaller" ErrorMessage="Please Select ID"
                                                                                ControlToValidate="ddlactiveatm" MaximumValue="9999999" MinimumValue="1" runat="server"> </asp:RangeValidator>
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btnactive" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">TakenOver Atm Status ID<font color="red"> <b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:DropDownList ID="ddlTakenOver" runat="server" DataTextField="statusname" DataValueField="statusid"
                                                                                CssClass="fr2">
                                                                            </asp:DropDownList>
                                                                            <asp:RangeValidator ID="atusid1" Type="Integer" CssClass="normalTextSmaller" ErrorMessage="Please Select ID"
                                                                                ControlToValidate="ddlTakenOver" MaximumValue="9999999" MinimumValue="1" runat="server"> </asp:RangeValidator>&nbsp;
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btntaken" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">HandedOver Atm Status ID<font color="red"> <b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:DropDownList ID="ddlHandedOver" runat="server" DataTextField="statusname" DataValueField="statusid"
                                                                                CssClass="fr2">
                                                                            </asp:DropDownList>
                                                                            <asp:RangeValidator ID="rvstatusid2" Type="Integer" CssClass="normalTextSmaller"
                                                                                ErrorMessage="Please Select ID" ControlToValidate="ddlHandedOver" MaximumValue="9999999"
                                                                                MinimumValue="1" runat="server"> </asp:RangeValidator>&nbsp;
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btnhand" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">Transfer Atm Status ID<font color="red"> <b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:DropDownList ID="ddlTransfer" runat="server" DataTextField="statusname" DataValueField="statusid"
                                                                                CssClass="fr2">
                                                                            </asp:DropDownList>
                                                                            <asp:RangeValidator ID="rvstatusid3" Type="Integer" CssClass="normalTextSmaller"
                                                                                ErrorMessage="Please Select ID" ControlToValidate="ddlTransfer" MaximumValue="9999999"
                                                                                MinimumValue="1" runat="server"> </asp:RangeValidator>&nbsp;
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btntransfer" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">OnHold Atm Status ID<font color="red"> <b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:DropDownList ID="ddlOnHold" runat="server" DataTextField="statusname" DataValueField="statusid"
                                                                                CssClass="fr2">
                                                                            </asp:DropDownList>
                                                                            <asp:RangeValidator ID="rvstatusid4" Type="Integer" CssClass="normalTextSmaller"
                                                                                ErrorMessage="Please Select ID" ControlToValidate="ddlOnHold" MaximumValue="9999999"
                                                                                MinimumValue="1" runat="server"> </asp:RangeValidator>&nbsp;
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btnhold" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">Resume Atm Status ID<font color="red"> <b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:DropDownList ID="ddlResume" runat="server" DataTextField="statusname" DataValueField="statusid"
                                                                                CssClass="fr2">
                                                                            </asp:DropDownList>
                                                                            <asp:RangeValidator ID="rvstatusid5" Type="Integer" CssClass="normalTextSmaller"
                                                                                ErrorMessage="Please Select ID" ControlToValidate="ddlResume" MaximumValue="9999999"
                                                                                MinimumValue="1" runat="server"> </asp:RangeValidator>&nbsp;
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btnresume" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">Rejected Atm Status ID<font color="red"> <b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:DropDownList ID="ddlrejected" runat="server" DataTextField="statusname" DataValueField="statusid"
                                                                                CssClass="fr2">
                                                                            </asp:DropDownList>
                                                                            <asp:RangeValidator ID="rvstatusid6" Type="Integer" CssClass="normalTextSmaller"
                                                                                ErrorMessage="Please Select ID" ControlToValidate="ddlrejected" MaximumValue="9999999"
                                                                                MinimumValue="1" runat="server"> </asp:RangeValidator>&nbsp;
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btnreject" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </ContentTemplate>
                                                        </ajaxToolkit:TabPanel>
                                                        <ajaxToolkit:TabPanel runat="server" ID="TPemp">
                                                            <HeaderTemplate>
                                                                Employee</HeaderTemplate>
                                                            <ContentTemplate>
                                                                <table cellspacing="1" cellpadding="1" width="100%" border="0">
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">Active Employee ID <font color="red"><b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:DropDownList ID="ddlempactive" runat="server" DataTextField="statusname" DataValueField="statusid"
                                                                                CssClass="fr2">
                                                                            </asp:DropDownList>
                                                                            <asp:RangeValidator ID="tusid1" Type="Integer" CssClass="normalTextSmaller" ErrorMessage="Please Select ID"
                                                                                ControlToValidate="ddlempactive" MaximumValue="9999999" MinimumValue="1" runat="server"> </asp:RangeValidator>&nbsp;
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btnemployee" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">ATM Officer ID <font color="red"><b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:DropDownList ID="ddlatmoff" runat="server" DataTextField="employeetype" DataValueField="employeetypeid"
                                                                                CssClass="fr2">
                                                                            </asp:DropDownList>
                                                                            <asp:RangeValidator ID="atusid2" Type="Integer" CssClass="normalTextSmaller" ErrorMessage="Please Select ID"
                                                                                ControlToValidate="ddlatmoff" MaximumValue="9999999" MinimumValue="1" runat="server"> </asp:RangeValidator>&nbsp;
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btnatm" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">Gun Man ID<font color="red"><b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:DropDownList ID="ddlgunman" runat="server" DataTextField="employeetype" DataValueField="employeetypeid"
                                                                                CssClass="fr2">
                                                                            </asp:DropDownList>
                                                                            <asp:RangeValidator ID="atusid4" Type="Integer" CssClass="normalTextSmaller" ErrorMessage="Please Select ID"
                                                                                ControlToValidate="ddlgunman" MaximumValue="9999999" MinimumValue="1" runat="server"> </asp:RangeValidator>&nbsp;
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btngunman" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">Loader ID<font color="red"><b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:DropDownList ID="ddlloader" runat="server" DataTextField="employeetype" DataValueField="employeetypeid"
                                                                                CssClass="fr2">
                                                                            </asp:DropDownList>
                                                                            <asp:RangeValidator ID="atusid6" Type="Integer" CssClass="normalTextSmaller" ErrorMessage="Please Select ID"
                                                                                ControlToValidate="ddlloader" MaximumValue="9999999" MinimumValue="1" runat="server"> </asp:RangeValidator>&nbsp;
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btnloader" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">Driver ID<font color="red"><b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:DropDownList ID="ddldriver" runat="server" DataTextField="employeetype" DataValueField="employeetypeid"
                                                                                CssClass="fr2">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btndriver" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </ContentTemplate>
                                                        </ajaxToolkit:TabPanel>
                                                        <ajaxToolkit:TabPanel runat="server" ID="tppanel">
                                                            <HeaderTemplate>
                                                                SNG Lock</HeaderTemplate>
                                                            <ContentTemplate>
                                                                <table cellspacing="1" cellpadding="1" width="100%" border="0">
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">SNG Time Out <font color="red"><b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:TextBox ID="txtsng" runat="server" CssClass="fr7"></asp:TextBox>
                                                                            <asp:RequiredFieldValidator ID="Requiredfieldvalidator1" runat="server" Display="Dynamic"
                                                                                ErrorMessage="Please enter status id" ControlToValidate="txtsng" CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btnsng" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">SNG HRS Limit<font color="red"><b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:TextBox ID="txthrs" runat="server" CssClass="fr7"></asp:TextBox>
                                                                            <asp:RequiredFieldValidator ID="Requiredfieldvalidator2" runat="server" Display="Dynamic"
                                                                                ErrorMessage="Please enter status id" ControlToValidate="txthrs" CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
                                                                            &nbsp;
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btnhrs" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">SNG Delay <font color="red"><b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:TextBox ID="txtdelay" runat="server" CssClass="fr7"></asp:TextBox>
                                                                            <asp:RequiredFieldValidator ID="Requiredfieldvalidator3" runat="server" Display="Dynamic"
                                                                                ErrorMessage="Please enter status id" ControlToValidate="txtdelay" CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
                                                                            &nbsp;
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btndelay" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">SNG Server Folder <font color="red"><b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:TextBox ID="txtcsng" runat="server" CssClass="fr7"></asp:TextBox>
                                                                            <asp:RequiredFieldValidator ID="Requiredfieldvalidator4" runat="server" Display="Dynamic"
                                                                                ErrorMessage="Please enter status id" ControlToValidate="txtcsng" CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
                                                                            &nbsp;
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btncsng" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">SNG Temp Folder <font color="red"><b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:TextBox ID="txttsng" runat="server" CssClass="fr7"></asp:TextBox>
                                                                            <asp:RequiredFieldValidator ID="Requiredfieldvalidator5" runat="server" Display="Dynamic"
                                                                                ErrorMessage="Please enter status id" ControlToValidate="txttsng" CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
                                                                            &nbsp;
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btntsng" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </ContentTemplate>
                                                        </ajaxToolkit:TabPanel>
                                                        <ajaxToolkit:TabPanel runat="server" ID="tpgeneral">
                                                            <HeaderTemplate>
                                                                Cencon Lock</HeaderTemplate>
                                                            <ContentTemplate>
                                                                <table cellspacing="1" cellpadding="1" width="100%" border="0">
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">Cencon Time Out <font color="red"><b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:TextBox ID="txtout" runat="server" CssClass="fr7"></asp:TextBox>
                                                                            <asp:RequiredFieldValidator ID="Requiredfieldvalidator7" runat="server" Display="Dynamic"
                                                                                ErrorMessage="Please enter status id" ControlToValidate="txtout" CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
                                                                            &nbsp;
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btnout" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">Cencon Hour Limit <font color="red"><b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:TextBox ID="txtlimit" runat="server" CssClass="fr7"></asp:TextBox>
                                                                            <asp:RequiredFieldValidator ID="Requiredfieldvalidator8" runat="server" Display="Dynamic"
                                                                                ErrorMessage="Please enter status id" ControlToValidate="txtlimit" CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
                                                                            &nbsp;
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btnlimit" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">Cencon Delay <font color="red"><b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:TextBox ID="txtcdelay" runat="server" CssClass="fr7"></asp:TextBox>
                                                                            <asp:RequiredFieldValidator ID="Requiredfieldvalidator9" runat="server" Display="Dynamic"
                                                                                ErrorMessage="Please enter status id" ControlToValidate="txtcdelay" CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
                                                                            &nbsp;
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btncdelay" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">Cencon Server Folder <font color="red"><b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:TextBox ID="txtsfolder" runat="server" CssClass="fr7"></asp:TextBox>
                                                                            <asp:RequiredFieldValidator ID="Requiredfieldvalidator10" runat="server" Display="Dynamic"
                                                                                ErrorMessage="Please enter status id" ControlToValidate="txtsfolder" CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
                                                                            &nbsp;
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btnsfolder" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">Cencon Temp Folder <font color="red"><b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:TextBox ID="txttfolder" runat="server" CssClass="fr7"></asp:TextBox>
                                                                            <asp:RequiredFieldValidator ID="Requiredfieldvalidator12" runat="server" Display="Dynamic"
                                                                                ErrorMessage="Please enter status id" ControlToValidate="txttfolder" CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
                                                                            &nbsp;
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btntfolder" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                </table>
                                                            </ContentTemplate>
                                                        </ajaxToolkit:TabPanel>
                                                        <ajaxToolkit:TabPanel runat="server" ID="TabPanel1">
                                                            <HeaderTemplate>
                                                                Run</HeaderTemplate>
                                                            <ContentTemplate>
                                                                <table cellspacing="1" cellpadding="1" width="100%" border="0">
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">Default ServiceID in Master Run <font color="red">
                                                                                <b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:DropDownList ID="ddlmrserviceid" runat="server" DataTextField="servicetype"
                                                                                DataValueField="servicetypeid" CssClass="fr2">
                                                                            </asp:DropDownList>
                                                                            <asp:RangeValidator ID="atusyid67" Type="Integer" CssClass="normalTextSmaller" ErrorMessage="Please Select ID"
                                                                                ControlToValidate="ddlmrserviceid" MaximumValue="9999999" MinimumValue="1" runat="server"> </asp:RangeValidator>&nbsp;
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btnservice" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </ContentTemplate>
                                                        </ajaxToolkit:TabPanel>
                                                        <ajaxToolkit:TabPanel runat="server" ID="tab">
                                                            <HeaderTemplate>
                                                                General</HeaderTemplate>
                                                            <ContentTemplate>
                                                                <table cellspacing="1" cellpadding="1" width="100%" border="0">
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">Time Zone <font color="red"><b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:DropDownList ID="ddltimezone" runat="server" DataTextField="timezone" DataValueField="timezoneid"
                                                                                CssClass="fr2">
                                                                            </asp:DropDownList>
                                                                            <asp:RangeValidator ID="atusid67" Type="Integer" CssClass="normalTextSmaller" ErrorMessage="Please Select ID"
                                                                                ControlToValidate="ddltimezone" MaximumValue="9999999" MinimumValue="1" runat="server"> </asp:RangeValidator>&nbsp;
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btntime" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">Live Web Server IP <font color="red"><b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:TextBox runat="server" ID="txtliveip" CssClass="fr2"></asp:TextBox>
                                                                            <asp:RequiredFieldValidator runat="server" ID="rfvliveip" ControlToValidate="txtliveip" Display="Dynamic" ErrorMessage="Please enter live web server ip." ></asp:RequiredFieldValidator>
                                                                            &nbsp;
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btnliveip" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">CSC Web Server IP <font color="red"><b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:TextBox runat="server" ID="txtcscip" CssClass="fr2"></asp:TextBox>
                                                                            <asp:RequiredFieldValidator runat="server" ID="rfvcscip" ControlToValidate="txtcscip" Display="Dynamic" ErrorMessage="Please enter csc web server ip." ></asp:RequiredFieldValidator>
                                                                            &nbsp;
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="btncscip" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                    
                                                                     <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">Master Page Refresh Time<font color="red"><b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:TextBox runat="server" ID="TxtRefreshTime" CssClass="fr2"></asp:TextBox>
                                                                            <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator6" ControlToValidate="TxtRefreshTime" Display="Dynamic" 
                                                                            Type="Integer" ErrorMessage="Please enter Refresh Time." MinimumValue="1" MaximumValue="999999" ></asp:RequiredFieldValidator>
                                                                            
                                                                            <asp:RangeValidator ID="reqTime" runat="server"  Type="Integer"
                                                                            MinimumValue="1" MaximumValue="999999" ErrorMessage="Refresh Time should be greater then 0 and less then 999999." Display="Dynamic"
                                                                            ControlToValidate="TxtRefreshTime"></asp:RangeValidator>
                                                                            <%--<asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="TxtRefreshTime" Display="Dynamic" 
                                                                            ErrorMessage="Refresh Time should be greater then 0."  ></asp:RangeValidator>--%>
                                                                            &nbsp;
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="BtnRefreshTime" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                    
                                                                     <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">Silverlight Xml Path<font color="red"><b>*</b></font></span>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <asp:TextBox runat="server" ID="TxtXmlPath" CssClass="fr2"></asp:TextBox>
                                                                            <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator11" ControlToValidate="TxtXmlPath" Display="Dynamic"
                                                                             ErrorMessage="Please enter Xml Path." ></asp:RequiredFieldValidator>
                                                                            &nbsp;
                                                                        </td>
                                                                        <td valign="top" width="25%">
                                                                            <asp:Button ID="BtnXmlPath" runat="server" Text="Update"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </ContentTemplate>
                                                        </ajaxToolkit:TabPanel>
                                                        
                                                        <ajaxToolkit:TabPanel runat="server" ID="TabEmail" Visible="false">
                                                            <%--<HeaderTemplate>Email</HeaderTemplate>--%>
                                                            <ContentTemplate>
                                                                <table cellspacing="1" cellpadding="1" width="100%" border="0">
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">SMTP IP Address
                                                                        </td>
                                                                        <td valign="top" width="75%">
                                                                            <asp:TextBox ID="txtsmtpip" runat="server"></asp:TextBox>&nbsp;
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">SMTP UserID
                                                                        </td>
                                                                        <td valign="top" width="75%">
                                                                            <asp:TextBox ID="txtsmtpuserid" runat="server"></asp:TextBox>&nbsp;
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">SMTP User Password
                                                                        </td>
                                                                        <td valign="top" width="75%">
                                                                            <asp:TextBox ID="txtsmtpuserpass" TextMode="Password" runat="server"></asp:TextBox>&nbsp;
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">From Email Address
                                                                        </td>
                                                                        <td valign="top" width="75%">
                                                                            <asp:TextBox ID="txtfromemailaddress" runat="server" Width="200"></asp:TextBox>&nbsp;
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" colspan="2" align="left" width="100%">
                                                                            <asp:Button ID="btnsubmit" runat="server" Text="Submit" />
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </ContentTemplate>
                                                        </ajaxToolkit:TabPanel>
                                                        <ajaxToolkit:TabPanel runat="server" ID="TabPanel2" Visible="false">
                                                            <%--<HeaderTemplate>CLS Notification</HeaderTemplate>--%>
                                                            <ContentTemplate>
                                                                <table cellspacing="1" cellpadding="1" width="100%" border="0">
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">Subject
                                                                        </td>
                                                                        <td valign="top" width="75%">
                                                                            <asp:TextBox ID="txtsubject" TextMode="MultiLine" Width="300" Height="50" runat="server"></asp:TextBox>&nbsp;
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">Header
                                                                        </td>
                                                                        <td valign="top" width="75%">
                                                                            <asp:TextBox ID="txtheader" TextMode="MultiLine" Width="300" Height="50" runat="server"></asp:TextBox>&nbsp;
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">Footer
                                                                        </td>
                                                                        <td valign="top" width="75%">
                                                                            <asp:TextBox ID="txtfooter" TextMode="MultiLine" runat="server" Width="300" Height="50"></asp:TextBox>&nbsp;
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">Email Notification
                                                                        </td>
                                                                        <td valign="top" width="75%">
                                                                            <asp:CheckBox ID="chkemailnotification" runat="server"></asp:CheckBox>&nbsp;
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">To Email Address
                                                                        </td>
                                                                        <td valign="top" width="75%">
                                                                            <asp:TextBox ID="txttoemailaddress" TextMode="MultiLine" runat="server" Width="300"
                                                                                Height="50"></asp:TextBox>&nbsp;
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" align="left" width="25%">
                                                                            <span class="normalTextSmallerBold">CC Email Address
                                                                        </td>
                                                                        <td valign="top" width="75%">
                                                                            <asp:TextBox ID="txtcc" TextMode="MultiLine" runat="server" Width="300" Height="50"></asp:TextBox>&nbsp;
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td valign="top" colspan="2" align="left" width="100%">
                                                                            <asp:Button ID="btnupdateclsDetail" runat="server" Text="Submit" />
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </ContentTemplate>
                                                        </ajaxToolkit:TabPanel>
                                                    </ajaxToolkit:TabContainer>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="normalTextSmaller" align="center" colspan="2">
                                                    <font size="2">
                                                        <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></font>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="top" align="center" width="800px">
                                                    <input id="btnclose" runat="server" type="button" onclick="javascript:window.location.href='../../../default.aspx'"
                                                        value="Cancel" accesskey="c">
                                                <td>
                                            </tr>
                                        </table>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
        </tr>
        <tr>
            <td width="20%">
                &nbsp;
            </td>
            <td align="center">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblcr" Font-Names="arial" Font-Size="Smaller" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    </form>
</body>
</html>

