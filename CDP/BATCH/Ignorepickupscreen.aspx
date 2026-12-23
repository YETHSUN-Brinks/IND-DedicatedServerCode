<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.Ignorepickupscreen"
    CodeFile="Ignorepickupscreen.aspx.vb" MasterPageFile="~/MPBASSMain.master" %>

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
                <asp:Label ID="lbltitle" Text="You are Ignoring the Batch" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td class="normalTextSmallerBold" valign="top" width="25%">
                Branch
            </td>
            <td valign="top" align="left" width="62%">
                <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" DataTextField="branchname"
                    DataValueField="branchid" AutoPostBack="true">
                    <asp:ListItem Text="Andheri" Value="0"></asp:ListItem>
                    <asp:ListItem Text="Hydrabad" Value="1"></asp:ListItem>
                    <asp:ListItem Text="Apeejay" Value="2"></asp:ListItem>
                    <asp:ListItem Text="Thane" Value="3"></asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmallerBold" valign="top" width="25%">
                Bill To Customer
            </td>
            <td valign="top" align="left" width="62%" bgcolor="#eeeeee">
                <asp:DropDownList ID="dllbillcst" runat="server" CssClass="fr2" DataTextField="branchname"
                    DataValueField="branchid" AutoPostBack="true">
                    <asp:ListItem Text="ICICI bank" Value="0"></asp:ListItem>
                    <asp:ListItem Text="HDFC Bank" Value="1"></asp:ListItem>
                    <asp:ListItem Text="IDBI Bank" Value="2"></asp:ListItem>
                    <asp:ListItem Text="HSBC" Value="3"></asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmallerBold" valign="top" width="25%">
                Service Customer
            </td>
            <td valign="top" align="left" width="62%">
                <asp:CheckBoxList ID="chklcustname" runat="server" CssClass="normaltextsmaller" DataTextField="customername"
                    DataValueField="customerid" RepeatColumns="3">
                    <asp:ListItem Text="ICICI bank" Value="0"></asp:ListItem>
                    <asp:ListItem Text="HDFC Bank" Value="1"></asp:ListItem>
                    <asp:ListItem Text="Bank of Maharashtra" Value="2"></asp:ListItem>
                    <asp:ListItem Text="Bank of India" Value="3"></asp:ListItem>
                    <asp:ListItem Text="IDBI Bank" Value="4"></asp:ListItem>
                    <asp:ListItem Text="Karnataka Bank" Value="5"></asp:ListItem>
                    <asp:ListItem Text="Karur Vyasha Bank" Value="6"></asp:ListItem>
                    <asp:ListItem Text="HSBC" Value="7"></asp:ListItem>
                    <asp:ListItem Text="ABN AMRO Bank" Value="8"></asp:ListItem>
                    <asp:ListItem Text="Central Railways" Value="9"></asp:ListItem>
                    <asp:ListItem Text="LIC of India" Value="10"></asp:ListItem>
                </asp:CheckBoxList>
            </td>
            <td valign="middle" width="13%">
                <asp:CheckBox ID="Chkallcust" AutoPostBack="True" runat="server" Text="Select All"
                    CssClass="normalTextSmallerBold" onclick="javascript:SelectAll(this.checked,this.id,'chklcustname');">
                </asp:CheckBox></td>
        </tr>
        <tr>
            <td valign="middle" align="left" width="25%">
                <span class="normalTextSmallerBold">BAIPL Stop Id<font color="red"> <b>*</b></font></span></td>
            <td width="62%" bgcolor="#eeeeee">
                <asp:CheckBoxList ID="cblstop" runat="server" DataTextField="stopname" DataValueField="stopid"
                    CssClass="normalTextSmaller" RepeatColumns="5">
                    <asp:ListItem Value="0" Text="123/123/123" />
                    <asp:ListItem Value="1" Text="test/test/test/test" />
                </asp:CheckBoxList>
            </td>
            <td width="13%">
                <asp:CheckBox runat="server" ID="cbstop" Text="Select All" onClick="CheckAllStop()"
                    CssClass="normalTextSmallerBold"></asp:CheckBox>
            </td>
        </tr>
        <tr>
            <td valign="middle" align="left" width="25%">
                <span class="normalTextSmallerBold">Customer Stop Id<font color="red"> <b>*</b></font></span></td>
            <td width="62%">
                <asp:CheckBoxList ID="chklcuststopid" runat="server" DataTextField="stopname" DataValueField="stopid"
                    CssClass="normalTextSmaller" RepeatColumns="5">
                    <asp:ListItem Value="0" Text="123/123/123" />
                    <asp:ListItem Value="1" Text="test/test/test/test" />
                </asp:CheckBoxList>
            </td>
            <td width="13%">
                <asp:CheckBox runat="server" ID="chkl" Text="Select All" onClick="CheckAllStop()"
                    CssClass="normalTextSmallerBold"></asp:CheckBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%" style="height: 23px">
                <span class="normalTextSmallerBold">Run Date<font color="red"> <b>*</b></font></span></td>
            <td valign="top" style="height: 23px" width="62%" bgcolor="#eeeeee">
                <asp:Label ID="lblrundate" runat="server" CssClass="normalTextSmaller" Text="01/01/2008"></asp:Label></td>
            <td width="13%">
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Remarks<font color="red"> <b>*</b></font></span></td>
            <td valign="top" width="62%">
                <asp:TextBox ID="txtremarks" TextMode="MultiLine" Width="350px" runat="server" CssClass="fr2"
                    MaxLength="500" Height="56px"></asp:TextBox></td>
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
