<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.reasignatm" CodeFile="Ignorebatch.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<asp:Content ContentPlaceHolderID="CPH1" runat="server" ID="c">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial"
        size="1">&nbsp;<a title="Home" href="../default.aspx">Home</a></font>&nbsp;<img alt=""
            hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;RouteSheet&nbsp;<img
                alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Reasign
                    Atm Officer </font></font>
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" runat="server" ID="Content1">

    <script language="javascript">
		
    </script>

    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" Text="You are Ignoring stop from the Batch" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%" style="height: 23px">
                <span class="normalTextSmallerBold">Pick Up Date<font color="red"> <b>*</b></font></span></td>
            <td valign="top" style="height: 23px" width="62%">
                <asp:Label ID="lblrundate" runat="server" CssClass="normalTextSmaller" Text="01/01/2008"></asp:Label></td>
            <td width="13%">
            </td>
        </tr>
          <tr>
            <td class="normalTextSmallerBold" valign="top" width="25%">
                Service Customer
            </td>
            <td valign="top" align="left" width="62%">
               <asp:Label ID="lbcst" runat=server Text="ICICI Bank" CssClass="normaltextsmaller" ></asp:Label>  
            </td>
            
        </tr>
        <tr>
            <td valign="middle" align="left" width="25%">
                <span class="normalTextSmallerBold">Stop Id<font color="red"> <b>*</b></font></span></td>
            <td width="62%" bgcolor="#eeeeee">
                <asp:Label ID="stopidname" runat="server" CssClass="normalTextSmaller" Text="BST Depo"></asp:Label></td>
           
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Remarks<font color="red"> <b>*</b></font></span></td>
            <td valign="top" width="62%">
                <asp:TextBox ID="txtremarks" TextMode="MultiLine" Width="350px" runat="server" CssClass="fr2"
                    MaxLength="500" Height="56px"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">Added By</asp:Label>
                    &nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top" bgcolor="#eeeeee" width="62%">
                <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedon" runat="server">Added On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top" width="62%">
                <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"
                    EnableClientScript="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgVendor" runat="server" Text="Please select Vendor Name" CssClass="normalTextSmaller"
                        Visible="False"></asp:Label></font></td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgProduct" runat="server" Text="Please select Product Name"
                        CssClass="normalTextSmaller" Visible="False"></asp:Label></font></td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="25%">
                        </td>
                        <td>
                            <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" onclick="return ValidationCheck();"
                                runat="server">
                        </td>
                        <td valign="top" align="left" width="15%">
                            <input id="lbSave" runat="server" accesskey="e" type="submit" onclick="return ValidationCheck();"
                                value="Submit &amp; Exit" name="lbSave">
                        </td>
                        <td width="50%">
                            <input id="btnclose" accesskey="c" type="button" value="Cancel" name="lbSave" runat="server"></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
        </tr>
    </table>
</asp:Content>
