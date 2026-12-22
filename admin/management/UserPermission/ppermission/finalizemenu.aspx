<%@ Page Language="vb" AutoEventWireup="false" Inherits="Admin.finalizemenu" MasterPageFile="~/MPAdminMain.master"
    CodeFile="finalizemenu.aspx.vb" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" Src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="/../../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial"
                size="1">&nbsp;Management&nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif"
                    border="0"><font face="arial" size="1">&nbsp;User &nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif"
                        border="0"><font face="arial" size="1">&nbsp; Finalize Menu </font></font>
            </font>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td height="1" bgcolor="#ffffff" colspan="2" valign="top">
                <img src="../../../images/0x0.gif" border="0" height="0"></td>
        </tr>
        <tr>
            <td height="1" colspan="2" valign="top" bgcolor="#ffffff">
                <img src="../../../images/0x0.gif" border="0" height="1"></td>
        </tr>
        <tr>
            <td height="1" colspan="2" bgcolor="#000000" valign="top">
                <img src="../../../images/0x0.gif" border="0" height="1"></td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:Label ID="lblmsg" ForeColor="#ff0066" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" bgcolor="#ffffff" colspan="2" height="300">
                <asp:DataGrid ID="dgGroup" runat="server" Width="100%" AllowPaging="True" BorderColor="#ffffff"
                    BorderWidth="0 px" AllowSorting="True" Font-Names="verdana" CellSpacing="0" CellPadding="2"
                    BorderStyle="None" DataKeyField="groupid" AutoGenerateColumns="False" ShowFooter="true"
                    EnableViewState="True" HeaderStyle-BackColor="#eeeeee">
                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="20%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="20%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbgropname" runat="server" CommandArgument="ibpage" Text='Group Name'
                                    CommandName="groupname"></asp:LinkButton>
                                <asp:ImageButton ID="ibgroupname" runat="server" Visible="False" CommandArgument="ibgroupname"
                                    AlternateText="Sort" ImageUrl="../../../images/up.gif" CausesValidation="False"
                                    CommandName="groupname"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblgroupname" CssClass="normalTextSmaller" Text='&nbsp;<%#DataBinder.Eval(Container, "DataItem.groupname")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="20%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle CssClass="grid-item" HorizontalAlign="Left" Width="20%"></ItemStyle>
                            <HeaderTemplate>
                                <asp:Label ID="lblselect" runat="server" ForeColor="Black" Text="Select"></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Button ID="btngenerate" CommandName="Update" runat="server" Text="Generate" />
                                <asp:Label ID="lblmessage" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>                        
                    </Columns>
                </asp:DataGrid>
            </td>
        </tr>
         <tr>
			<td valign="top" width="100%" colspan="2"><BA:PAGEPOSITION id="PagePosition" runat="server" visible="True"></BA:PAGEPOSITION></td>
		</tr>
		
		<tr>
		    <td valign="top" width="100%" align="right" colspan="2">
		        <table border="0" width="100%">
		            <tr>
		                <td width="50%" align="center" >
		                    <asp:Label ID="lblmessagemain" CssClass="normalTextSmallerBold" runat="server"></asp:Label>
		                </td>
		                <td width="50%">
		                    <asp:Button ID="btngenerateall" Text="Generate All" runat="server" />
		                </td>
		            </tr>
		        </table>
		        
		    </td>
		</tr>
    </table>
</asp:Content>
