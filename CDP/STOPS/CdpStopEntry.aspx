<%@ Page Language="VB" AutoEventWireup="false" CodeFile="CdpStopEntry.aspx.vb" Inherits="BASS.STOPS_CdpStopEntry"
    MasterPageFile="~/MPBASSMain.master" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="STOP" Src="~/UserControls/StopEntry.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
    <img alt="" hspace="0" src="../Images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;E-Masters
            <img alt="" hspace="0" src="../images/arrow1.gif"
                border="0">&nbsp;Stops&nbsp;
            <img alt="" hspace="0" src="../images/arrow1.gif"
                border="0">&nbsp;CDP Stop Entry</font>
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">
    <table class="tan-border" width="100%" cellspacing="1" cellpadding="1">
    <tr>
                        <td valign="top" width="50%">
                            <table cellspacing="1" class="tan-border" cellpadding="1" width="100%" border="0">
                                <tr>
                                <tr>
                                    <td valign="top" width =100%>
                                        <table cellspacing="2" cellpadding="0" border="0" width="100%">
                                            <tr>
                                                <td class="smlheading" valign="top" width="25%">
                                                    Branch </td>
                                                <td class="smlheading" valign="top" width="25%">
                                                    Customer </td>
                                                <td class="smlheading" valign="top" width="25%">
                                                    Stop Id</td>
                                                    <td width =25%>&nbsp;</td>
                                            </tr>
                                            <tr>
                                                  <td valign="top" align="left" width="25%">
                                                    <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2"   DataTextField="branchname"
                                                        DataValueField="branchid" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                    
                                                </td>
                                                  <td valign="top" align="left" width="25%">
                                                    <asp:DropDownList ID="ddlcustname" runat="server" CssClass="fr2" Width ="75%" DataTextField="customername"
                                                        DataValueField="customerid">
                                                    </asp:DropDownList>
                                                </td>
                                                <td valign="top" align="left" width="25%">
                                                    <asp:TextBox ID="txtstopid" runat="server" CssClass="fr4" MaxLength="10">	</asp:TextBox>
                                                </td>
                                                <td>&nbsp;</td>
                                            </tr>
                                            <tr>
                                                <td class="smlheading" valign="top" width="25%">
                                                    Cust Stop ID</td>
                                                <td class="smlheading" valign="top" width="25%">
                                                    From Date</td>
                                                <td class="smlheading" valign="top" width="25%">
                                                    To Date</td>
                                                <td>
                                                    <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;</td>
                                            </tr>
                                            <tr>
                                                  <td valign="top" align="left" width="25%">
                                                    <asp:TextBox ID="txtcuststopid" runat="server" Width="75%" CssClass="fr2" MaxLength="10">	</asp:TextBox>
                                                </td>
                                                <td valign="top" align="left" width="25%">
                                                    <asp:TextBox ID="txtfromdate" runat="server" CssClass="fr2"  Width="50%"  MaxLength="10">	</asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="Requiredfieldvalidator1" runat="server" CssClass="normalTextSmaller"
                                                        Display="Dynamic" ErrorMessage="Please enter date" ControlToValidate="txtfromdate"></asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator ID="revedt" runat="server" CssClass="normalTextSmaller"
                                                        ControlToValidate="txtfromdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                                        ErrorMessage=" Date Formate(DD/MM/YYYY)" Display="None">                               
                                                    </asp:RegularExpressionValidator>
                                                </td>
                                                <td valign="top" align="left" width="25%">
                                                    <asp:TextBox ID="txttodate" runat="server" CssClass="fr2" width=75% MaxLength="10">	</asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="Requiredfieldvalidator26" runat="server" CssClass="normalTextSmaller"
                                                        Display="Dynamic" ErrorMessage="Please enter date" ControlToValidate="txttodate"></asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller"
                                                        ControlToValidate="txttodate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                                        ErrorMessage=" Date Formate(DD/MM/YYYY)" Display="None">
                                                    </asp:RegularExpressionValidator>
                                                </td>
                                                <td>
                                                    <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../images/search1.gif"  CausesValidation=false AlternateText="Search"
                                                        AccessKey="s"></asp:ImageButton>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="4" valign =top >
                                                    <asp:DataGrid ID="dgcdp" DataKeyField="cdpid" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                                                        EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                                                        CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                                                        BorderColor="#ffffff" AllowPaging="True">
                                                        <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header"></HeaderStyle>
                                                        <PagerStyle CssClass="smlheading"></PagerStyle>
                                                        <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                                                        <Columns>
                                                            <asp:TemplateColumn>
                                                                <HeaderStyle HorizontalAlign="Center" Width="7%" CssClass="grid-header" VerticalAlign="Middle">
                                                                </HeaderStyle>
                                                                <ItemStyle CssClass="grid-edit-column" Width="7%"></ItemStyle>
                                                                <ItemTemplate>
                                                                    <asp:HyperLink ID="hlview" runat="server" ImageUrl="../Images/icon_detail.gif"></asp:HyperLink>
                                                                    <asp:ImageButton runat="server"  EnableViewState="False" ImageUrl="~/Images/icon-pencil.gif"
                                                                        Visible='<%#Session("IsEditAllowed")%>' AlternateText="Edit" CommandName="Select"
                                                                        ID="btnselect"  CausesValidation=false></asp:ImageButton>                                                                                                                                           
                                                                                                                                    
                                                                    <asp:ImageButton runat="server"  EnableViewState="False" ImageUrl="../images/icon-delete.gif"
                                                                        Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="Delete"
                                                                        CausesValidation="False" ID="cmddel"></asp:ImageButton>
                                                                </ItemTemplate>
                                                            </asp:TemplateColumn>
                                                            <asp:TemplateColumn>
                                                                <HeaderStyle HorizontalAlign="left" Width="7%" CssClass="grid-header" VerticalAlign="Middle">
                                                                </HeaderStyle>
                                                                <ItemStyle HorizontalAlign="left" Width="7%" VerticalAlign="Top" CssClass="grid-first-item">
                                                                </ItemStyle>
                                                                <HeaderTemplate>
                                                                    <asp:LinkButton ID="lbranch"  CausesValidation =false  runat="server" Text='Branch' CommandArgument="ibbranch"
                                                                        CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ibbranch"  CausesValidation =false runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                                                        Visible="false" CommandArgument="ibbranch" CommandName="branchname" 
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                <asp:Label ID="lblcdpid" Visible=false CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "cdpid")%>'  runat="server" />                                                                
                                                                    <asp:Label ID="lblbranch" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "branchname")%>'
                                                                        runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateColumn>
                                                            <asp:TemplateColumn>
                                                                <HeaderStyle HorizontalAlign="left" Width="7%" CssClass="grid-header" VerticalAlign="Middle">
                                                                </HeaderStyle>
                                                                <ItemStyle HorizontalAlign="left" Width="7%" VerticalAlign="Top" CssClass="grid-first-item">
                                                                </ItemStyle>
                                                                <HeaderTemplate>
                                                                    <asp:LinkButton ID="lstopid" runat="server" Text='Stop Name' CausesValidation =false CommandArgument="ibstopid"
                                                                        CommandName="stopid" OnClick="SortMe"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ibstopid" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                                                        Visible="false" CommandArgument="ibstopid" CommandName="stopid" CausesValidation="False"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblstopid" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "stopname")%>'
                                                                        runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateColumn>
                                                            <asp:TemplateColumn>
                                                                <HeaderStyle HorizontalAlign="left" Width="7%" CssClass="grid-header" VerticalAlign="Middle">
                                                                </HeaderStyle>
                                                                <ItemStyle HorizontalAlign="left" Width="7%" VerticalAlign="Top" CssClass="grid-first-item">
                                                                </ItemStyle>
                                                                <HeaderTemplate>
                                                                    <asp:LinkButton ID="lpickupdate" runat="server" Text='Pick-up Date' CausesValidation =false CommandArgument="ibpickupdate"
                                                                        CommandName="pickupdate" OnClick="SortMe"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ibpickupdate" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                                                        Visible="false" CommandArgument="ibpickupdate" CommandName="pickupdate" CausesValidation="False"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblpickupdate" CssClass="normalTextSmaller" Text='<%#GetDate(DataBinder.Eval(Container,"DataItem.pickupdate"))%>'
                                                                        runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateColumn>
                                                            <asp:TemplateColumn>
                                                                <HeaderStyle HorizontalAlign="left" Width="7%" CssClass="grid-header" VerticalAlign="Middle">
                                                                </HeaderStyle>
                                                                <ItemStyle HorizontalAlign="right" Width="7%" VerticalAlign="Top" CssClass="grid-first-item">
                                                                </ItemStyle>
                                                                <HeaderTemplate>
                                                                    <asp:LinkButton ID="ldslip" runat="server" Text='Deposit Slip Amt' CausesValidation =false CommandArgument="ibdslip"
                                                                        CommandName="TotalAmtDS" OnClick="SortMe"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ibdslip" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                                                        Visible="false" CommandArgument="ibdslip" CommandName="TotalAmtDS" CausesValidation="False"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lbldslip" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "TotalAmtDS")%>'
                                                                        runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateColumn>
                                                            <asp:TemplateColumn>
                                                                <HeaderStyle HorizontalAlign="left" Width="7%" CssClass="grid-header" VerticalAlign="Middle">
                                                                </HeaderStyle>
                                                                <ItemStyle HorizontalAlign="right" Width="7%" VerticalAlign="Top" CssClass="grid-first-item">
                                                                </ItemStyle>
                                                                <HeaderTemplate>
                                                                    <asp:LinkButton ID="lphy" runat="server" Text='PhysicalAmt'  CausesValidation =false CommandArgument="ibphy"
                                                                        CommandName="TotalAmtPC" OnClick="SortMe"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ibphy" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                                                        Visible="false" CommandArgument="ibphy" CommandName="TotalAmtPC" CausesValidation="False"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblphy" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "TotalAmtPC")%>'
                                                                        runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateColumn>
                                                            <asp:TemplateColumn>
                                                                <HeaderStyle HorizontalAlign="left" Width="7%" CssClass="grid-header" VerticalAlign="Middle">
                                                                </HeaderStyle>
                                                                <ItemStyle HorizontalAlign="right" Width="7%" VerticalAlign="Top" CssClass="grid-first-item">
                                                                </ItemStyle>
                                                                <HeaderTemplate>
                                                                    <font size="2">
                                                                        <asp:Label ID="lbldiff" CssClass="normalTextBigBold" Text="Difference" runat="server"></asp:Label></font>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="txtdiff" CssClass="normalTextsmallerBold" runat="server" ForeColor="red"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateColumn>
                                                        </Columns>
                                                    </asp:DataGrid>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2">
                                                    <asp:ValidationSummary ID="vsmessage" CssClass="normalTextSmaller" runat="server"
                                                        DisplayMode="BulletList" EnableClientScript="True" HeaderText="We have found following Errors."
                                                        ShowSummary="True"></asp:ValidationSummary>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td width="100%" colspan="2">
                                                    <table cellspacing="2" cellpadding="3" width="100%" border="0">
                                                        <tr>
                                                           
                                                            <td valign="top" align="left" colspan="4">
                                                                <input id="lbsubmit" accesskey="S"  type="submit" value="View Pending Calls" CausesValidation=false name="lbsubmit"
                                                                    runat="server" />&nbsp;
                                                                <%--  <input id="btncompleted" accesskey="S" type="submit" value="View Pending Calls" name="lbsubmit" runat="server">&nbsp;--%>
                                                                <input id="lbncomplted" accesskey="E" type="submit" value="View Completed Calls" CausesValidation=false
                                                                    name="lbSave" runat="server">&nbsp;
                                                            </td>
                                                           
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="100%" valign="bottom">
                                        <table cellspacing="0" cellpadding="0" border="0" width="100%">
                                            <tr>
                                                <td width="100%">
                                                    <BA:PagePosition ID="PagePosition" Visible="True" runat="server" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="top" align="center" colspan="2">
                                                    <!--#Include virtual="../includes/hotkeylist.inc"-->
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                               
                            </table>
                        </td>
                        <td width="50%" valign="top">
                        <BA:STOP  runat=server ID="bastopid"/>
                        </td>
      </tr>
    </table> 
</asp:Content>
