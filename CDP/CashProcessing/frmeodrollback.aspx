<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"
    CodeFile="frmeodrollback.aspx.vb" Inherits="BASS.frmeodrollback" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    <img alt="" hspace="0" src="../Images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        href="../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1"/>&nbsp;E-CDP
        <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1"/>&nbsp;Cash Processing
        <img alt="" hspace="0" src="../images/arrow1.gif" border="0">&nbsp;Rollback EOD&nbsp;

        
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td valign="top" width="25%">
                            <span class="normalTextSmallerBold">Branch<font color="red"> <b>*</b></font></span>
                        </td>
                        <td valign="top" align="left" width="75%">
                           <asp:TextBox ID="txtBranch" runat="server" CssClass="fr2" Enabled="false" MaxLength="10"> </asp:TextBox>
                        </td>
                       
                    </tr>
                    <tr>
                        <td valign="top" width="25%">
                            <span class="normalTextSmallerBold">EOD Date<font color="red"> <b>*</b></font></span>
                        </td>
                        <td valign="top" align="left" width="75%" bgcolor="#eeeeee">
                            <asp:TextBox ID="txteoddate" runat="server" CssClass="fr2" Enabled="false" MaxLength="10"> </asp:TextBox>  
                            <asp:HiddenField ID="hdneodid" runat="server" />
                        </td>                        
                    </tr>
                    <tr>
                        <td valign="top" width="25%">
                            <span class="normalTextSmallerBold">EOD Rollbacked Time (in Minutes)<font color="red"> <b>*</b></font></span>
                        </td>
                        <td valign="top" align="left" width="75%">
                            <asp:TextBox ID="txteodrollbacktimeinterval" runat="server" CssClass="fr2" MaxLength="3"> </asp:TextBox>                                                
                            <asp:RequiredFieldValidator ID="rfveodrollbacktimeinterval" runat="server" CssClass="normalTextSmaller"
                            ControlToValidate="txteodrollbacktimeinterval" ErrorMessage=" Enter EOD Rollbacked Time (in Minuts)" Display="Dynamic"> </asp:RequiredFieldValidator>
                            <asp:CompareValidator ID="cmpeodrollbacktimeinterval" runat="server" ErrorMessage="Please enter numbers only"
                            CssClass="normalTextSmaller" ControlToValidate="txteodrollbacktimeinterval" Type="Currency" Operator="DataTypeCheck"
                            Display="Dynamic"></asp:CompareValidator>
                        </td>                        
                    </tr>
                    <tr>
                        <td valign="top" width="25%">
                            <span class="normalTextSmallerBold">Remarks<font color="red"> <b>*</b></font></span>
                        </td>
                        <td valign="top" align="left" width="75%" bgcolor="#eeeeee">
                            <asp:TextBox ID="txtremarks" TextMode="MultiLine" runat="server" CssClass="fr2"  MaxLength="10"> </asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvRemarks" runat="server" CssClass="normalTextSmaller"
                            ControlToValidate="txtremarks" ErrorMessage=" Enter Remarks" Display="Dynamic"> </asp:RequiredFieldValidator>
                        </td>                       
                    </tr>
                   
                </table>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;
            </td>
        </tr>
        <tr align="left">
            <td align="left" valign="middle" width="100%">
                <asp:Button ID="btnSubmit" runat="server" Text="Submit"></asp:Button>&nbsp;&nbsp;
                <input id="btnclose" accesskey="C" type="button" value="Cancel" runat="server">
            </td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="4">
                <asp:Label ID="lblmessage" runat="server" ForeColor="Red" Font-Size="8" Font-Bold="true"
                    EnableViewState="False"></asp:Label>
            </td>
        </tr>
        <tr>
            <td width="100%">
                <table width="100%">
                    <tr>
                        <td colspan="2">
                            <asp:ValidationSummary ID="vsmessage" CssClass="normalTextSmaller" runat="server"
                                DisplayMode="BulletList" EnableClientScript="True" HeaderText="We have found following Errors."
                                ShowSummary="True"></asp:ValidationSummary>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>
