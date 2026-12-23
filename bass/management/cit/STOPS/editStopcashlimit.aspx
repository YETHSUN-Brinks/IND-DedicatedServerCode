<%@ Page Title="" Language="C#" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="true"
    CodeFile="editStopcashlimit.aspx.cs" Inherits="management_cit_STOPS_EeditStopcashlimit" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    
    <style type="text/css">
        .table
        {
        }
        
        .table tr:nth-of-type(odd)
        {
            background-color: #f2efef;
        }
        
        .white
        {
            background-color: #ffffff !important;
        }
        .font
        {
            font-size: 11px;
            font: bold;
        }
    </style>
    &nbsp;&nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="/../../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial"
                size="1">&nbsp; E-Master &nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif"
                    border="0"><font face="arial" size="1">&nbsp;Machine/Stop &nbsp;<img alt="" hspace="0"
                        src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp; Add/Edit
                            Stop Cashlimit </font></font></font>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
        </tr>
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="3" style="margin-top: 15px;">
                <asp:Label ID="Label5" runat="server">You are adding Stop Cashlimit </asp:Label>
            </td>
        </tr>
        <tr>
            <td height="1" bgcolor="#ffffff" colspan="2" valign="top">
                <img src="../../../Images/0x0.GIF" border="0" height="0">
            </td>
        </tr>
    </table>
    <table border="0" cellpadding="2" cellspacing="2" width="100%" class="table tan-border">
        <tr>
            <td class="smlheading white" valign="top" style="width: 16%;">
                <span class="font">Stop Name<font color="red"><b>*</b></font></span>
                <asp:HiddenField ID="hfstopcashlimitid" runat="server" Value="" />
            </td>
            <td>
                <div>
                    <asp:TextBox runat="server" ID="txtstop" CssClass="fr2" MaxLength="100" Height="20px"
                        Width="177px" /></div>
                <div>
                    <asp:RequiredFieldValidator ErrorMessage="Stop name is required" ForeColor="Red"
                        ControlToValidate="txtstop" CssClass="normalTextSmaller" Display="Dynamic" ValidationGroup="vgsubmit"
                        runat="server" Height="8px" /></div>
            </td>
        </tr>
        <tr>
            <td class="smlheading" valign="top" style="width: 16%">
                <span class="font">Cash Limit<font color="red"><b>*</b></font></span>
            </td>
            <td>
                <div>
                    <asp:TextBox runat="server" ID="txtcashlimit" CssClass="fr2" MaxLength="100" Height="20px"
                        Width="179px" /></div>
                <div>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ErrorMessage="Cashlimit is required"
                        ForeColor="Red" Height="8px" CssClass="normalTextSmaller" Display="Dynamic" ControlToValidate="txtcashlimit"
                        ValidationGroup="vgsubmit" runat="server" />
                    <asp:RegularExpressionValidator ID="regularExpressionValidator" CssClass="normalTextSmaller"
                        ValidationGroup="vgsubmit" runat="server" Display="Dynamic" ControlToValidate="txtcashlimit"
                        ValidationExpression="[0-9]+" ErrorMessage="Please enter a valid numeric value"></asp:RegularExpressionValidator>
                </div>
            </td>
        </tr>
        <tr>
            <td class="smlheading white" valign="top" style="width: 16%">
                <span class="font">From Date<font color="red"><b>*</b></font></span>
            </td>
            <td>
                <div>
                    <asp:TextBox runat="server" ID="txtfromdate" CssClass="fr2" MaxLength="100" Height="20px"
                        Width="180px" />
                    <asp:ImageButton ID="imgPopup" ImageUrl="~/Images/calendar.png" ImageAlign="Bottom"
                        runat="server" />
                    <cc1:CalendarExtender ID="CalendarExtender1" PopupButtonID="imgPopup" runat="server"
                        TargetControlID="txtfromdate" Format="MM/dd/yyyy">
                    </cc1:CalendarExtender>
                </div>
                <div>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ErrorMessage="From date is required."
                        ForeColor="Red" CssClass="normalTextSmaller" Display="Dynamic" ControlToValidate="txtfromdate"
                        ValidationGroup="vgsubmit" runat="server" /></div>
            </td>
        </tr>
        <tr>
            <td class="smlheading" valign="top" style="width: 16%">
                <span class="font">Remarks</span>
            </td>
            <td>
                <asp:TextBox runat="server" ID="txtremarks" CssClass="fr2" MaxLength="100" Height="50px"
                    TextMode="MultiLine" />
            </td>
        </tr>
        <tr>
            <td style="width: 16%" class="white">
            </td>
            <td align="left" class="white">
                <asp:Button Text="Submit" ID="btnSubmit" runat="server" OnClick="btnSubmit_Click"
                    ValidationGroup="vgsubmit" Width="72px" Height="30px" />
                <asp:Button Style="margin-left: 10px;" Text="Cancel" ID="btncancle" runat="server"
                    Width="72px" Height="30px" OnClick="btncancle_Click" />
            </td>
        </tr>
    </table>
</asp:Content>
