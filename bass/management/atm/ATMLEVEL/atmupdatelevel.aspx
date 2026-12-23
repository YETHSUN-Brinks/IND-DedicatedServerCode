<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.AtmUpdateLevel" CodeFile="AtmUpdateLevel.aspx.vb"  MasterPageFile="~/MPBASSMain.master"%>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<asp:Content ContentPlaceHolderID=CPH1 runat=server ID="c1">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<A title="Home" href="../../../default.aspx">Home</A></font>&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Management&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Branch&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Edit 
												ATM Level</font></font>
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" runat="server" ID="Content1">
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">ATM ID <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:Label runat="server" ID="lblfatmnumber" CssClass="normaltextsmallerbold"></asp:Label>
                <asp:Label runat="server" CssClass="normaltextsmallerbold" Text='First ATM' ID="Label1"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                <asp:DataGrid Width="100%" runat="server" ID="dgchild" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff">
                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="13%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="13%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:Label runat="server" Text='ATM ID' ForeColor="Black"></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" Text='<%#DataBinder.Eval(container,"Dataitem.atmnumber")%>'
                                    CssClass="normaltextsmaller">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="50%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="50%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:Label runat="server" Text='Position' ForeColor="Black"></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:TextBox runat="server" CssClass="fr5"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                    </Columns>
                </asp:DataGrid>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"
                    EnableClientScript="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="25%">
                        </td>
                        <td valign="top" align="left" width="8%">
                            <input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server"
                                accesskey="s">
                        </td>
                        <td valign="top" align="left" width="15%">
                            <input id="lbSave" type="submit" value="Submit &amp; Exit" name="lbSave" runat="server"
                                accesskey="e">
                        <td valign="top" align="left" width="10%">
                            <input id="btnclose" runat="server" type="button" value="Cancel" accesskey="c" name="btnclose">
                        </td>
                        <td width="42%">
                        </td>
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
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;</td>
        </tr>
        <tr>
            <td align="center" width="100%" colspan="2">
                <!--#Include virtual="../../../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
