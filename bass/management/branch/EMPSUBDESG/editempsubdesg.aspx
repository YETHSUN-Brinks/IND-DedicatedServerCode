<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editempsubdesg" MasterPageFile="~/MPBASSMain.master"
    CodeFile="editempsubdesg.aspx.vb" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
    
                &nbsp;&nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font
                    face="arial" size="1">&nbsp;<a title="Home" href="/../default.aspx">Home</a></font>&nbsp;<img
                        alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial"
                            size="1">&nbsp;Mgment&nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif"
                                border="0"><font face="arial" size="1">&nbsp;Branch&nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif"
                                    border="0"><font face="arial" size="1">&nbsp;Edit Emp Sub desg</font></font></font>
           
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tbody>
            <tr>
                <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                    <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
            </tr>
                      
               
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Sub Designation<font color="red"><b>*</b></font></span>
                </td>
                <td valign="top">
                    <asp:TextBox ID="txtsubdesg" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator
                        ID="Requiredfieldvalidatordistkm" runat="server" CssClass="normalTextSmaller"
                        ControlToValidate="txtsubdesg" ErrorMessage="Please enter Sub Designation" Display="Dynamic"></asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Remarks </span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtremarks" runat="server"  TextMode =MultiLine  Rows =4 CssClass="fr2" MaxLength="50"></asp:TextBox></td>
            </tr>
                     
                 
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="lblmodifiedby" runat="server">Modified By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
                <td valign="top">
                    <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="lblmodifiedon" runat="server">Modified On </asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                        EnableClientScript="True" DisplayMode="BulletList" HeaderText="We have found following Errors"
                        ShowSummary="True"></asp:ValidationSummary>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <font color="red">
                        <asp:Label ID="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Text="Please select Vendor Name"
                            Visible="False"></asp:Label></font></td>
            </tr>
            <tr>
                <td colspan="2">
                    <font color="red">
                        <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Text="Please select Product Name"
                            Visible="False"></asp:Label></font></td>
            </tr>
            <tr>
                <td width="100%" colspan="2">
                    <table cellspacing="2" cellpadding="3" width="100%" border="0">
                        <tr>
                            <td width="26.9%">
                                &nbsp;</td>
                            <td valign="top" align="right" width="10%">
                                <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server">
                            </td>
                            <td valign="top" align="right" width="10%">
                                <input id="lbSave" accesskey="e" type="submit" value="Submit &amp; Exit" name="lbSave"
                                    runat="server">
                            <td valign="top" align="left" width="10%">
                                <input id="btnclose" accesskey="c" type="button" value="Cancel" runat="server"></td>
                            <td width="43%">
                                &nbsp;</td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td class="normalTextSmaller" align="center" colspan="2">
                    <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
            </tr>
            <tr>
                <td valign="top" colspan="2" >
                    <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;</td>
            </tr>
            <tr>
            <td valign="top" colspan="2" height="215">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>Submit : <b>ALT+S ;</b></span>&nbsp;<span
                    class="normalTextsmaller">Submit And Exit : <b>ALT+E ;</b></span>&nbsp;<span class="normalTextsmaller">Submit
                        &amp; Approve : <b>ALT+A ;</b></span>&nbsp;<span class="normalTextSmaller">Cancel :
                            <b>ALT+C</b></span></td>
        </tr>
        </tbody>
    </table>
</asp:Content>
